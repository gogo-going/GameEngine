namespace GameEngine.Core.Math;

/// <summary>
/// 数学ユーティリティクラス。
/// </summary>
public static class MathHelper
{
    public const float Pi = MathF.PI;
    public const float PiOver2 = MathF.PI / 2.0f;
    public const float PiOver4 = MathF.PI / 4.0f;
    public const float TwoPi = MathF.PI * 2.0f;
    public const float RadToDeg = 180.0f / MathF.PI;
    public const float DegToRad = MathF.PI / 180.0f;

    public static float ToRadians(float degrees) => degrees * DegToRad;
    public static float ToDegrees(float radians) => radians * RadToDeg;

    public static float Clamp(float value, float min, float max) =>
        value < min ? min : value > max ? max : value;

    public static float Lerp(float a, float b, float t) => a + (b - a) * t;

    public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * t;

    public static Quaternion Slerp(Quaternion a, Quaternion b, float t)
    {
        var dot = a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;

        // 最短パスを取るためにドット積が負なら反転
        if (dot < 0)
        {
            b = new Quaternion(-b.X, -b.Y, -b.Z, -b.W);
            dot = -dot;
        }

        if (dot > 0.9995f)
        {
            var result = new Quaternion(
                a.X + (b.X - a.X) * t,
                a.Y + (b.Y - a.Y) * t,
                a.Z + (b.Z - a.Z) * t,
                a.W + (b.W - a.W) * t);
            return result.Normalized();
        }

        var theta = MathF.Acos(Clamp(dot, -1, 1));
        var sinTheta = MathF.Sin(theta);
        var factorA = MathF.Sin((1 - t) * theta) / sinTheta;
        var factorB = MathF.Sin(t * theta) / sinTheta;

        return new Quaternion(
            a.X * factorA + b.X * factorB,
            a.Y * factorA + b.Y * factorB,
            a.Z * factorA + b.Z * factorB,
            a.W * factorA + b.W * factorB);
    }
}