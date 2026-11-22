using System;
using System.Collections.Generic;
using System.Linq;

using GameEngine.Core.Graphics;

/// <summary>
/// レンダーターゲットプール。
/// 使用済みのレンダーターゲットテクスチャをキャッシュし、再利用することで
/// GPU メモリの断片化と生成コストを削減する。
/// AMD M780 のようなメモリ制約のあるオンボード GPU にとって重要な最適化。
/// </summary>
public class RenderTargetPool : IDisposable
{
    private readonly IGraphicsDevice _device;
    private readonly Dictionary<string, List<ITexture>> _available = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<ITexture, string> _inUse = new();
    private readonly int _maxPoolSizePerKey;
    private bool _disposed;

    public RenderTargetPool(IGraphicsDevice device, int maxPoolSizePerKey = 4)
    {
        _device = device;
        _maxPoolSizePerKey = maxPoolSizePerKey;
    }

    /// <summary>
    /// 指定した仕様のレンダーターゲットを取得する。
    /// プールに空きがあれば再利用し、なければ新規作成する。
    /// </summary>
    public ITexture Acquire(string key, int width, int height, TextureFormat format)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(RenderTargetPool));

        var poolKey = $"{key}:{width}x{height}:{format}";

        // プールから空きを探す
        if (_available.TryGetValue(poolKey, out var pool) && pool.Count > 0)
        {
            var rt = pool[^1];
            pool.RemoveAt(pool.Count - 1);
            _inUse[rt] = poolKey;
            return rt;
        }

        // 新規作成
        var desc = new TextureDescription
        {
            Width = width,
            Height = height,
            Format = format,
            Usage = TextureUsage.RenderTarget | TextureUsage.Sampled,
        };
        var newRt = _device.CreateTexture(desc);
        _inUse[newRt] = poolKey;
        return newRt;
    }

    /// <summary>
    /// レンダーターゲットをプールに戻す。
    /// </summary>
    public void Release(ITexture renderTarget)
    {
        if (_disposed || renderTarget == null) return;

        if (!_inUse.TryGetValue(renderTarget, out var poolKey))
            return; // プールから取得していないオブジェクト

        _inUse.Remove(renderTarget);

        if (!_available.TryGetValue(poolKey, out var pool))
        {
            pool = new List<ITexture>();
            _available[poolKey] = pool;
        }

        // プールサイズ制限を超える場合は破棄
        if (pool.Count >= _maxPoolSizePerKey)
        {
            renderTarget.Dispose();
            return;
        }

        pool.Add(renderTarget);
    }

    /// <summary>
    /// すべての使用中レンダーターゲットをプールに戻す（フレーム終了時に呼び出す）。
    /// </summary>
    public void ReleaseAll()
    {
        if (_disposed) return;

        var inUse = _inUse.Keys.ToList();
        foreach (var rt in inUse)
        {
            Release(rt);
        }
    }

    /// <summary>
    /// プール内のすべてのリソースを解放する。
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var pool in _available.Values)
        {
            foreach (var rt in pool)
            {
                rt.Dispose();
            }
        }
        _available.Clear();
        _inUse.Clear();
    }
}

