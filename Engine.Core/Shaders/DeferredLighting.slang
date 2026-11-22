// DeferredLighting.slang
// Deferred Rendering ライティングパス用シェーダー
// G-Buffer をサンプリングしてフルスクリーンクワッドでライト合成を行う
// Windows (DirectX 12 / HLSL) および Android (Vulkan / SPIR-V) で共通使用

// ── G-Buffer 入力テクスチャ ───────────────────────────────────

[[vk::binding(0, 0)]]
[[dx::binding(0)]]
Texture2D g_albedoMetallic : register(t0, space0);     // Albedo (RGB) + Metallic (A)

[[vk::binding(1, 0)]]
[[dx::binding(1)]]
Texture2D g_normalRoughness : register(t1, space0);    // WorldNormal [0,1] (RGB) + Roughness (A)

[[vk::binding(2, 0)]]
[[dx::binding(2)]]
Texture2D g_emissiveAO : register(t2, space0);         // Emissive (RGB) + AO (A)

[[vk::binding(3, 0)]]
[[dx::binding(3)]]
Texture2D g_depth : register(t3, space0);              // 深度 (R32_Float)

[[vk::binding(4, 0)]]
[[dx::binding(4)]]
SamplerState g_sampler : register(s0, space0);

// ── 定数バッファ ──────────────────────────────────────────────

[[vk::binding(5, 0)]]
[[dx::binding(5)]]
ConstantBuffer<CameraCB> g_camera : register(b0, space0);

[[vk::binding(6, 0)]]
[[dx::binding(6)]]
ConstantBuffer<LightCB> g_light : register(b1, space0);

struct CameraCB
{
    float4x4 viewProjInverse;   // クリップ空間 → ワールド空間再構築用
    float3   cameraPositionWS;
    float    padding;
};

struct LightCB
{
    float3 positionWS;      // ポイント/スポットライト位置
    float  lightType;       // 0: Directional, 1: Point, 2: Spot
    float3 directionWS;     // ディレクショナル/スポットライト方向（正規化済み）
    float  range;           // ポイント/スポットライト有効半径
    float3 color;           // ライト色 × 強度
    float  spotAngle;       // スポットライト内角 (cos)
    float3 ambientColor;    // 環境光（ディレクショナルライト時に使用）
    float  ambientPadding;
};

// ── 頂点シェーダー（フルスクリーントライアングル） ─────────────
// 頂点バッファなしで SV_VertexID 0–2 から UV を計算する
// (NDC 上に画面全体を覆う三角形 1 枚を生成)

struct FSTriOutput
{
    float4 positionCS : SV_POSITION;
    float2 uv         : TEXCOORD0;
};

[shader("vertex")]
FSTriOutput VSMain(uint vertexID : SV_VertexID)
{
    FSTriOutput output;
    // 画面全体を覆う大きな三角形 (Soderstrom trick)
    output.uv = float2((vertexID << 1) & 2, vertexID & 2);
    output.positionCS = float4(output.uv * 2.0 - 1.0, 0.0, 1.0);
    return output;
}

// ── G-Buffer デコードヘルパー ────────────────────────────────

float3 DecodeNormal(float3 encoded)
{
    return normalize(encoded * 2.0 - 1.0);
}

// 深度値とスクリーン UV からワールド空間位置を再構築
float3 ReconstructWorldPosition(float2 uv, float depth, float4x4 viewProjInverse)
{
    // NDC 座標 (DX は Z=[0,1], Vulkan は Z=[0,1])
    float4 clipPos = float4(uv * 2.0 - 1.0, depth, 1.0);
    clipPos.y = -clipPos.y; // Vulkan Y 軸反転 (DX では不要だが slang が自動吸収)
    float4 worldPos = mul(viewProjInverse, clipPos);
    return worldPos.xyz / worldPos.w;
}

// ── Cook-Torrance BRDF ──────────────────────────────────────

static const float PI = 3.14159265358979;

float DistributionGGX(float3 N, float3 H, float roughness)
{
    float a  = roughness * roughness;
    float a2 = a * a;
    float NdotH  = max(dot(N, H), 0.0);
    float NdotH2 = NdotH * NdotH;
    float denom  = NdotH2 * (a2 - 1.0) + 1.0;
    return a2 / (PI * denom * denom);
}

float GeometrySchlickGGX(float NdotV, float roughness)
{
    float r = roughness + 1.0;
    float k = (r * r) / 8.0;
    return NdotV / (NdotV * (1.0 - k) + k);
}

