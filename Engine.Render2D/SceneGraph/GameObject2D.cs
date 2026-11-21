namespace GameEngine.Render2D.SceneGraph;

using GameEngine.Core.Math;
using GameEngine.Render2D.Sprites;

/// <summary>
/// 2Dゲームオブジェクト。
/// 親子関係を持ち、ローカル変換からワールド変換を計算する。
/// </summary>
public class GameObject2D
{
    public string? Name { get; set; }
    public Sprite? Sprite { get; set; }

    public Vector3 LocalPosition { get; set; } = Vector3.Zero;
    public Vector2 LocalScale { get; set; } = new(1, 1);
    public float LocalRotation { get; set; }

    public GameObject2D? Parent { get; private set; }
    public readonly List<GameObject2D> Children = new();

    /// <summary>ワールド位置（親の変換を含む）</summary>
    public Vector3 WorldPosition => CalculateWorldMatrix().Translation();

    /// <summary>ワールド行列</summary>
    public Matrix4x4 WorldMatrix => CalculateWorldMatrix();

    public GameObject2D() { }

    public GameObject2D(string? name, Sprite? sprite = null)
    {
        Name = name;
        Sprite = sprite;
    }

    /// <summary>子オブジェクトを追加</summary>
    public void AddChild(GameObject2D child)
    {
        if (child.Parent != null)
            child.Parent.Children.Remove(child);

        child.Parent = this;
        Children.Add(child);
    }

    /// <summary>子オブジェクトを削除</summary>
    public void RemoveChild(GameObject2D child)
    {
        if (child.Parent == this)
        {
            child.Parent = null;
            Children.Remove(child);
        }
    }

    /// <summary>ローカル変換行列を計算</summary>
    public Matrix4x4 LocalMatrix =>
        Matrix4x4.CreateTranslation(LocalPosition) *
        Matrix4x4.CreateScale(new Vector3(LocalScale.X, LocalScale.Y, 1)) *
        Quaternion.CreateFromAxisAngle(Vector3.UnitZ, LocalRotation).ToMatrix();

    /// <summary>ワールド変換行列を計算（親の変換を含む）</summary>
    private Matrix4x4 CalculateWorldMatrix()
    {
        if (Parent == null)
            return LocalMatrix;

        return Parent.WorldMatrix * LocalMatrix;
    }
}

/// <summary>行列から平行移動成分を抽出</summary>
public static class MatrixExtensions
{
    public static Vector3 Translation(this Matrix4x4 m) => new(m.M41, m.M42, m.M43);
}