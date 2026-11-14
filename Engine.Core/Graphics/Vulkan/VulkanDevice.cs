namespace GameEngine.Core.Graphics.Vulkan;

/// <summary>
/// Vulkan グラフィックデバイス実装（スタブ）。
/// 実際の VkDevice / VkSwapchainKHR などは Vulkan SDK を使用して実装。
/// </summary>
public class VulkanDevice : IGraphicsDevice
{
    public GraphicsApi Api => GraphicsApi.Vulkan;
    public string AdapterName => "Vulkan Adapter (Stub)";
    public ISwapChain SwapChain => throw new System.NotImplementedException();

    public void Initialize(IntPtr windowHandle, int width, int height)
    {
        // VkInstance の作成、VkPhysicalDevice 列挙、VkDevice 作成、
        // VkSwapchainKHR 作成など（Vulkan SDK が必要）
    }

    public void Resize(int width, int height)
    {
        // スワップチェーンの再作成
    }

    public void Present()
    {
        // vkQueuePresentKHR
    }

    public ICommandBuffer BeginCommandBuffer()
    {
        // VkCommandBuffer の開始
        throw new System.NotImplementedException();
    }

    public void Submit(ICommandBuffer commandBuffer)
    {
        // vkQueueSubmit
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
        // Slang で事前コンパイル済み SPIR-V バイナリから VkShaderModule を作成
        throw new System.NotImplementedException();
    }

    public void Dispose()
    {
        // Vulkan リソースの解放（vkDestroyDevice など）
    }
}