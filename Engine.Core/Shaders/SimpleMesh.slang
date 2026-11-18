// SimpleMesh.slang
// 3Dメッシュ用シェーダー（基本ライティング対応）
// Windows (DirectX 12 / HLSL) および Android (Vulkan / SPIR-V) で共通使用

#include "slang-shaders/slang.hlsl"

// コンスタントバッファ：行列データ
[[vk::binding(0, 0)]]
[[dx::binding(0)]]
ConstantBuffer<MeshConstants> g_meshConstants : register(b0, space0);

// コンスタントバッファ：マテリアルデータ
[[vk::binding(1, 0)]]
[[dx::binding(1)]]
ConstantBuffer<MaterialConstants> g_material : register(b1, space0);

// コンスタントバッファ：ライトデータ
[[vk::binding(2, 0)]]
[[dx::binding(2)]]
ConstantBuffer<LightConstants> g_lights : register(b2, space0);

// テクスチャサンプラー
[[vk::binding(3, 0)]]
[[dx::binding(3)]]
Texture2D g_albedoTexture : register(t0, space0);

[[vk::binding(4, 0)]]
[[dx::binding(4)]]
SamplerState g_albedoSampler : register(s0, space0);

// 頂点シェーダー入力
struct VertexInput
{
    float3 positionOS : POSITION;
    float3 normalOS   : NORMAL;
    float2 texCoord   : TEXCOORD0;
};

// 頂点シェーダー出力
struct VertexOutput
{
    float4 positionCS : SV_POSITION;
    float3 normalWS   : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    float2 texCoord   : TEXCOORD2;
};

// コンスタントバッファ構造体
struct MeshConstants
{
    float4x4 world;
    float4x4 worldViewProj;
    float4x4 worldInverseTranspose;
};

struct MaterialConstants
{
    float4 albedo;
    float  metallic;
    float  roughness;
    float  useAlbedoTexture;
    float  padding[2];
};

struct LightConstants
{
    float4 lightPositionWS;   // ワールド空間ライト位置（ディレクショナルライトの場合は方向）
    float4 lightColor;
    float4 ambientColor;
    float  lightType;         // 0: Directional, 1: Point, 2: Spot
    float  lightRange;
    float  padding[2];
};

// 頂点シェーダー
VertexOutput VSMain(VertexInput input)
{
    VertexOutput output;
    
    // ワールド空間へ変換
    output.positionWS = mul(g_meshConstants.world, float4(input.positionOS, 1.0));
    output.normalWS   = mul(float4(input.normalOS, 0.0), g_meshConstants.worldInverseTranspose).xyz;
    output.texCoord   = input.texCoord;
    
    // クリップ空間へ変換
    output.positionCS = g_meshConstants.worldViewProj * float4(input.positionOS, 1.0);
    
    return output;
}

// フラグメント（ピクセル）シェーダー
float4 PSMain(VertexOutput input) : SV_Target
{
    // 法線正規化
    float3 normalWS = normalize(input.normalWS);
    
    // アルベド色（テクスチャ or マテリアルカラー）
    float4 albedo = g_material.albedo;
    if (g_material.useAlbedoTexture > 0.5)
    {
        albedo = g_albedoTexture.Sample(g_albedoSampler, input.texCoord) * g_material.albedo;
    }
    
    // ベーシックフォンシェーディング
    float3 lightDir = normalize(g_lights.lightPositionWS.xyz);
    float3 viewDir = normalize(float3(0, 0, 1) - input.positionWS); // 簡易：カメラは原点と仮定
    
    // 拡散反射
    float NdotL = max(dot(normalWS, lightDir), 0.0);
    float3 diffuse = g_lights.lightColor.rgb * NdotL;
    
    // 鏡面反射
    float3 reflectDir = reflect(-lightDir, normalWS);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 32.0);
    float3 specular = g_lights.lightColor.rgb * spec * g_material.metallic;
    
    // 環境光
    float3 ambient = g_lights.ambientColor.rgb;
    
    // 最終色
    float3 lighting = ambient + diffuse + specular;
    float4 finalColor = albedo * float4(lighting, 1.0);
    finalColor.a = albedo.a;
    
    return finalColor;
}

// シェーダーエントリーポイント
[shader("vertex")]
VertexOutput VSMainEntry(VertexInput input) { return VSMain(input); }

[shader("pixel")]
float4 PSMainEntry(VertexOutput input) : SV_Target { return PSMain(input); }