namespace GameEngine.Core.Graphics.DirectX12;

/// <summary>
/// DirectX 12 グラフィックデバイス実装（スタブ）。
/// 実際の ID3D12Device / IDXGISwapChain などは Windows SDK / DirectX 12 を使用して実装。
/// </summary>
public class DirectX12Device : IGraphicsDevice
{
    public GraphicsApi Api => GraphicsApi.DirectX12;
    public string AdapterName => "DirectX 12 Adapter (Stub)";
    public ISwapChain SwapChain => throw new System.NotImplementedException();

    public void Initialize(IntPtr windowHandle, int width, int height)
    {
        // ID3D12Device の作成、DXGI アダプター列挙、コマンドキュー、スワップチェーン作成など
        // 実際には Windows SDK の DirectX 12 ヘッダー・ライブラリが必要
    }

    public void Resize(int width, int height)
    {
        // スワップチェーンのサイズ変更
    }

    public void Present()
    {
        // IDXGISwapChain::Present
    }

    public ICommandBuffer BeginCommandBuffer()
    {
        // ID3D12GraphicsCommandList の開始
        throw new System.NotImplementedException();
    }

    public void Submit(ICommandBuffer commandBuffer)
    {
        // ID3D12CommandQueue::ExecuteCommandLists
    }

    public ITexture CreateTexture(TextureDescription desc)
    {
        throw new System.NotImplementedException();
    }

    public IBuffer CreateBuffer(BufferDescription desc)
    {
        throw new System.NotImplementedException();
    }

    public IShader CreateShader(byte[] shaderBytecode, ShaderStage stage)
    {
        // Slang で事前コンパイル済み HLSL バイナリから ID3D12PipelineState などを作成
        throw new System.NotImplementedException();
    }

    public void Dispose()
    {
        // DirectX 12 リソースの解放
    }
}