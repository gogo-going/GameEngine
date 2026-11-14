namespace GameEngine.Core.Resources;

/// <summary>
/// リソース管理インターフェース。
/// シェーダー、テクスチャ、メッシュなどのリソースを読み込み・キャッシュ・破棄する。
/// </summary>
public interface IResourceManager
{
    /// <summary>シェーダーを読み込み（コンパイル済みバイナリから）</summary>
    IShader LoadShader(string path, ShaderStage stage);

    /// <summary>テクスチャを読み込み（ファイルパスから）</summary>
    ITexture LoadTexture(string path);

    /// <summary>メッシュを読み込み（ファイルパスから）</summary>
    IMesh LoadMesh(string path);

    /// <summary>リソースを取得（キャッシュから）</summary>
    T? Get<T>(string path) where T : IResource;

    /// <summary>すべての未使用リソースを解放</summary>
    void CollectGarbage();

    /// <summary>すべてのリソースを解放</summary>
    void Dispose();
}

/// <summary>リソースハンドル（スマートポインタ的な参照）</summary>
public readonly struct ResourceHandle<T> where T : IResource
{
    public readonly string Path;
    public readonly T? Resource;

    public ResourceHandle(string path, T? resource)
    {
        Path = path;
        Resource = resource;
    }

    public static implicit operator T?(ResourceHandle<T> handle) => handle.Resource;
}