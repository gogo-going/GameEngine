using ImGui.NET;
using System.Numerics;
using GameEngine.Core.Math;
using GameEngine.Core.Graphics;
using GameEngine.Core.Rendering;

namespace GameEngine.Editor.Editor;

/// <summary>
/// ゲームビュー（実行時プレビュー）。
/// ゲーム実行時の画面をプレビュー表示する。アスペクト比固定、
/// スケールモード（フィット・ストレッチ・オリジナルサイズ）をサポート。
/// </summary>
public class GameView
{
    private Camera _camera;
    private IGraphicsDevice? _device;
    private bool _isPlaying = false;
    private bool _isFocused = false;
    private Vector2 _viewportSize;
    private float _aspectRatio = 16.0f / 9.0f;
    private ScaleMode _scaleMode = ScaleMode.Fit;

    /// <summary>カメラ</summary>
    public Camera Camera => _camera;

    /// <summary>再生中か</summary>
    public bool IsPlaying => _isPlaying;

    /// <summary>アスペクト比</summary>
    public float AspectRatio
    {
        get => _aspectRatio;
        set => _aspectRatio = value;
    }

    /// <summary>スケールモード</summary>
    public ScaleMode ScaleMode
    {
        get => _scaleMode;
        set => _scaleMode = value;
    }

    /// <summary>ビューポートサイズ</summary>
    public Vector2 ViewportSize => _viewportSize;

    /// <summary>ビューポートテクスチャ（レンダリング結果）</summary>
    public ITexture? ViewportTexture { get; set; }

    /// <summary>再生状態変更イベント</summary>
    public Action<bool>? OnPlayStateChanged;

    public GameView(Camera camera, IGraphicsDevice? device = null)
    {
        _camera = camera;
        _device = device;
        _camera.AspectRatio = _aspectRatio;
    }

    /// <summary>ウィンドウを描画</summary>
    public void Render()
    {
        ImGui.Begin("Game");

        // ツールバー
        RenderToolbar();

        ImGui.Separator();

        // ビューポート領域
        var availableSize = ImGui.GetContentRegionAvail();
        CalculateViewportSize(availableSize);

        // ビューポート描画
        RenderViewport();

        ImGui.End();
    }

    private void RenderToolbar()
    {
        // 再生/一時停止ボタン
        if (_isPlaying)
        {
            if (ImGui.Button("Pause", new Vector2(60, 0)))
            {
                _isPlaying = false;
                OnPlayStateChanged?.Invoke(false);
            }
            ImGui.SameLine();
            if (ImGui.Button("Step", new Vector2(50, 0)))
            {
                // ステップ実行（1フレーム進める）
            }
        }
        else
        {
            if (ImGui.Button("Play", new Vector2(50, 0)))
            {
                _isPlaying = true;
                OnPlayStateChanged?.Invoke(true);
            }
        }

        ImGui.SameLine();

        // スケールモード
        ImGui.Text("Scale:");
        ImGui.SameLine();
        if (_scaleMode == ScaleMode.Fit)
        {
            if (ImGui.Button("Fit##Scale")) _scaleMode = ScaleMode.Fit;
        }
        else
        {
            if (ImGui.Button("Fit##Scale")) _scaleMode = ScaleMode.Fit;
        }
        ImGui.SameLine();
        if (_scaleMode == ScaleMode.Stretch)
        {
            if (ImGui.Button("Stretch##Scale")) _scaleMode = ScaleMode.Stretch;
        }
        else
        {
            if (ImGui.Button("Stretch##Scale")) _scaleMode = ScaleMode.Stretch;
        }
        ImGui.SameLine();
        if (_scaleMode == ScaleMode.Original)
        {
            if (ImGui.Button("Original##Scale")) _scaleMode = ScaleMode.Original;
        }
        else
        {
            if (ImGui.Button("Original##Scale")) _scaleMode = ScaleMode.Original;
        }

        ImGui.SameLine();

        // アスペクト比
        ImGui.PushItemWidth(100);
        var aspectText = $"{_aspectRatio:F2}";
        if (ImGui.InputFloat("Aspect", ref _aspectRatio, 0.1f))
        {
            _aspectRatio = Math.Clamp(_aspectRatio, 0.1f, 10.0f);
            _camera.AspectRatio = _aspectRatio;
        }
        ImGui.PopItemWidth();

        ImGui.SameLine();

        // フォーカス状態
        if (_isFocused)
        {
            ImGui.TextColored(new Vector4(0, 1, 0, 1), "● Focused");
        }
        else
        {
            ImGui.TextColored(new Vector4(0.5f, 0.5f, 0.5f, 1), "○ Unfocused");
        }
    }

