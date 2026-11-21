using System.Runtime.InteropServices;

namespace GameEngine.Core.Resources;

/// <summary>
/// リソース管理実装クラス。
/// 読み込んだリソースをキャッシュし、重複読み込みを防ぐ。
/// </summary>
public class ResourceManager : IResourceManager
{
    private readonly IGraphicsDevice _graphicsDevice;
    private readonly Dictionary<string, IResource> _cache = new(StringComparer.OrdinalIgnoreCase);

    public ResourceManager(IGraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;
    }

    public IShader LoadShader(string path, ShaderStage stage)
    {
        if (_cache.TryGetValue(path, out var cached))
            return (IShader)cached;

        if (!System.IO.File.Exists(path))
            throw new FileNotFoundException($"シェーダーファイルが見つかりません: {path}", path);

        byte[] bytecode = System.IO.File.ReadAllBytes(path);
        var shader = _graphicsDevice.CreateShader(bytecode, stage);
        _cache[path] = shader;
        return shader;
    }

    public ITexture LoadTexture(string path)
    {
        if (_cache.TryGetValue(path, out var cached))
            return (ITexture)cached;

        if (!System.IO.File.Exists(path))
            throw new FileNotFoundException($"テクスチャファイルが見つかりません: {path}", path);

        // ImageSharp で画像をデコード
        var texData = TextureLoader.Load(path);

        var desc = new TextureDescription
        {
            Width = texData.Width,
            Height = texData.Height,
            Format = texData.Format,
            Usage = TextureUsage.Sampled,
        };
        var texture = _graphicsDevice.CreateTexture(desc);

        // ピクセルデータを GPU にアップロード
        var handle = GCHandle.Alloc(texData.PixelData, GCHandleType.Pinned);
        try
        {
            texture.SetData(handle.AddrOfPinnedObject(), texData.PixelData.Length);
        }
        finally
        {
            handle.Free();
        }

        _cache[path] = texture;
        return texture;
    }

    public IMesh LoadMesh(string path)
    {
        if (_cache.TryGetValue(path, out var cached))
            return (IMesh)cached;

        if (!System.IO.File.Exists(path))
            throw new FileNotFoundException($"メッシュファイルが見つかりません: {path}", path);

        // OBJ / FBX などのメッシュフォーマット読み込みは外部ライブラリまたは独自パーサーを使用
        // ここではスタブとして空のメッシュを返す
        throw new NotImplementedException($"メッシュフォーマットの読み込みは未実装です: {path}");
    }

    public T? Get<T>(string path) where T : IResource
    {
        return _cache.TryGetValue(path, out var resource) ? (T?)resource : null;
    }

    public void CollectGarbage()
    {
        // 参照カウントベースで未使用リソースを解放する実装（将来拡張）
    }

    public void Dispose()
    {
        foreach (var resource in _cache.Values)
        {
            resource.Dispose();
        }
        _cache.Clear();
    }
}