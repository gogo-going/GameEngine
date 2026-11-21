namespace GameEngine.Render3D.SceneGraph;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Rendering;

/// <summary>
/// 3Dゲームオブジェクト。
/// 親子関係を持ち、ローカル変換からワールド変換を計算する。
/// </summary>
public class GameObject3D
{
    public string? Name { get; set; }
    public IMesh? Mesh { get; set; }
    public IMaterial? Material { get; set; }

    public Vector3 LocalPosition { get; set; } = Vector3.Zero;
    public Quaternion LocalRotation { get; set; } = Quaternion.Identity;
    public Vector3 LocalScale { get; set; } = Vector3.One;

    public GameObject3D? Parent { get; private set; }
    public readonly List<GameObject3D> Children = new();

    /// <summary>ワールド位置</summary>
    public Vector3 WorldPosition => CalculateWorldMatrix().Translation();

    /// <summary>ワールド行列</summary>
    public Matrix4x4 WorldMatrix => CalculateWorldMatrix();

    public GameObject3D() { }

    public GameObject3D(string? name, IMesh? mesh = null, IMaterial? material = null)
    {
        Name = name;
        Mesh = mesh;
        Material = material;
    }

    /// <summary>子オブジェクトを追加</summary>
    public void AddChild(GameObject3D child)
    {
        if (child.Parent != null)
            child.Parent.Children.Remove(child);

        child.Parent = this;
        Children.Add(child);
    }

    /// <summary>子オブジェクトを削除</summary>
    public void RemoveChild(GameObject3D child)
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
        LocalRotation.ToMatrix() *
        Matrix4x4.CreateScale(LocalScale);

    /// <summary>ワールド変換行列を計算（親の変換を含む）</summary>
    private Matrix4x4 CalculateWorldMatrix()
    {
        if (Parent == null)
            return LocalMatrix;

        return Parent.WorldMatrix * LocalMatrix;
    }
}