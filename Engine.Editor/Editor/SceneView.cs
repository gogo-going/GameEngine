using ImGui.NET;
using System.Numerics;
using GameEngine.Core.Math;
using GameEngine.Core.Graphics;
using GameEngine.Core.Rendering;

namespace GameEngine.Editor.Editor;

/// <summary>
/// シーンビュー（実際の3D/2Dレンダリングビューポート）。
/// カメラ操作（パン・ズーム・回転）と、レンダリング結果の表示を行う。
/// </summary>
public class SceneView
{
    private Camera _camera;
    private IGraphicsDevice? _device;
    private bool _isMouseOver;
    private Vector2 _mousePosition;
    private Vector2 _lastMousePosition;
    private bool _isOrbiting;
    private bool _isPanning;
    private bool _isZooming;

    // カメラ操作パラメータ
    private float _orbitAngleX; // 上下回転
    private float _orbitAngleY; // 左右回転
    private float _orbitDistance = 5.0f; // カメラとターゲットの距離
    private Vector3 _orbitTarget = Vector3.Zero; // 注視点

    /// <summary>カメラ</summary>
    public Camera Camera => _camera;

    /// <summary>ビューポートサイズ</summary>
    public Vector2 ViewportSize { get; private set; }

    /// <summary>ビューポートテクスチャ（レンダリング結果）</summary>
    public ITexture? ViewportTexture { get; private set; }

    public SceneView(Camera camera, IGraphicsDevice? device = null)
    {
        _camera = camera;
        _device = device;
    }

    /// <summary>グラフィックデバイスを設定</summary>
    public void SetDevice(IGraphicsDevice device)
    {
        _device = device;
    }

    /// <summary>ウィンドウを描画</summary>
    public void Render(Scene scene)
    {
        ImGui.Begin("Scene");

        // ツールバー
        RenderToolbar();

        ImGui.Separator();

        // ビューポート領域
        var viewportSize = ImGui.GetContentRegionAvail();
        if (viewportSize.X > 0 && viewportSize.Y > 0)
        {
            ViewportSize = viewportSize;

            // カメラのアスペクト比を更新
            _camera.AspectRatio = viewportSize.X / viewportSize.Y;

            // 入力処理
            HandleInput(viewportSize);

            // カメラ行列を更新
            UpdateCameraMatrices();

            // ビューポート描画（実際のレンダリング結果またはプレースホルダー）
            RenderViewport(viewportSize);
        }

        ImGui.End();
    }

    private void RenderToolbar()
    {
        // ビューモード切替
        if (ImGui.Button("Perspective"))
        {
            _camera.FieldOfView = MathF.PI / 4.0f;
        }
        ImGui.SameLine();
        if (ImGui.Button("Orthographic"))
        {
            _camera.FieldOfView = 0; // 正交投影フラグ（簡易）
        }
        ImGui.SameLine();
        if (ImGui.Button("Reset Camera"))
        {
            _orbitAngleX = 0;
            _orbitAngleY = 0;
            _orbitDistance = 5.0f;
            _orbitTarget = Vector3.Zero;
        }

        ImGui.SameLine();
        ImGui.Text($"FPS: {ImGui.GetIO().Framerate:F1}");
    }

    private void HandleInput(Vector2 viewportSize)
    {
        var io = ImGui.GetIO();
        _mousePosition = io.MousePos;
        _isMouseOver = _mousePosition.X >= ImGui.GetWindowPos().X &&
                       _mousePosition.Y >= ImGui.GetWindowPos().Y &&
                       _mousePosition.X < ImGui.GetWindowPos().X + viewportSize.X &&
                       _mousePosition.Y < ImGui.GetWindowPos().Y + viewportSize.Y;

        if (!_isMouseOver)
        {
            _lastMousePosition = _mousePosition;
            return;
        }

        var delta = _mousePosition - _lastMousePosition;
        _lastMousePosition = _mousePosition;

        // 右クリックドラッグ：オービット（回転）
        if (ImGui.IsMouseDown(ImGuiMouseButton.Right))
        {
            _isOrbiting = true;
            _orbitAngleY += delta.X * 0.005f;
            _orbitAngleX += delta.Y * 0.005f;
            _orbitAngleX = Math.Clamp(_orbitAngleX, -MathF.PI / 2 + 0.01f, MathF.PI / 2 - 0.01f);
        }
        else
        {
            _isOrbiting = false;
        }

        // 中クリックドラッグ：パン
        if (ImGui.IsMouseDown(ImGuiMouseButton.Middle))
        {
            _isPanning = true;
            var panSpeed = 0.001f * _orbitDistance;
            _orbitTarget -= new Vector3(delta.X * panSpeed, -delta.Y * panSpeed, 0);
        }
        else
        {
            _isPanning = false;
        }

        // ホイール：ズーム
        var scroll = io.MouseWheel;
        if (Math.Abs(scroll) > 0.001f)
        {
            _isZooming = true;
            _orbitDistance *= 1.0f - scroll * 0.1f;
            _orbitDistance = Math.Clamp(_orbitDistance, 0.5f, 100.0f);
        }
        else
        {
            _isZooming = false;
        }

        // キーボード操作（WASDで移動、Q/Eで上下）
        var moveSpeed = 0.1f * _orbitDistance;
        if (ImGui.IsKeyDown(ImGuiKey.W)) _orbitTarget += GetForward() * moveSpeed;
        if (ImGui.IsKeyDown(ImGuiKey.S)) _orbitTarget -= GetForward() * moveSpeed;
        if (ImGui.IsKeyDown(ImGuiKey.A)) _orbitTarget -= GetRight() * moveSpeed;
        if (ImGui.IsKeyDown(ImGuiKey.D)) _orbitTarget += GetRight() * moveSpeed;
        if (ImGui.IsKeyDown(ImGuiKey.Q)) _orbitTarget += Vector3.UnitY * moveSpeed;
        if (ImGui.IsKeyDown(ImGuiKey.E)) _orbitTarget -= Vector3.UnitY * moveSpeed;
    }

