namespace GameEngine.Core.Graphics;

/// <summary>
/// コマンドバッファ抽象化インターフェース。
/// DirectX 12 CommandList / Vulkan CommandBuffer をラップする。
/// </summary>
public interface ICommandBuffer : IDisposable
{
    /// <summary>レンダーパスを開始</summary>
    void BeginRenderPass(IRenderPass renderPass, IRenderTarget[] renderTargets, IDepthStencil? depthStencil);

    /// <summary>レンダーパスを終了</summary>
    void EndRenderPass();

    /// <summary>パイプラインをバインド</summary>
    void BindPipeline(IPipeline pipeline);

    /// <summary>セット（描画セット）をバインド</summary>
    void BindDescriptorSet(IDescriptorSet descriptorSet, int firstSet);

    /// <summary>コンスタントバッファをバインド</summary>
    void BindConstantBuffer(IBuffer buffer, int slot, int offset = 0);

    /// <summary>頂点バッファをバインド</summary>
    void BindVertexBuffer(IBuffer buffer, int slot = 0);

    /// <summary>インデックスバッファをバインド</summary>
    void BindIndexBuffer(IBuffer buffer);

    /// <summary>描画コマンド（インデックスドロー）</summary>
    void DrawIndexed(int indexCount, int instanceCount = 1, int firstIndex = 0, int vertexOffset = 0, int firstInstance = 0);

    /// <summary>描画コマンド（非インデックスドロー）</summary>
    void Draw(int vertexCount, int instanceCount = 1, int firstVertex = 0, int firstInstance = 0);

    /// <summary>バリア（リソース遷移）を挿入</summary>
    void ResourceBarrier(IResource resource, ResourceState before, ResourceState after);

    /// <summary>ディスパッチ（コンピュートシェーダー）</summary>
    void Dispatch(int groupCountX, int groupCountY = 1, int groupCountZ = 1);

    /// <summary>デプステンシルステートをバインド</summary>
    void BindDepthStencilState(DepthStencilState state);

    /// <summary>ブレンドステートをバインド</summary>
    void BindBlendState(BlendState state);
}

/// <summary>リソース状態</summary>
public enum ResourceState
{
    Undefined,
    Common,
    VertexBuffer,
    IndexBuffer,
    ConstantBuffer,
    ShaderResource,
    RenderTarget,
    DepthStencil,
    Present,
}

/// <summary>レンダーターゲット</summary>
public interface IRenderTarget { }

/// <summary>デプスステンシル</summary>
public interface IDepthStencil { }