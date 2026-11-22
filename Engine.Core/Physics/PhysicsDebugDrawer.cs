namespace GameEngine.Core.Physics;

using GameEngine.Core.Math;

/// <summary>
/// 物理デバッグ描画クラス。
/// IDebugDrawer インターフェースを実装し、コライダーの可視化（AABB ボックス、
/// 球体、レイキャスト線など）を行う。デバッグ描画コマンドを蓄積し、
/// レンダリングパイプラインが実際に描画する。
/// </summary>
public class PhysicsDebugDrawer : IDebugDrawer
{
    private readonly List<DebugLine> _lines = new();
    private readonly List<DebugBox> _boxes = new();
    private readonly List<DebugSphere> _spheres = new();
    private bool _enabled = true;

    /// <summary>デバッグ描画の有効/無効</summary>
    public bool Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    /// <summary>デバッグ行描画</summary>
    public void DrawLine(Vector3 from, Vector3 to, uint color)
    {
        if (!_enabled) return;
        _lines.Add(new DebugLine(from, to, color));
    }

    /// <summary>デバッグボックス描画</summary>
    public void DrawBox(Vector3 center, Vector3 size, uint color)
    {
        if (!_enabled) return;
        _boxes.Add(new DebugBox(center, size, color));
    }

    /// <summary>デバッグ球体描画</summary>
    public void DrawSphere(Vector3 center, float radius, uint color)
    {
        if (!_enabled) return;
        _spheres.Add(new DebugSphere(center, radius, color));
    }

    /// <summary>すべてのデバッグ描画コマンドをクリア（フレーム終了時に呼び出す）</summary>
    public void Clear()
    {
        _lines.Clear();
        _boxes.Clear();
        _spheres.Clear();
    }

    /// <summary>デバッグ行リスト</summary>
    public IReadOnlyList<DebugLine> Lines => _lines;

    /// <summary>デバッグボックスリスト</summary>
    public IReadOnlyList<DebugBox> Boxes => _boxes;

    /// <summary>デバッグ球体リスト</summary>
    public IReadOnlyList<DebugSphere> Spheres => _spheres;
}

/// <summary>デバッグ行</summary>
public struct DebugLine
{
    public Vector3 From;
    public Vector3 To;
    public uint Color;

    public DebugLine(Vector3 from, Vector3 to, uint color)
    {
        From = from;
        To = to;
        Color = color;
    }
}

/// <summary>デバッグボックス</summary>
public struct DebugBox
{
    public Vector3 Center;
    public Vector3 Size;
    public uint Color;

    public DebugBox(Vector3 center, Vector3 size, uint color)
    {
        Center = center;
        Size = size;
        Color = color;
    }
}

/// <summary>デバッグ球体</summary>
public struct DebugSphere
{
    public Vector3 Center;
    public float Radius;
    public uint Color;

    public DebugSphere(Vector3 center, float radius, uint color)
    {
        Center = center;
        Radius = radius;
        Color = color;
    }
}