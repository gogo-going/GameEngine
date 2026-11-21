namespace GameEngine.Render3D.Cameras;

using GameEngine.Core.Math;

/// <summary>
/// 3Dカメラシステム。
/// 位置・ターゲット・上方向からビュー行列を、視野角・アスペクト比・ニア/ファー平面から
/// 透視投影行列を生成する。
/// </summary>
public class Camera3D
{
    public Vector3 Position { get; set; } = new(0, 0, -5);
    public Vector3 Target { get; set; } = Vector3.Zero;
    public Vector3 Up { get; set; } = Vector3.UnitY;

    public float FieldOfView { get; set; } = MathF.PI / 4.0f; // 45度
    public float AspectRatio { get; set; } = 16.0f / 9.0f;
    public float NearPlane { get; set; } = 0.1f;
    public float FarPlane { get; set; } = 100.0f;

    /// <summary>ビュー行列（カメラ変換）</summary>
    public Matrix4x4 ViewMatrix => Matrix4x4.CreateLookAt(Position, Target, Up);

    /// <summary>プロジェクション行列（透視投影）</summary>
    public Matrix4x4 ProjectionMatrix => Matrix4x4.CreatePerspectiveFieldOfView(
        FieldOfView, AspectRatio, NearPlane, FarPlane);

    /// <summary>ビュー×プロジェクション合成行列</summary>
    public Matrix4x4 ViewProjectionMatrix => ViewMatrix * ProjectionMatrix;

    /// <summary>カメラをターゲットに向ける</summary>
    public void LookAt(Vector3 target, Vector3? up = null)
    {
        Target = target;
        if (up.HasValue)
            Up = up.Value;
    }

    /// <summary>カメラを移動</summary>
    public void Move(Vector3 offset)
    {
        Position += offset;
        Target += offset;
    }

    /// <summary>ビューポートサイズに基づいてアスペクト比を更新</summary>
    public void SetViewport(int width, int height)
    {
        AspectRatio = height > 0 ? (float)width / height : 1.0f;
    }
}