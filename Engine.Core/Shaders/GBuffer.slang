// GBuffer.slang
// Deferred Rendering ジオメトリパス用シェーダー
// G-Buffer に Albedo+Metallic / Normal+Roughness / Emissive+AO を書き込む
// Windows (DirectX 12 / HLSL) および Android (Vulkan / SPIR-V) で共通使用

// ── 定数バッファ ──────────────────────────────────────────────

[[vk::binding(0, 0)]]
[[dx::binding(0)]]
ConstantBuffer<PerObjectCB> g_perObject : register(b0, space0);

[[vk::binding(1, 0)]]
[[dx::binding(1)]]
ConstantBuffer<MaterialCB> g_material : register(b1, space0);

[[vk::binding(2, 0)]]
[[dx::binding(2)]]
Texture2D g_albedoTex : register(t0, space0);

[[vk::binding(3, 0)]]
[[dx::binding(3)]]
Texture2D g_normalTex : register(t1, space0);

[[vk::binding(4, 0)]]
[[dx::binding(4)]]
SamplerState g_sampler : register(s0, space0);

// ── 定数バッファ構造体 ────────────────────────────────────────

struct PerObjectCB
{
    float4x4 world;
    float4x4 worldViewProj;
    float4x4 worldInverseTranspose;
};

struct MaterialCB
{
    float4 albedo;          // ベースカラー (RGBA)
    float  metallic;        // メタリック  [0, 1]
    float  roughness;       // ラフネス    [0, 1]
    float  emissiveScale;   // エミッシブ強度
    float  ao;              // アンビエントオクルージョン
    float  useAlbedoTex;    // 1.0 でテクスチャ使用
    float  useNormalTex;    // 1.0 で法線マップ使用
    float2 padding;
};

// ── 頂点 I/O ─────────────────────────────────────────────────

struct VertexInput
{
    float3 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    float3 tangentOS  : TANGENT;
    float2 texCoord   : TEXCOORD0;
};

struct VertexOutput
{
    float4 positionCS : SV_POSITION;
    float3 positionWS : TEXCOORD0;
    float3 normalWS   : TEXCOORD1;
    float3 tangentWS  : TEXCOORD2;
    float2 texCoord   : TEXCOORD3;
};

// ── G-Buffer 出力 ─────────────────────────────────────────────
// SV_Target0: Albedo (RGB) + Metallic (A)
// SV_Target1: WorldNormal [0,1] エンコード (RGB) + Roughness (A)
// SV_Target2: Emissive (RGB) + AO (A)

struct GBufferOutput
{
    float4 albedoMetallic    : SV_Target0;
    float4 normalRoughness   : SV_Target1;
    float4 emissiveAO        : SV_Target2;
};

// ── 頂点シェーダー ────────────────────────────────────────────

[shader("vertex")]
VertexOutput VSMain(VertexInput input)
{
    VertexOutput output;

    float4 worldPos = mul(g_perObject.world, float4(input.positionOS, 1.0));
    output.positionWS = worldPos.xyz;
    output.positionCS = mul(g_perObject.worldViewProj, float4(input.positionOS, 1.0));

    // 法線・タンジェントをワールド空間へ変換（非一様スケール対応）
    output.normalWS  = normalize(mul(float4(input.normalOS,  0.0), g_perObject.worldInverseTranspose).xyz);
    output.tangentWS = normalize(mul(float4(input.tangentOS, 0.0), g_perObject.worldInverseTranspose).xyz);

    output.texCoord = input.texCoord;
    return output;
}

// ── フラグメントシェーダー ────────────────────────────────────

[shader("pixel")]
GBufferOutput PSMain(VertexOutput input)
{
    GBufferOutput output;

    // ── Albedo ────────────────────────────────────────────────
    float4 albedo = g_material.albedo;
    if (g_material.useAlbedoTex > 0.5)
        albedo *= g_albedoTex.Sample(g_sampler, input.texCoord);

    // ── 法線 ──────────────────────────────────────────────────
    float3 N = normalize(input.normalWS);
    if (g_material.useNormalTex > 0.5)
    {
        // TBN 行列で接線空間法線をワールド空間へ変換
        float3 T = normalize(input.tangentWS);
        T = normalize(T - dot(T, N) * N);           // グラム-シュミット再直交化
        float3 B = cross(N, T);
        float3 tangentNormal = g_normalTex.Sample(g_sampler, input.texCoord).xyz * 2.0 - 1.0;
        float3x3 TBN = float3x3(T, B, N);
        N = normalize(mul(TBN, tangentNormal));
    }

    // ── G-Buffer 書き込み ─────────────────────────────────────
    // 法線を [−1,1] → [0,1] にエンコードして R8G8B8 に格納
    output.albedoMetallic  = float4(albedo.rgb, g_material.metallic);
    output.normalRoughness = float4(N * 0.5 + 0.5, g_material.roughness);
    output.emissiveAO      = float4(albedo.rgb * g_material.emissiveScale, g_material.ao);

    return output;
}