    private void CalculateViewportSize(Vector2 availableSize)
    {
        switch (_scaleMode)
        {
            case ScaleMode.Fit:
                // アスペクト比を維持してフィット
                var scale = Math.Min(availableSize.X / _aspectRatio, availableSize.Y);
                _viewportSize = new Vector2(_aspectRatio * scale, scale);
                break;

            case ScaleMode.Stretch:
                _viewportSize = availableSize;
                break;

            case ScaleMode.Original:
                var baseHeight = 720.0f;
                var baseWidth = baseHeight * _aspectRatio;
                if (baseWidth > availableSize.X || baseHeight > availableSize.Y)
                {
                    var s = Math.Min(availableSize.X / baseWidth, availableSize.Y / baseHeight);
                    _viewportSize = new Vector2(baseWidth * s, baseHeight * s);
                }
                else
                {
                    _viewportSize = new Vector2(baseWidth, baseHeight);
                }
                break;
        }

        // ビューポートを中央に配置
        _viewportOffset = new Vector2(
            (availableSize.X - _viewportSize.X) * 0.5f,
            (availableSize.Y - _viewportSize.Y) * 0.5f
        );
    }

    private Vector2 _viewportOffset;

    private void RenderViewport()
    {
        var drawList = ImGui.GetWindowDrawList();
        var cursorPos = ImGui.GetCursorScreenPos();
        var viewportPos = cursorPos + _viewportOffset;

        // 外側の背景（レターボックス）
        drawList.AddRectFilled(cursorPos, cursorPos + ImGui.GetContentRegionAvail(), ImGui.GetColorU32(new Vector4(0.1f, 0.1f, 0.1f, 1)));

        // ビューポート領域
        if (_viewportSize.X > 0 && _viewportSize.Y > 0)
        {
            drawList.AddRectFilled(viewportPos, viewportPos + _viewportSize, ImGui.GetColorU32(new Vector4(0.05f, 0.05f, 0.05f, 1)));

            // 実際のレンダリング結果がある場合は表示
            if (ViewportTexture != null)
            {
                ImGui.SetCursorScreenPos(viewportPos);
                ImGui.Image(ViewportTexture, _viewportSize);
            }
            else
            {
                // プレースホルダー
                var center = viewportPos + _viewportSize * 0.5f;
                drawList.AddText(viewportPos + new Vector2(10, 10), ImGui.GetColorU32(new Vector4(0.7f, 0.7f, 0.7f, 1)), "Game View");
                drawList.AddText(viewportPos + new Vector2(10, 30), ImGui.GetColorU32(new Vector4(0.5f, 0.5f, 0.5f, 1)), $"Size: {_viewportSize.X:F0}x{_viewportSize.Y:F0}");
                drawList.AddText(viewportPos + new Vector2(10, 50), ImGui.GetColorU32(new Vector4(0.5f, 0.5f, 0.5f, 1)), $"Aspect: {_aspectRatio:F2}");
                drawList.AddText(viewportPos + new Vector2(10, 70), ImGui.GetColorU32(new Vector4(0.5f, 0.5f, 0.5f, 1)), _isPlaying ? "Playing..." : "Not Playing");
            }

            // ビューポート枠
            var borderColor = _isFocused
                ? ImGui.GetColorU32(new Vector4(0, 1, 0, 1))
                : ImGui.GetColorU32(new Vector4(0.3f, 0.3f, 0.3f, 1));
            drawList.AddRect(viewportPos, viewportPos + _viewportSize, borderColor);
        }

        // マウスフォーカス検出
        var io = ImGui.GetIO();
        var mousePos = io.MousePos;
        _isFocused = mousePos.X >= viewportPos.X &&
                     mousePos.Y >= viewportPos.Y &&
                     mousePos.X < viewportPos.X + _viewportSize.X &&
                     mousePos.Y < viewportPos.Y + _viewportSize.Y &&
                     _viewportSize.X > 0 && _viewportSize.Y > 0;
    }

    /// <summary>再生状態を設定</summary>
    public void SetPlaying(bool playing)
    {
        if (_isPlaying != playing)
        {
            _isPlaying = playing;
            OnPlayStateChanged?.Invoke(playing);
        }
    }

    /// <summary>カメラのアスペクト比を更新</summary>
    public void UpdateCameraAspect(float width, float height)
    {
        if (height > 0)
        {
            _camera.AspectRatio = width / height;
        }
    }
}

/// <summary>スケールモード</summary>
public enum ScaleMode
{
    Fit,      // アスペクト比維持でフィット
    Stretch,  // 伸ばして表示
    Original, // オリジナルサイズ
}