    private void UpdateCameraMatrices()
    {
        // オービットカメラの位置を計算
        var offset = new Vector3(
            _orbitDistance * MathF.Cos(_orbitAngleX) * MathF.Sin(_orbitAngleY),
            _orbitDistance * MathF.Sin(_orbitAngleX),
            _orbitDistance * MathF.Cos(_orbitAngleX) * MathF.Cos(_orbitAngleY)
        );

        _camera.Position = _orbitTarget + offset;
        _camera.Target = _orbitTarget;
        _camera.Up = Vector3.UnitY;
    }

    private Vector3 GetForward()
    {
        var offset = new Vector3(
            MathF.Cos(_orbitAngleX) * MathF.Sin(_orbitAngleY),
            MathF.Sin(_orbitAngleX),
            MathF.Cos(_orbitAngleX) * MathF.Cos(_orbitAngleY)
        );
        return -offset; // カメラが注視点を見ている方向
    }

    private Vector3 GetRight()
    {
        var forward = GetForward();
        return Vector3.Normalize(Vector3.Cross(forward, Vector3.UnitY));
    }

    private void RenderViewport(Vector2 size)
    {
        var drawList = ImGui.GetWindowDrawList();
        var cursorPos = ImGui.GetCursorScreenPos();

        // ビューポート背景
        drawList.AddRectFilled(cursorPos, cursorPos + size, ImGui.GetColorU32(new Vector4(0.1f, 0.1f, 0.1f, 1)));

        // グリッド表示（簡易）
        DrawGrid(drawList, cursorPos, size);

        // 実際のレンダリング結果がある場合はテクスチャを表示
        if (ViewportTexture != null)
        {
            // 実際にはレンダリング結果をテクスチャとして表示
            // 現在はプレースホルダー
            ImGui.Image(ViewportTexture, size);
        }
        else
        {
            // プレースホルダー：シーンビュー表示
            var center = cursorPos + size * 0.5f;
            drawList.AddText(cursorPos + new Vector2(10, 10), ImGui.GetColorU32(new Vector4(0.7f, 0.7f, 0.7f, 1)), "Scene View");
            drawList.AddText(cursorPos + new Vector2(10, 30), ImGui.GetColorU32(new Vector4(0.5f, 0.5f, 0.5f, 1)), $"Size: {size.X:F0}x{size.Y:F0}");
            drawList.AddText(cursorPos + new Vector2(10, 50), ImGui.GetColorU32(new Vector4(0.5f, 0.5f, 0.5f, 1)), $"Camera: ({_camera.Position.X:F2}, {_camera.Position.Y:F2}, {_camera.Position.Z:F2})");
        }

        // ビューポート枠
        drawList.AddRect(cursorPos, cursorPos + size, ImGui.GetColorU32(new Vector4(0.3f, 0.3f, 0.3f, 1)));
    }

    private void DrawGrid(ImDrawListPtr drawList, Vector2 origin, Vector2 size)
    {
        var gridColor = ImGui.GetColorU32(new Vector4(0.2f, 0.2f, 0.2f, 1));
        var gridSize = 20.0f;
        var cellCountX = (int)(size.X / gridSize);
        var cellCountY = (int)(size.Y / gridSize);

        for (int i = 0; i <= cellCountX; i++)
        {
            var x = origin.X + i * gridSize;
            drawList.AddLine(new Vector2(x, origin.Y), new Vector2(x, origin.Y + size.Y), gridColor);
        }

        for (int j = 0; j <= cellCountY; j++)
        {
            var y = origin.Y + j * gridSize;
            drawList.AddLine(new Vector2(origin.X, y), new Vector2(origin.X + size.X, y), gridColor);
        }
    }

    /// <summary>ビューポートテクスチャを設定（レンダリング結果を反映）</summary>
    public void SetViewportTexture(ITexture? texture)
    {
        ViewportTexture = texture;
    }
}