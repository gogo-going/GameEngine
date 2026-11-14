namespace GameEngine.Core.Math;

/// <summary>
/// 4D ベクトル（軽量実装）。
/// </summary>
public readonly struct Vector4
{
    public static readonly Vector4 Zero = new(0, 0, 0, 0);
    public static readonly Vector4 One = new(1, 1, 1, 1);
    public static readonly Vector4 UnitW = new(0, 0, 0, 1);

    public float X { get; }
    public float Y { get; }
    public float Z { get; }
    public float W { get; }

    public Vector4(float x, float y, float z, float w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    public Vector4(Vector3 xyz, float w) : this(xyz.X, xyz.Y, xyz.Z, w) { }

    public float LengthSquared() => X * X + Y * Y + Z * Z + W * W;
    public float Length() => MathF.Sqrt(LengthSquared());
    public Vector4 Normalized()
    {
        var len = Length();
        return len > 0 ? this / len : Zero;
    }

    public static Vector4 operator +(Vector4 a, Vector4 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    public static Vector4 operator -(Vector4 a, Vector4 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    public static Vector4 operator *(Vector4 a, float b) => new(a.X * b, a.Y * b, a.Z * b, a.W * b);
    public static Vector4 operator /(Vector4 a, float b) => new(a.X / b, a.Y / b, a.Z / b, a.W / b);
    public static bool operator ==(Vector4 a, Vector4 b) => a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
    public static bool operator !=(Vector4 a, Vector4 b) => !(a == b);

    public override bool Equals(object? obj) => obj is Vector4 other && this == other;
    public override int GetHashCode() => HashCode.Combine(X, Y, Z, W);
    public override string ToString() => $"({X}, {Y}, {Z}, {W})";
}