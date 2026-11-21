// ColoredSprite.slang
// 色付きスプライト用シェーダー（テクスチャ不使用）
// Windows (DirectX 12 / HLSL) および Android (Vulkan / SPIR-V) で共通使用

#include "slang-shaders/slang.hlsl"

// コンスタントバッファ：行列データ
[[vk::binding(0, 0)]]
[[dx::binding(0)]]
ConstantBuffer<SpriteConstants> g_spriteConstants : register(b0, space0);

// コンスタントバッファ：色データ
[[vk::binding(1, 0)]]
[[dx::binding(1)]]
ConstantBuffer<ColorConstants> g_color : register(b1, space0);

// 頂点シェーダー入力
struct VertexInput
{
    float3 positionOS : POSITION;
    float4 color      : COLOR;
};

// 頂点シェーダー出力
struct VertexOutput
{
    float4 positionCS : SV_POSITION;
    float4 color      : COLOR;
};

// コンスタントバッファ構造体
struct SpriteConstants
{
    float4x4 worldViewProj;
};

struct ColorConstants
{
    float4 tintColor;
};

// 頂点シェーダー
VertexOutput VSMain(VertexInput input)
{
    VertexOutput output;
    
    output.positionCS = mul(g_spriteConstants.worldViewProj, float4(input.positionOS, 1.0));
    output.color      = input.color;
    
    return output;
}

// フラグメント（ピクセル）シェーダー
float4 PSMain(VertexOutput input) : SV_Target
{
    // 頂点カラーとティントカラーを合成
    float4 finalColor = input.color * g_color.tintColor;
    
    // アルファテスト
    if (finalColor.a < 0.01f)
        discard;
    
    return finalColor;
}

// シェーダーエントリーポイント
[shader("vertex")]
VertexOutput VSMainEntry(VertexInput input) { return VSMain(input); }

[shader("pixel")]
float4 PSMainEntry(VertexOutput input) : SV_Target { return PSMain(input); }