namespace GameEngine.Core.Physics;

using GameEngine.Core.Math;

/// <summary>
/// 物理システム抽象化インターフェース。
/// 独自軽量物理（Phase 1〜3）→ BEPUphysics v2（将来）へ置換可能に設計。
/// </summary>
public interface IPhysicsSystem
{
    /// <summary>初期化</summary>
    void Initialize();

    /// <summary>物理ステップを進行（デルタタイム秒）</summary>
    void Step(float deltaTime);

    /// <summary>リジッドボディを作成</summary>
    IRigidBody CreateRigidBody(RigidBodyDescription desc);

    /// <summary>コライダーを作成</summary>
    ICollider CreateCollider(ColliderDescription desc);

    /// <summary>レイキャストを実行</summary>
    bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, out RaycastHit hit);

    /// <summary>オブジェクトを物理世界から削除</summary>
    void RemoveObject(IPhysicsObject obj);

    /// <summary>デバッグ描画コールバック</summary>
    Action<IDebugDrawer>? OnDebugDraw { get; set; }

    /// <summary>解放</summary>
    void Dispose();
}

/// <summary>リジッドボディ記述</summary>
public struct RigidBodyDescription
{
    public Vector3 Position;
    public Vector3 Velocity;
    public float Mass;
    public bool IsKinematic;
    public bool UseGravity;
}

/// <summary>コライダー記述</summary>
public struct ColliderDescription
{
    public ColliderShape Shape;
    public Vector3 Size; // Box: サイズ, Sphere: 半径, Capsule: 半径と高さ
    public Vector3 Offset; // リジッドボディからのオフセット
}

/// <summary>コライダー形状</summary>
public enum ColliderShape
{
    Box,
    Sphere,
    Capsule,
    Plane,
}

/// <summary>リジッドボディインターフェース</summary>
public interface IRigidBody : IPhysicsObject
{
    Vector3 Position { get; set; }
    Vector3 Velocity { get; set; }
    Vector3 Acceleration { get; set; }
    float Mass { get; set; }
    bool IsKinematic { get; set; }
    bool UseGravity { get; set; }
    void AddForce(Vector3 force);
    void AddTorque(Vector3 torque);
}

/// <summary>コライダーインターフェース</summary>
public interface ICollider : IPhysicsObject
{
    ColliderShape Shape { get; }
    Vector3 Size { get; set; }
    Vector3 Offset { get; set; }
    IRigidBody? AttachedBody { get; set; }
}

/// <summary>物理オブジェクト基礎インターフェース</summary>
public interface IPhysicsObject
{
    int Id { get; }
    bool IsActive { get; set; }
}

/// <summary>レイキャスト結果</summary>
public struct RaycastHit
{
    public bool Hit;
    public Vector3 Point;
    public Vector3 Normal;
    public float Distance;
    public IPhysicsObject? Object;
}

/// <summary>デバッグ描画インターフェース</summary>
public interface IDebugDrawer
{
    void DrawLine(Vector3 from, Vector3 to, uint color);
    void DrawBox(Vector3 center, Vector3 size, uint color);
    void DrawSphere(Vector3 center, float radius, uint color);
}