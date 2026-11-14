namespace GameEngine.Core.Math;

/// <summary>
/// クォータニオン（軽量実装）。
/// 回転を表現し、ジマールロックを回避するために使用する。
/// </summary>
public readonly struct Quaternion
{
    public static readonly Quaternion Identity = new(0, 0, 0, 1);

    public float X { get; }
    public float Y { get; }
    public float Z { get; }
    public float W { get; }

    public Quaternion(float x, float y, float z, float w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    public float LengthSquared() => X * X + Y * Y + Z * Z + W * W;
    public float Length() => MathF.Sqrt(LengthSquared());
    public Quaternion Normalized()
    {
        var len = Length();
        return len > 0 ? this / len : Identity;
    }

    public static Quaternion operator *(Quaternion a, Quaternion b) => new(
        a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y,
        a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
        a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W,
        a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z);

    public static Vector3 operator *(Quaternion q, Vector3 v)
    {
        // q * v * q^(-1)
        var uv = q.X * v.X + q.Y * v.Y + q.Z * v.Z;
        var uuv = new Vector3(
            q.Y * v.Z - q.Z * v.Y,
            q.Z * v.X - q.X * v.Z,
            q.X * v.Y - q.Y * v.X);
        return v + 2.0f * (q.W * uuv + new Vector3(q.X, q.Y, q.Z).Cross(uuv));
    }

    public static Quaternion CreateFromAxisAngle(Vector3 axis, float angle)
    {
        var halfAngle = angle * 0.5f;
        var s = MathF.Sin(halfAngle);
        var c = MathF.Cos(halfAngle);
        var normalizedAxis = axis.Normalized();
        return new Quaternion(
            normalizedAxis.X * s,
            normalizedAxis.Y * s,
            normalizedAxis.Z * s,
            c).Normalized();
    }

    public Matrix4x4 ToMatrix()
    {
        var x2 = X * X;
        var y2 = Y * Y;
        var z2 = Z * Z;
        var xy = X * Y;
        var xz = X * Z;
        var yz = Y * Z;
        var wx = W * X;
        var wy = W * Y;
        var wz = W * Z;

        return new Matrix4x4(
            1 - 2 * (y2 + z2), 2 * (xy - wz), 2 * (xz + wy), 0,
            2 * (xy + wz), 1 - 2 * (x2 + z2), 2 * (yz - wx), 0,
            2 * (xz - wy), 2 * (yz + wx), 1 - 2 * (x2 + y2), 0,
            0, 0, 0, 1);
    }

    public override string ToString() => $"({X}, {Y}, {Z}, {W})";
}