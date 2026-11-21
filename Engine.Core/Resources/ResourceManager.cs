using System.Runtime.InteropServices;
using GameEngine.Core.Models;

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

        var ext = System.IO.Path.GetExtension(path).ToLowerInvariant();

        if (ext == ".obj")
        {
            return LoadObjMesh(path);
        }

        throw new NotSupportedException($"未サポートのメッシュフォーマット: {ext}");
    }

    private IMesh LoadObjMesh(string path)
    {
        var meshData = ObjParser.Parse(path);

        // 頂点バッファ作成（位置のみ）
        var vertexData = new List<float>();
        for (int i = 0; i < meshData.Positions.Count; i++)
        {
            var pos = meshData.Positions[i];
            vertexData.Add(pos.X);
            vertexData.Add(pos.Y);
            vertexData.Add(pos.Z);

            // 法線（デフォルト）
            if (i < meshData.Normals.Count)
            {
                var n = meshData.Normals[i];
                vertexData.Add(n.X);
                vertexData.Add(n.Y);
                vertexData.Add(n.Z);
            }
            else
            {
                vertexData.Add(0); vertexData.Add(1); vertexData.Add(0);
            }

            // テクスチャ座標（デフォルト）
            if (i < meshData.TexCoords.Count)
            {
                var uv = meshData.TexCoords[i];
                vertexData.Add(uv.X);
                vertexData.Add(uv.Y);
            }
            else
            {
                vertexData.Add(0); vertexData.Add(0);
            }
        }

        var vertexSize = 8 * 4; // position(3) + normal(3) + uv(2) = 8 floats = 32 bytes
        var vertexBytes = vertexData.Count * 4;

        var vertexBuffer = _graphicsDevice.CreateBuffer(new BufferDescription
        {
            SizeInBytes = vertexBytes,
            Usage = BufferUsage.Vertex,
        });

        var vh = GCHandle.Alloc(vertexData.ToArray(), GCHandleType.Pinned);
        try
        {
            vertexBuffer.SetData(vh.AddrOfPinnedObject(), vertexBytes);
        }
        finally
        {
            vh.Free();
        }

        // インデックスバッファ作成
        var indexBytes = meshData.Indices.Count * 4;
        var indexBuffer = _graphicsDevice.CreateBuffer(new BufferDescription
        {
            SizeInBytes = indexBytes,
            Usage = BufferUsage.Index,
        });

        var ih = GCHandle.Alloc(meshData.Indices.ToArray(), GCHandleType.Pinned);
        try
        {
            indexBuffer.SetData(ih.AddrOfPinnedObject(), indexBytes);
        }
        finally
        {
            ih.Free();
        }

        var mesh = new Mesh(vertexBuffer, indexBuffer, meshData.Indices.Count, meshData.Positions.Count);
        _cache[path] = mesh;
        return mesh;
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