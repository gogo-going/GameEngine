namespace GameEngine.Core.Physics;

using GameEngine.Core.Math;

/// <summary>
/// 軽量物理システム実装（スタブ）。
/// Phase 1〜3 用：単純な重力、レイキャスト、AABB 衝突判定を提供。
/// 将来 BEPUphysics v2 へ置換可能。
/// </summary>
public class SimplePhysicsSystem : IPhysicsSystem
{
    private readonly List<IRigidBody> _bodies = new();
    private readonly List<ICollider> _colliders = new();
    private int _nextId = 1;
    private Vector3 _gravity = new(0, -9.81f, 0);

    public Action<IDebugDrawer>? OnDebugDraw { get; set; }

    public void Initialize()
    {
        _bodies.Clear();
        _colliders.Clear();
        _nextId = 1;
    }

    public void Step(float deltaTime)
    {
        foreach (var body in _bodies)
        {
            if (!body.IsActive || body.IsKinematic)
                continue;

            // 重力適用
            if (body.UseGravity)
                body.Velocity += _gravity * deltaTime;

            // 位置更新（単純なオイラー積分）
            body.Position += body.Velocity * deltaTime;
        }
    }

    public IRigidBody CreateRigidBody(RigidBodyDescription desc)
    {
        var body = new SimpleRigidBody(_nextId++, desc);
        _bodies.Add(body);
        return body;
    }

    public ICollider CreateCollider(ColliderDescription desc)
    {
        var collider = new SimpleCollider(_nextId++, desc);
        _colliders.Add(collider);
        return collider;
    }

    public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, out RaycastHit hit)
    {
        hit = default;
        var closestDistance = maxDistance;
        var hitFound = false;

        foreach (var collider in _colliders)
        {
            if (!collider.IsActive)
                continue;

            if (RaycastCollider(origin, direction, collider, out var distance, out var normal))
            {
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    hit = new RaycastHit
                    {
                        Hit = true,
                        Point = origin + direction * distance,
                        Normal = normal,
                        Distance = distance,
                        Object = collider,
                    };
                    hitFound = true;
                }
            }
        }

        return hitFound;
    }

    private bool RaycastCollider(Vector3 origin, Vector3 direction, ICollider collider, out float distance, out Vector3 normal)
    {
        distance = float.MaxValue;
        normal = Vector3.UnitY;

        // 単純な AABB レイキャスト（スタブ）
        var center = collider.AttachedBody?.Position ?? Vector3.Zero + collider.Offset;
        var size = collider.Size;
        var min = center - size * 0.5f;
        var max = center + size * 0.5f;

        // スラブ法（簡易版）
        var tMin = 0f;
        var tMax = maxDistance;

        for (int i = 0; i < 3; i++)
        {
            var originComp = i switch { 0 => origin.X, 1 => origin.Y, _ => origin.Z };
            var dirComp = i switch { 0 => direction.X, 1 => direction.Y, _ => direction.Z };
            var minComp = i switch { 0 => min.X, 1 => min.Y, _ => min.Z };
            var maxComp = i switch { 0 => max.X, 1 => max.Y, _ => max.Z };

            if (MathF.Abs(dirComp) < 1e-6f)
            {
                if (originComp < minComp || originComp > maxComp)
                    return false;
            }
            else
            {
                var t1 = (minComp - originComp) / dirComp;
                var t2 = (maxComp - originComp) / dirComp;
                if (t1 > t2) (t1, t2) = (t2, t1);
                tMin = MathF.Max(tMin, t1);
                tMax = MathF.Min(tMax, t2);
                if (tMin > tMax)
                    return false;
            }
        }

        distance = tMin;
        normal = direction; // 簡易法線
        return true;
    }

    public void RemoveObject(IPhysicsObject obj)
    {
        if (obj is IRigidBody body)
            _bodies.Remove(body);
        else if (obj is ICollider collider)
            _colliders.Remove(collider);
    }

    public void Dispose()
    {
        _bodies.Clear();
        _colliders.Clear();
    }
}

/// <summary>単純リジッドボディ実装</summary>
internal class SimpleRigidBody : IRigidBody
{
    public int Id { get; }
    public bool IsActive { get; set; } = true;

    public Vector3 Position { get; set; }
    public Vector3 Velocity { get; set; }
    public Vector3 Acceleration { get; set; }
    public float Mass { get; set; } = 1.0f;
    public bool IsKinematic { get; set; }
    public bool UseGravity { get; set; } = true;

    public SimpleRigidBody(int id, RigidBodyDescription desc)
    {
        Id = id;
        Position = desc.Position;
        Velocity = desc.Velocity;
        Mass = desc.Mass;
        IsKinematic = desc.IsKinematic;
        UseGravity = desc.UseGravity;
    }

    public void AddForce(Vector3 force)
    {
        if (Mass > 0 && !IsKinematic)
            Velocity += force / Mass;
    }

    public void AddTorque(Vector3 torque)
    {
        // 将来実装
    }
}

/// <summary>単純コライダー実装</summary>
internal class SimpleCollider : ICollider
{
    public int Id { get; }
    public bool IsActive { get; set; } = true;

    public ColliderShape Shape { get; }
    public Vector3 Size { get; set; }
    public Vector3 Offset { get; set; }
    public IRigidBody? AttachedBody { get; set; }

    public SimpleCollider(int id, ColliderDescription desc)
    {
        Id = id;
        Shape = desc.Shape;
        Size = desc.Size;
        Offset = desc.Offset;
    }
}