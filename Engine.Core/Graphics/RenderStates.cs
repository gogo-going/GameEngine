namespace GameEngine.Core.Graphics;

/// <summary>
/// レンダーステートのプリセット。
/// デプステストとブレンディングの一般的な設定を提供する。
/// </summary>
public static class RenderStates
{
    /// <summary>デプステスト有効、深度書き込み有効、Less 比較</summary>
    public static DepthStencilState DepthTestEnabled => new()
    {
        DepthEnable = true,
        DepthWrite = true,
        DepthFunc = ComparisonFunc.Less,
    };

    /// <summary>デプステスト無効</summary>
    public static DepthStencilState DepthTestDisabled => new()
    {
        DepthEnable = false,
        DepthWrite = false,
        DepthFunc = ComparisonFunc.Always,
    };

    /// <summary>アルファブレンド有効（ソースアルファ × 逆ソースアルファ）</summary>
    public static BlendState AlphaBlendEnabled => new()
    {
        EnableBlending = true,
        SourceBlend = BlendFactor.SourceAlpha,
        DestBlend = BlendFactor.OneMinusSourceAlpha,
    };

    /// <summary>加算ブレンド有効（パーティクルなど）</summary>
    public static BlendState AdditiveBlendEnabled => new()
    {
        EnableBlending = true,
        SourceBlend = BlendFactor.SourceAlpha,
        DestBlend = BlendFactor.One,
    };

    /// <summary>ブレンド無効（上書き）</summary>
    public static BlendState BlendDisabled => new()
    {
        EnableBlending = false,
        SourceBlend = BlendFactor.One,
        DestBlend = BlendFactor.Zero,
    };
}