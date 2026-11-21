namespace GameEngine.Core.Math;

/// <summary>
/// 4x4 行列（軽量実装、列優先）。
/// </summary>
public readonly struct Matrix4x4
{
    public static readonly Matrix4x4 Identity = new(
        1, 0, 0, 0,
        0, 1, 0, 0,
        0, 0, 1, 0,
        0, 0, 0, 1);

    public readonly float M11, M12, M13, M14;
    public readonly float M21, M22, M23, M24;
    public readonly float M31, M32, M33, M34;
    public readonly float M41, M42, M43, M44;

    public Matrix4x4(
        float m11, float m12, float m13, float m14,
        float m21, float m22, float m23, float m24,
        float m31, float m32, float m33, float m34,
        float m41, float m42, float m43, float m44)
    {
        M11 = m11; M12 = m12; M13 = m13; M14 = m14;
        M21 = m21; M22 = m22; M23 = m23; M24 = m24;
        M31 = m31; M32 = m32; M33 = m33; M34 = m34;
        M41 = m41; M42 = m42; M43 = m43; M44 = m44;
    }

    public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b) => new(
        a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
        a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
        a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
        a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,

        a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
        a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
        a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
        a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44,

        a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
        a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
        a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
        a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44,

        a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
        a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
        a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43,
        a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44);

    public static Vector3 operator *(Matrix4x4 m, Vector3 v)
    {
        var w = v.X * m.M14 + v.Y * m.M24 + v.Z * m.M34 + m.M44;
        return new Vector3(
            (v.X * m.M11 + v.Y * m.M21 + v.Z * m.M31 + m.M41) / w,
            (v.X * m.M12 + v.Y * m.M22 + v.Z * m.M32 + m.M42) / w,
            (v.X * m.M13 + v.Y * m.M23 + v.Z * m.M33 + m.M43) / w);
    }

    public static Matrix4x4 CreateTranslation(Vector3 position) => new(
        1, 0, 0, 0,
        0, 1, 0, 0,
        0, 0, 1, 0,
        position.X, position.Y, position.Z, 1);

    public static Matrix4x4 CreateScale(Vector3 scale) => new(
        scale.X, 0, 0, 0,
        0, scale.Y, 0, 0,
        0, 0, scale.Z, 0,
        0, 0, 0, 1);

    public static Matrix4x4 CreatePerspectiveFieldOfView(float fov, float aspect, float nearPlane, float farPlane)
    {
        var yScale = 1.0f / MathF.Tan(fov * 0.5f);
        var xScale = yScale / aspect;
        var frustumLength = farPlane - nearPlane;

        return new Matrix4x4(
            xScale, 0, 0, 0,
            0, yScale, 0, 0,
            0, 0, farPlane / frustumLength, 1,
            0, 0, -nearPlane * farPlane / frustumLength, 0);
    }

    public static Matrix4x4 CreateLookAt(Vector3 eye, Vector3 target, Vector3 up)
    {
        var zAxis = (eye - target).Normalized();
        var xAxis = up.Cross(zAxis).Normalized();
        var yAxis = zAxis.Cross(xAxis);

        return new Matrix4x4(
            xAxis.X, yAxis.X, zAxis.X, 0,
            xAxis.Y, yAxis.Y, zAxis.Y, 0,
            xAxis.Z, yAxis.Z, zAxis.Z, 0,
            -xAxis.Dot(eye), -yAxis.Dot(eye), -zAxis.Dot(eye), 1);
    }

    /// <summary>正交投影行列を作成</summary>
public static Matrix4x4 CreateOrthographic(float width, float height, float zNear, float zFar)
{
    return new Matrix4x4(
        2.0f / width, 0, 0, 0,
        0, 2.0f / height, 0, 0,
        0, 0, -2.0f / (zFar - zNear), 0,
        0, 0, -(zFar + zNear) / (zFar - zNear), 1);
}

public override string ToString() =>
        $"[{M11}, {M12}, {M13}, {M14}]\n[{M21}, {M22}, {M23}, {M24}]\n[{M31}, {M32}, {M33}, {M34}]\n[{M41}, {M42}, {M43}, {M44}]";
}