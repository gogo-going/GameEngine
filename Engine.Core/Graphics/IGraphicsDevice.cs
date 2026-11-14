namespace GameEngine.Core.Graphics;

/// <summary>
/// グラフィックデバイス抽象化インターフェース。
/// DirectX 12 / Vulkan デバイス・スワップチェーン・Present を管理する。
/// </summary>
public interface IGraphicsDevice
{
    /// <summary>グラフィックAPIの種類（DirectX12 / Vulkan）</summary>
    GraphicsApi Api { get; }

    /// <summary>アダプター名（GPU名）</summary>
    string AdapterName { get; }

    /// <summary>スワップチェーン</summary>
    ISwapChain SwapChain { get; }

    /// <summary>コマンドバッファを開始</summary>
    ICommandBuffer BeginCommandBuffer();

    /// <summary>コマンドバッファを提出</summary>
    void Submit(ICommandBuffer commandBuffer);

    /// <summary>フレームを提示（Present）</summary>
    void Present();

    /// <summary>リソースを作成</summary>
    ITexture CreateTexture(TextureDescription desc);

    /// <summary>バッファを作成</summary>
    IBuffer CreateBuffer(BufferDescription desc);

    /// <summary>シャーダーを作成（コンパイル済みバイナリから）</summary>
    IShader CreateShader(byte[] shaderBytecode, ShaderStage stage);

    /// <summary>初期化</summary>
    void Initialize(IntPtr windowHandle, int width, int height);

    /// <summary>サイズ変更</summary>
    void Resize(int width, int height);

    /// <summary>解放</summary>
    void Dispose();
}

/// <summary>グラフィックAPIの種類</summary>
public enum GraphicsApi
{
    DirectX12,
    Vulkan
}

/// <summary>シェーダーステージ</summary>
[Flags]
public enum ShaderStage
{
    Vertex = 1 << 0,
    Fragment = 1 << 1,
    Compute = 1 << 2,
}

/// <summary>テクスチャ記述</summary>
public struct TextureDescription
{
    public int Width;
    public int Height;
    public int ArrayLayers;
    public int MipLevels;
    public TextureFormat Format;
    public TextureUsage Usage;
}

/// <summary>テクスチャフォーマット</summary>
public enum TextureFormat
{
    R8G8B8A8_UNorm,
    B8G8R8A8_UNorm,
    R32G32B32A32_Float,
    D32_Float,
}

/// <summary>テクスチャ用途</summary>
[Flags]
public enum TextureUsage
{
    Sampled = 1 << 0,
    Storage = 1 << 1,
    RenderTarget = 1 << 2,
    DepthStencil = 1 << 3,
}

/// <summary>バッファ記述</summary>
public struct BufferDescription
{
    public int SizeInBytes;
    public BufferUsage Usage;
}

/// <summary>バッファ用途</summary>
[Flags]
public enum BufferUsage
{
    Vertex = 1 << 0,
    Index = 1 << 1,
    Constant = 1 << 2,
    Storage = 1 << 3,
    Indirect = 1 << 4,
}