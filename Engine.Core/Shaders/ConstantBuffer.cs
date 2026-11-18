using System.Runtime.InteropServices;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;

namespace GameEngine.Core.Shaders;

/// <summary>
/// ジェネリックコンスタントバッファクラス。
/// シェーダー変数（ワールド行列、ビュー行列、プロジェクション行列、マテリアル色など）を
/// GPU に転送するためのバッファを管理する。
/// </summary>
/// <typeparam name="T">コンスタントバッファ構造体の型（ブリット型でなければならない）</typeparam>
public class ConstantBuffer<T> : IDisposable where T : struct
{
    private readonly IGraphicsDevice _device;
    private IBuffer? _buffer;
    private T _data;
    private bool _dirty;

    public int SizeInBytes { get; }
    public bool IsBound { get; private set; }

    public ConstantBuffer(IGraphicsDevice device)
    {
        _device = device;
        SizeInBytes = Marshal.SizeOf<T>();
        _buffer = device.CreateBuffer(new BufferDescription
        {
            SizeInBytes = SizeInBytes,
            Usage = BufferUsage.Constant,
        });
        _data = default;
        _dirty = true;
        IsBound = false;
    }

    /// <summary>コンスタントバッファデータを設定</summary>
    public void SetData(T data)
    {
        _data = data;
        _dirty = true;
    }

    /// <summary>GPU にデータを転送（ダーティフラグが立っている場合のみ）</summary>
    public void Upload()
    {
        if (!_dirty || _buffer == null) return;

        var handle = GCHandle.Alloc(_data, GCHandleType.Pinned);
        try
        {
            var ptr = handle.AddrOfPinnedObject();
            _buffer.SetData(ptr, SizeInBytes, 0);
        }
        finally
        {
            handle.Free();
        }

        _dirty = false;
    }

    /// <summary>コマンドバッファにコンスタントバッファをバインド</summary>
    public void Bind(ICommandBuffer commandBuffer, int slot)
    {
        if (_buffer == null) return;

        Upload(); // 最新データを転送
        commandBuffer.BindConstantBuffer(_buffer, slot);
        IsBound = true;
    }

    /// <summary>アンバインド</summary>
    public void Unbind(ICommandBuffer commandBuffer, int slot)
    {
        // 実際には null バッファをバインドするか、スロットをリセット
        IsBound = false;
    }

    public void Dispose()
    {
        _buffer?.Dispose();
        _buffer = null;
    }
}

/// <summary>シェーダー共通コンスタントバッファ構造体（例）</summary>
[StructLayout(LayoutKind.Sequential, Pack = 16)]
public struct ShaderConstants
{
    public Matrix4x4 World;
    public Matrix4x4 View;
    public Matrix4x4 Projection;
    public Vector4 MaterialColor;
    public Vector4 LightPosition;
    public Vector4 LightColor;
}