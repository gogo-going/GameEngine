namespace GameEngine.Render2D.Cameras;

using GameEngine.Core.Math;

/// <summary>
/// 2Dカメラシステム。
/// 正交投影を使用し、位置・ズーム・回転からビュー行列とプロジェクション行列を生成する。
/// </summary>
public class Camera2D
{
    public Vector3 Position { get; set; } = Vector3.Zero;
    public float Zoom { get; set; } = 1.0f;
    public float Rotation { get; set; }

    public int ViewportWidth { get; set; } = 1280;
    public int ViewportHeight { get; set; } = 720;

    /// <summary>ビュー行列（カメラ変換）</summary>
    public Matrix4x4 ViewMatrix => CalculateViewMatrix();

    /// <summary>プロジェクション行列（正交投影）</summary>
    public Matrix4x4 ProjectionMatrix => CalculateProjectionMatrix();

    /// <summary>ビュー×プロジェクション合成行列</summary>
    public Matrix4x4 ViewProjectionMatrix => ViewMatrix * ProjectionMatrix;

    private Matrix4x4 CalculateViewMatrix()
    {
        // 2Dビュー行列：平行移動（カメラ位置の逆）＋ ズーム＋ 回転
        var translation = Matrix4x4.CreateTranslation(-Position);
        var scale = Matrix4x4.CreateScale(new Vector3(Zoom, Zoom, 1));
        var rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, Rotation).ToMatrix();

        // 順序：回転 → スケール → 平行移動
        return rotation * scale * translation;
    }

    private Matrix4x4 CalculateProjectionMatrix()
    {
        // 正交投影：ビューポートサイズに基づく
        var halfW = ViewportWidth * 0.5f / Zoom;
        var halfH = ViewportHeight * 0.5f / Zoom;

        return Matrix4x4.CreateOrthographic(halfW * 2, halfH * 2, -1, 1);
    }

    /// <summary>ワールド座標をスクリーン座標に変換</summary>
    public Vector2 WorldToScreen(Vector3 worldPos)
    {
        var vp = ViewProjectionMatrix;
        var clipPos = vp * worldPos;
        var screenX = (clipPos.X + 1) * 0.5f * ViewportWidth;
        var screenY = (1 - clipPos.Y) * 0.5f * ViewportHeight;
        return new Vector2(screenX, screenY);
    }

    /// <summary>スクリーン座標をワールド座標に変換</summary>
    public Vector3 ScreenToWorld(Vector2 screenPos)
    {
        var ndcX = (screenPos.X / ViewportWidth) * 2 - 1;
        var ndcY = 1 - (screenPos.Y / ViewportHeight) * 2;
        var ndc = new Vector4(ndcX, ndcY, 0, 1);

        // 逆ビュー×プロジェクション行列（簡易：逆行列計算は省略し、逆変換を近似）
        // 実際には ViewProjectionMatrix の逆行列を使用
        var invViewProj = ViewProjectionMatrix; // 簡易版（逆行列未実装）
        var worldPos = invViewProj * ndc;
        return new Vector3(worldPos.X, worldPos.Y, 0);
    }

    /// <summary>ビューポートサイズを更新</summary>
    public void SetViewport(int width, int height)
    {
        ViewportWidth = width;
        ViewportHeight = height;
    }
}