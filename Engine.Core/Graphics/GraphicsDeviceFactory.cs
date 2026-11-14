namespace GameEngine.Core.Graphics;

/// <summary>
/// グラフィックデバイスファクトリ。
/// 指定された GraphicsApi に応じた IGraphicsDevice 実装を生成する。
/// </summary>
public static class GraphicsDeviceFactory
{
    /// <summary>グラフィックデバイスを作成</summary>
    public static IGraphicsDevice CreateDevice(GraphicsApi api)
    {
        return api switch
        {
            GraphicsApi.DirectX12 => new DirectX12.DirectX12Device(),
            GraphicsApi.Vulkan => new Vulkan.VulkanDevice(),
            _ => throw new ArgumentException($"未サポートのグラフィックAPI: {api}", nameof(api)),
        };
    }
}