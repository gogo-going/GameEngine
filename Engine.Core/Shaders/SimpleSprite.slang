// SimpleSprite.slang
// 2Dスプライト用シェーダー
// Windows (DirectX 12 / HLSL) および Android (Vulkan / SPIR-V) で共通使用

#include "slang-shaders/slang.hlsl"

// コンスタントバッファ：行列データ
[[vk::binding(0, 0)]]
[[dx::binding(0)]]
ConstantBuffer<SpriteConstants> g_spriteConstants : register(b0, space0);

// コンスタントバッファ：マテリアルデータ
[[vk::binding(1, 0)]]
[[dx::binding(1)]]
ConstantBuffer<MaterialConstants> g_material : register(b1, space0);

// テクスチャサンプラー
[[vk::binding(2, 0)]]
[[dx::binding(2)]]
Texture2D g_spriteTexture : register(t0, space0);

[[vk::binding(3, 0)]]
[[dx::binding(3)]]
SamplerState g_spriteSampler : register(s0, space0);

// 頂点シェーダー入力
struct VertexInput
{
    float3 positionOS : POSITION;
    float2 texCoord   : TEXCOORD0;
    float4 color      : COLOR;
};

// 頂点シェーダー出力
struct VertexOutput
{
    float4 positionCS : SV_POSITION;
    float2 texCoord   : TEXCOORD0;
    float4 color      : COLOR;
};

// コンスタントバッファ構造体
struct SpriteConstants
{
    float4x4 worldViewProj;
};

struct MaterialConstants
{
    float4 tintColor;
    float  useTexture;
    float  padding[3];
};

// 頂点シェーダー
VertexOutput VSMain(VertexInput input)
{
    VertexOutput output;
    
    // ワールドビュープロジェクション行列で頂点を変換
    output.positionCS = mul(g_spriteConstants.worldViewProj, float4(input.positionOS, 1.0));
    output.texCoord   = input.texCoord;
    output.color      = input.color;
    
    return output;
}

// フラグメント（ピクセル）シェーダー
float4 PSMain(VertexOutput input) : SV_Target
{
    // テクスチャサンプリング
    float4 texColor = g_spriteTexture.Sample(g_spriteSampler, input.texCoord);
    
    // 頂点カラーとテクスチャカラーを合成
    float4 finalColor = input.color * texColor;
    
    // マテリアルティント適用
    finalColor *= g_material.tintColor;
    
    // アルファテスト（オプション）
    if (finalColor.a < 0.01f)
        discard;
    
    return finalColor;
}

// シェーダーエントリーポイント
[shader("vertex")]
VertexOutput VSMainEntry(VertexInput input) { return VSMain(input); }

[shader("pixel")]
float4 PSMainEntry(VertexOutput input) : SV_Target { return PSMain(input); }