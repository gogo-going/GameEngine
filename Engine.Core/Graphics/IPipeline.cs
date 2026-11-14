namespace GameEngine.Core.Graphics;

/// <summary>
/// パイプライン抽象化インターフェース。
/// シェーダー、インプットレイアウト、レンダーステートをまとめたもの。
/// </summary>
public interface IPipeline : IDisposable
{
    /// <summary>パイプラインタイプ（Graphics / Compute）</summary>
    PipelineType Type { get; }
}

/// <summary>パイプラインタイプ</summary>
public enum PipelineType
{
    Graphics,
    Compute,
}

/// <summary>グラフィックパイプライン記述</summary>
public struct GraphicsPipelineDescription
{
    public IShader VertexShader;
    public IShader FragmentShader;
    public InputElement[] InputLayout;
    public PrimitiveTopology Topology;
    public BlendState BlendState;
    public DepthStencilState DepthStencilState;
    public RasterizerState RasterizerState;
}

/// <summary>インプット要素（頂点レイアウト）</summary>
public struct InputElement
{
    public string SemanticName;
    public int SemanticIndex;
    public VertexElementFormat Format;
    public int InputSlot;
    public int AlignedByteOffset;
}

/// <summary>頂点要素フォーマット</summary>
public enum VertexElementFormat
{
    Float,
    Float2,
    Float3,
    Float4,
    Int,
    Int2,
    Int3,
    Int4,
    Byte4,
}

/// <summary>プリミティブトポロジ</summary>
public enum PrimitiveTopology
{
    TriangleList,
    TriangleStrip,
    LineList,
    PointList,
}

/// <summary>ブレンドステート</summary>
public struct BlendState
{
    public bool EnableBlending;
    public BlendFactor SourceBlend;
    public BlendFactor DestBlend;
}

/// <summary>ブレンドファクター</summary>
public enum BlendFactor
{
    Zero,
    One,
    SourceColor,
    OneMinusSourceColor,
    DestColor,
    OneMinusDestColor,
    SourceAlpha,
    OneMinusSourceAlpha,
    DestAlpha,
    OneMinusDestAlpha,
}

/// <summary>デプスステンシルステート</summary>
public struct DepthStencilState
{
    public bool DepthEnable;
    public bool DepthWrite;
    public ComparisonFunc DepthFunc;
}

/// <summary>比較関数</summary>
public enum ComparisonFunc
{
    Never,
    Less,
    Equal,
    LessEqual,
    Greater,
    NotEqual,
    GreaterEqual,
    Always,
}

/// <summary>ラスタライザステート</summary>
public struct RasterizerState
{
    public FillMode FillMode;
    public CullMode CullMode;
}

/// <summary>充填モード</summary>
public enum FillMode
{
    Solid,
    Wireframe,
}

/// <summary>カリングモード</summary>
public enum CullMode
{
    None,
    Front,
    Back,
}

/// <summary>ディスクリプタセット抽象化インターフェース</summary>
public interface IDescriptorSet : IDisposable
{
    /// <summary>テクスチャをバインド</summary>
    void SetTexture(int slot, ITexture texture);

    /// <summary>バッファをバインド</summary>
    void SetBuffer(int slot, IBuffer buffer);

    /// <summary>サンプラーをバインド</summary>
    void SetSampler(int slot, ISampler sampler);
}

/// <summary>サンプラー</summary>
public interface ISampler : IDisposable { }