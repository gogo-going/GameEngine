namespace GameEngine.Core.Memory;

using GameEngine.Core.Graphics;

/// <summary>
/// メモリ管理クラス。
/// AMD M780 のようなオンボード GPU におけるメモリ使用量を最適化し、
/// テクスチャサイズ制限、メモリプール、GC 負荷軽減を提供する。
/// </summary>
public class MemoryManager : IDisposable
{
    private readonly IGraphicsDevice _device;
    private long _totalTextureMemory;
    private long _totalBufferMemory;
    private long _maxTextureMemory;
    private bool _disposed;

    public MemoryManager(IGraphicsDevice device, long maxTextureMemoryBytes = 256 * 1024 * 1024)
    {
        _device = device;
        _maxTextureMemoryBytes = maxTextureMemoryBytes;
    }

    private long _maxTextureMemoryBytes;

    /// <summary>テクスチャに使用できる最大メモリ（バイト）</summary>
    public long MaxTextureMemory
    {
        get => _maxTextureMemoryBytes;
        set
        {
            _maxTextureMemoryBytes = value;
            EnforceTextureMemoryLimit();
        }
    }

    /// <summary>現在のテクスチャメモリ使用量（バイト）</summary>
    public long CurrentTextureMemory => _totalTextureMemory;

    /// <summary>現在のバッファメモリ使用量（バイト）</summary>
    public long CurrentBufferMemory => _totalBufferMemory;

    /// <summary>
    /// テクスチャを作成し、メモリ使用量を記録する。
    /// メモリ制限を超える場合はサイズを縮小するか null を返す。
    /// </summary>
    public ITexture? CreateTextureWithLimit(TextureDescription desc)
    {
        // M780 向け：テクスチャ最大サイズを 2048x2048 に制限
        const int MaxTextureSize = 2048;
        if (desc.Width > MaxTextureSize || desc.Height > MaxTextureSize)
        {
            var scale = MathF.Min(MaxTextureSize / (float)desc.Width, MaxTextureSize / (float)desc.Height);
            desc.Width = (int)(desc.Width * scale);
            desc.Height = (int)(desc.Height * scale);
        }

        var estimatedMemory = (long)desc.Width * desc.Height * GetBytesPerPixel(desc.Format);

        // メモリ制限チェック
        if (_totalTextureMemory + estimatedMemory > _maxTextureMemoryBytes)
        {
            // メモリ不足：より小さいフォーマットにフォールバック、または失敗
            if (desc.Format == TextureFormat.R32G32B32A32_Float)
            {
                desc.Format = TextureFormat.R8G8B8A8_UNorm;
                estimatedMemory = (long)desc.Width * desc.Height * 4;
            }
            else
            {
                return null; // メモリ不足で作成不可
            }
        }

        var texture = _device.CreateTexture(desc);
        if (texture != null)
        {
            _totalTextureMemory += estimatedMemory;
        }

        return texture;
    }

    /// <summary>テクスチャを破棄し、メモリ使用量を更新する。</summary>
    public void ReleaseTexture(ITexture texture, long estimatedBytes)
    {
        if (texture == null) return;
        _totalTextureMemory = Math.Max(0, _totalTextureMemory - estimatedBytes);
        texture.Dispose();
    }

    /// <summary>バッファメモリ使用量を記録する。</summary>
    public void TrackBufferMemory(int bytes)
    {
        _totalBufferMemory += bytes;
    }

    /// <summary>バッファメモリ使用量を解放する。</summary>
    public void UntrackBufferMemory(int bytes)
    {
        _totalBufferMemory = Math.Max(0, _totalBufferMemory - bytes);
    }

    /// <summary>メモリ制限を強制適用（テクスチャを破棄して制限内に収める）。</summary>
    private void EnforceTextureMemoryLimit()
    {
        // 将来：LRU キャッシュに基づいて古いテクスチャを破棄する
    }

    /// <summary>GC を強制実行（シーン遷移時など）。</summary>
    public static void CollectGarbage()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
    }

    /// <summary>メモリ使用量レポートを取得。</summary>
    public string GetMemoryReport()
    {
        return $"Texture: {_totalTextureMemory / 1024 / 1024} MB / {_maxTextureMemoryBytes / 1024 / 1024} MB, " +
               $"Buffer: {_totalBufferMemory / 1024 / 1024} MB";
    }

    private static int GetBytesPerPixel(TextureFormat format)
    {
        return format switch
        {
            TextureFormat.R8G8B8A8_UNorm => 4,
            TextureFormat.B8G8R8A8_UNorm => 4,
            TextureFormat.R32G32B32A32_Float => 16,
            TextureFormat.D32_Float => 4,
            _ => 4,
        };
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}