float GeometrySmith(float3 N, float3 V, float3 L, float roughness)
{
    float NdotV = max(dot(N, V), 0.0);
    float NdotL = max(dot(N, L), 0.0);
    return GeometrySchlickGGX(NdotV, roughness) * GeometrySchlickGGX(NdotL, roughness);
}

float3 FresnelSchlick(float cosTheta, float3 F0)
{
    return F0 + (1.0 - F0) * pow(clamp(1.0 - cosTheta, 0.0, 1.0), 5.0);
}

// ── フラグメントシェーダー ────────────────────────────────────

[shader("pixel")]
float4 PSMain(FSTriOutput input) : SV_Target
{
    float2 uv = input.uv;

    // ── G-Buffer サンプリング ──────────────────────────────────
    float4 albedoMetallic  = g_albedoMetallic.Sample(g_sampler, uv);
    float4 normalRoughness = g_normalRoughness.Sample(g_sampler, uv);
    float4 emissiveAO      = g_emissiveAO.Sample(g_sampler, uv);
    float  depth           = g_depth.Sample(g_sampler, uv).r;

    float3 albedo    = albedoMetallic.rgb;
    float  metallic  = albedoMetallic.a;
    float3 N         = DecodeNormal(normalRoughness.rgb);
    float  roughness = normalRoughness.a;
    float3 emissive  = emissiveAO.rgb;
    float  ao        = emissiveAO.a;

    // 深度が最大（スカイボックス等）の場合はライティング不要
    if (depth >= 1.0)
        return float4(0.0, 0.0, 0.0, 1.0);

    // ── ワールド位置再構築 ────────────────────────────────────
    float3 worldPos = ReconstructWorldPosition(uv, depth, g_camera.viewProjInverse);
    float3 V        = normalize(g_camera.cameraPositionWS - worldPos);

    // ── F0（ディールクティック反射率） ───────────────────────
    float3 F0 = lerp(float3(0.04, 0.04, 0.04), albedo, metallic);

    // ── ライト方向と減衰 ──────────────────────────────────────
    float3 L;
    float  attenuation = 1.0;

    if (g_light.lightType < 0.5) // Directional
    {
        L = normalize(-g_light.directionWS);
    }
    else if (g_light.lightType < 1.5) // Point
    {
        float3 diff = g_light.positionWS - worldPos;
        float  dist = length(diff);
        L = diff / dist;
        // 逆二乗減衰（range でクランプ）
        attenuation = clamp(1.0 - (dist / g_light.range), 0.0, 1.0);
        attenuation *= attenuation;
    }
    else // Spot
    {
        float3 diff = g_light.positionWS - worldPos;
        float  dist = length(diff);
        L = diff / dist;
        attenuation = clamp(1.0 - (dist / g_light.range), 0.0, 1.0);
        attenuation *= attenuation;
        float theta = dot(L, normalize(-g_light.directionWS));
        attenuation *= clamp((theta - g_light.spotAngle) / 0.1, 0.0, 1.0);
    }

    // ── Cook-Torrance BRDF ──────────────────────────────────
    float3 H     = normalize(V + L);
    float  NdotL = max(dot(N, L), 0.0);
    float  NdotV = max(dot(N, V), 0.0);

    float  NDF = DistributionGGX(N, H, roughness);
    float  G   = GeometrySmith(N, V, L, roughness);
    float3 F   = FresnelSchlick(max(dot(H, V), 0.0), F0);

    float3 numerator   = NDF * G * F;
    float  denominator = 4.0 * NdotV * NdotL + 0.0001;
    float3 specular    = numerator / denominator;

    float3 kD = (1.0 - F) * (1.0 - metallic);  // 誘電体のみ拡散
    float3 diffuse = kD * albedo / PI;

    float3 radiance = g_light.color * attenuation;
    float3 Lo = (diffuse + specular) * radiance * NdotL;

    // ── 環境光 + エミッシブ ───────────────────────────────────
    float3 ambient = g_light.ambientColor * albedo * ao;
    float3 color   = ambient + Lo + emissive;

    // HDR トーンマッピング（Reinhard）
    color = color / (color + float3(1.0, 1.0, 1.0));
    // ガンマ補正 (γ = 2.2)
    color = pow(color, float3(1.0 / 2.2, 1.0 / 2.2, 1.0 / 2.2));

    return float4(color, 1.0);
}
