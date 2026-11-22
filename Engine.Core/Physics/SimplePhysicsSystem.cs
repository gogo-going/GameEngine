using System.Linq;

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
    private readonly SpatialHashGrid _spatialGrid = new(64.0f);
    private int _nextId = 1;
    private Vector3 _gravity = new(0, -9.81f, 0);

    public Action<IDebugDrawer>? OnDebugDraw { get; set; }

    public void Initialize()
    {
        _bodies.Clear();
        _colliders.Clear();
        _spatialGrid.Clear();
        _nextId = 1;
    }

    public void Step(float deltaTime)
    {
        // 1. 重力適用と位置更新
        foreach (var body in _bodies)
        {
            if (!body.IsActive || body.IsKinematic)
                continue;

            if (body.UseGravity)
                body.Velocity += _gravity * deltaTime;

            body.Position += body.Velocity * deltaTime;
        }

        // 2. 広相衝突判定：空間ハッシュグリッドでオブジェクトを登録
        _spatialGrid.Clear();
        foreach (var collider in _colliders)
        {
            if (!collider.IsActive) continue;

            var pos = collider.AttachedBody?.Position ?? Vector3.Zero + collider.Offset;
            var size = collider.Size;
            var half = size * 0.5f;
            _spatialGrid.Insert(collider.Id, pos - half, pos + half);
        }

        // 3. 狭相衝突判定：広相で絞り込まれたペアのみ詳細判定
        foreach (var collider in _colliders)
        {
            if (!collider.IsActive) continue;

            var pos = collider.AttachedBody?.Position ?? Vector3.Zero + collider.Offset;
            var size = collider.Size;
            var half = size * 0.5f;

            var candidates = _spatialGrid.GetPotentialCollisions(collider.Id, pos - half, pos + half);

            foreach (var candidateId in candidates)
            {
                var other = _colliders.FirstOrDefault(c => c.Id == candidateId);
                if (other == null || !other.IsActive) continue;

                if (CheckCollision2D(collider, other, out var info))
                {
                    // 衝突レスポンス：単純な分離
                    ApplyCollisionResponse(collider, other, info);
                }
            }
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

    /// <summary>
    /// 衝突レスポンス：貫通深度に基づいてオブジェクトを分離する。
    /// 静的オブジェクト（IsKinematic または質量無限）は動かさず、
    /// 動的オブジェクトのみを法線方向に押し出す。
    /// </summary>
    private void ApplyCollisionResponse(ICollider a, ICollider b, CollisionInfo2D info)
    {
        var bodyA = a.AttachedBody;
        var bodyB = b.AttachedBody;

        if (bodyA == null && bodyB == null) return;

        var separation = info.Normal * info.PenetrationDepth * 0.5f;

        if (bodyA != null && !bodyA.IsKinematic)
            bodyA.Position -= separation;

        if (bodyB != null && !bodyB.IsKinematic)
            bodyB.Position += separation;

        // 単純な速度反射（跳ね返り）
        var restitution = 0.3f;
        if (bodyA != null && !bodyA.IsKinematic)
        {
            var velDotNormal = bodyA.Velocity.X * info.Normal.X + bodyA.Velocity.Y * info.Normal.Y + bodyA.Velocity.Z * info.Normal.Z;
            if (velDotNormal < 0)
            {
                var reflect = bodyA.Velocity - info.Normal * velDotNormal * (1 + restitution);
                bodyA.Velocity = reflect;
            }
        }

        if (bodyB != null && !bodyB.IsKinematic)
        {
            var velDotNormal = bodyB.Velocity.X * info.Normal.X + bodyB.Velocity.Y * info.Normal.Y + bodyB.Velocity.Z * info.Normal.Z;
            if (velDotNormal > 0)
            {
                var reflect = bodyB.Velocity - info.Normal * velDotNormal * (1 + restitution);
                bodyB.Velocity = reflect;
            }
        }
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

    /// <summary>
    /// 2D衝突判定（AABB-AABB、Circle-Circle）。
    /// Z軸は無視し、XY平面上で判定する。
    /// </summary>
    public bool CheckCollision2D(ICollider a, ICollider b, out CollisionInfo2D info)
    {
        info = default;

        if (!a.IsActive || !b.IsActive)
            return false;

        var posA = a.AttachedBody?.Position ?? Vector3.Zero + a.Offset;
        var posB = b.AttachedBody?.Position ?? Vector3.Zero + b.Offset;

        // 2D座標（Z=0）
        var centerA = new Vector2(posA.X, posA.Y);
        var centerB = new Vector2(posB.X, posB.Y);

        if (a.Shape == ColliderShape.Box && b.Shape == ColliderShape.Box)
        {
            return CheckAABBAABB2D(centerA, a.Size, centerB, b.Size, out info);
        }

        if (a.Shape == ColliderShape.Sphere && b.Shape == ColliderShape.Sphere)
        {
            var radiusA = a.Size.X;
            var radiusB = b.Size.X;
            return CheckCircleCircle2D(centerA, radiusA, centerB, radiusB, out info);
        }

        if ((a.Shape == ColliderShape.Box && b.Shape == ColliderShape.Sphere) ||
            (a.Shape == ColliderShape.Sphere && b.Shape == ColliderShape.Box))
        {
            var box = a.Shape == ColliderShape.Box ? a : b;
            var circle = a.Shape == ColliderShape.Sphere ? a : b;
            var boxCenter = box.AttachedBody?.Position ?? Vector3.Zero + box.Offset;
            var circleCenter = circle.AttachedBody?.Position ?? Vector3.Zero + circle.Offset;
            var radius = circle.Size.X;
            return CheckBoxCircle2D(
                new Vector2(boxCenter.X, boxCenter.Y), box.Size,
                new Vector2(circleCenter.X, circleCenter.Y), radius,
                out info);
        }

        return false;
    }

    /// <summary>
    /// 2D重力をリジッドボディに適用。
    /// </summary>
    public void ApplyGravity2D(IRigidBody body, float deltaTime)
    {
        if (!body.IsActive || body.IsKinematic || !body.UseGravity)
            return;

        body.Velocity += _gravity * deltaTime;
        body.Position += body.Velocity * deltaTime;
    }

    private bool CheckAABBAABB2D(Vector2 centerA, Vector3 sizeA, Vector2 centerB, Vector3 sizeB, out CollisionInfo2D info)
    {
        info = default;

        var halfA = new Vector2(sizeA.X, sizeA.Y) * 0.5f;
        var halfB = new Vector2(sizeB.X, sizeB.Y) * 0.5f;

        var minA = centerA - halfA;
        var maxA = centerA + halfA;
        var minB = centerB - halfB;
        var maxB = centerB + halfB;

        if (minA.X > maxB.X || maxA.X < minB.X || minA.Y > maxB.Y || maxA.Y < minB.Y)
            return false;

        // 貫通深度と法線を計算
        var overlapX = MathF.Min(maxA.X, maxB.X) - MathF.Max(minA.X, minB.X);
        var overlapY = MathF.Min(maxA.Y, maxB.Y) - MathF.Max(minA.Y, minB.Y);

        var normal = Vector2.Zero;
        var penetration = 0f;

        if (overlapX < overlapY)
        {
            normal = centerA.X < centerB.X ? new Vector2(-1, 0) : new Vector2(1, 0);
            penetration = overlapX;
        }
        else
        {
            normal = centerA.Y < centerB.Y ? new Vector2(0, -1) : new Vector2(0, 1);
            penetration = overlapY;
        }

        info = new CollisionInfo2D
        {
            Hit = true,
            Normal = new Vector3(normal.X, normal.Y, 0),
            PenetrationDepth = penetration,
            Point = new Vector3((centerA.X + centerB.X) * 0.5f, (centerA.Y + centerB.Y) * 0.5f, 0),
        };

        return true;
    }

    private bool CheckCircleCircle2D(Vector2 centerA, float radiusA, Vector2 centerB, float radiusB, out CollisionInfo2D info)
    {
        info = default;

        var dist = centerA - centerB;
        var distSq = dist.X * dist.X + dist.Y * dist.Y;
        var radiusSum = radiusA + radiusB;

        if (distSq > radiusSum * radiusSum)
            return false;

        var distance = MathF.Sqrt(distSq);
        var normal = distance > 0 ? dist / distance : new Vector2(1, 0);
        var penetration = radiusSum - distance;

        info = new CollisionInfo2D
        {
            Hit = true,
            Normal = new Vector3(normal.X, normal.Y, 0),
            PenetrationDepth = penetration,
            Point = new Vector3(centerB.X + normal.X * radiusB, centerB.Y + normal.Y * radiusB, 0),
        };

        return true;
    }

    private bool CheckBoxCircle2D(Vector2 boxCenter, Vector3 boxSize, Vector2 circleCenter, float radius, out CollisionInfo2D info)
    {
        info = default;

        var halfSize = new Vector2(boxSize.X, boxSize.Y) * 0.5f;
        var boxMin = boxCenter - halfSize;
        var boxMax = boxCenter + halfSize;

        // 箱に対する円の中心の最近点をクランプ
        var closestX = MathF.Clamp(circleCenter.X, boxMin.X, boxMax.X);
        var closestY = MathF.Clamp(circleCenter.Y, boxMin.Y, boxMax.Y);
        var closest = new Vector2(closestX, closestY);

        var dist = circleCenter - closest;
        var distSq = dist.X * dist.X + dist.Y * dist.Y;

        if (distSq > radius * radius)
            return false;

        var distance = MathF.Sqrt(distSq);
        var normal = distance > 0 ? dist / distance : new Vector2(1, 0);
        var penetration = radius - distance;

        info = new CollisionInfo2D
        {
            Hit = true,
            Normal = new Vector3(normal.X, normal.Y, 0),
            PenetrationDepth = penetration,
            Point = new Vector3(closest.X, closest.Y, 0),
        };

        return true;
    }
}

/// <summary>2D衝突情報</summary>
public struct CollisionInfo2D
{
    public bool Hit;
    public Vector3 Normal;
    public float PenetrationDepth;
    public Vector3 Point;
}

/// <summary>
    /// キャラクターコントローラー（3D）。
    /// 簡易的なカプセル衝突と地面判定を提供。
    /// </summary>
    public class CharacterController : IPhysicsObject
    {
        public int Id { get; } = 0;
        public bool IsActive { get; set; } = true;

        public Vector3 Position { get; set; }
        public Vector3 Velocity { get; set; }
        public float Radius { get; set; } = 0.5f;
        public float Height { get; set; } = 1.8f;
        public float MoveSpeed { get; set; } = 5.0f;
        public float JumpForce { get; set; } = 8.0f;
        public bool IsGrounded { get; private set; }

        private readonly SimplePhysicsSystem _physics;
        private Vector3 _moveInput;

        public CharacterController(SimplePhysicsSystem physics, Vector3 startPosition)
        {
            _physics = physics;
            Position = startPosition;
        }

        public void Move(Vector3 inputDirection, float deltaTime)
        {
            if (!IsActive) return;

            _moveInput = inputDirection;
            if (_moveInput.Length() > 1.0f)
                _moveInput = _moveInput.Normalized();

            var move = _moveInput * MoveSpeed * deltaTime;
            Position += new Vector3(move.X, 0, move.Z);

            // 重力適用
            if (!IsGrounded)
            {
                Velocity += new Vector3(0, -9.81f, 0) * deltaTime;
                Position += Velocity * deltaTime;
            }
            else
            {
                Velocity = new Vector3(0, 0, 0);
            }
        }

        public void Jump()
        {
            if (IsGrounded && IsActive)
            {
                Velocity = new Vector3(0, JumpForce, 0);
                IsGrounded = false;
            }
        }

        public void SetGrounded(bool grounded)
        {
            IsGrounded = grounded;
        }
    }

    /// <summary>2Dベクトル（軽量）</summary>
    public struct Vector2
{
    public float X;
    public float Y;

    public static readonly Vector2 Zero = new(0, 0);
    public static readonly Vector2 One = new(1, 1);

    public Vector2(float x, float y)
    {
        X = x;
        Y = y;
    }

    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2 operator *(Vector2 a, float b) => new(a.X * b, a.Y * b);
    public static Vector2 operator /(Vector2 a, float b) => new(a.X / b, a.Y / b);

    public float LengthSquared() => X * X + Y * Y;
    public float Length() => MathF.Sqrt(LengthSquared());
    public Vector2 Normalized()
    {
        var len = Length();
        return len > 0 ? this / len : Zero;
    }

    public static float Distance(Vector2 a, Vector2 b) => (a - b).Length();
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