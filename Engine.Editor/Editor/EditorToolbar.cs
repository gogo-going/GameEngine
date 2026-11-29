using ImGui.NET;
using System.Numerics;
using GameEngine.Core;

namespace GameEngine.Editor.Editor;

/// <summary>
/// エディターツールバー。
/// 再生/一時停止/ステップ実行、エディターモード切り替え、
/// グリッドスナップ設定などを含むメインツールバー。
/// </summary>
public class EditorToolbar
{
    private GameLoopManager _gameLoop;
    private EditorMode _mode = EditorMode.View;

    /// <summary>再生状態変更イベント</summary>
    public Action<bool>? OnPlayStateChanged;

    /// <summary>モード変更イベント</summary>
    public Action<EditorMode>? OnModeChanged;

    /// <summary>グリッドスナップ変更イベント</summary>
    public Action<float>? OnGridSnapChanged;

    public EditorToolbar(GameLoopManager gameLoop)
    {
        _gameLoop = gameLoop;
    }

    /// <summary>ツールバーを描画</summary>
    public void Render()
    {
        // ツールバー背景
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, new Vector2(4, 4));
        ImGui.Begin("##EditorToolbar", ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoResize | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoSavedSettings);

        // 再生コントロール
        RenderPlayControls();

        ImGui.SameLine();
        ImGui.Separator();
        ImGui.SameLine();

        // エディターモード
        RenderModeSelector();

        ImGui.SameLine();
        ImGui.Separator();
        ImGui.SameLine();

        // グリッドスナップ
        RenderGridSnap();

        ImGui.SameLine();
        ImGui.Separator();
        ImGui.SameLine();

        // ビュー操作
        RenderViewControls();

        ImGui.SameLine();
        ImGui.Separator();
        ImGui.SameLine();

        // ステータス
        RenderStatus();

        ImGui.End();
        ImGui.PopStyleVar();
    }

    private void RenderPlayControls()
    {
        if (_gameLoop.State == GameLoopManager.LoopState.Playing)
        {
            if (ImGui.Button("Pause##Toolbar", new Vector2(55, 0)))
            {
                _gameLoop.Pause();
                OnPlayStateChanged?.Invoke(false);
            }
            ImGui.SameLine();
            if (ImGui.Button("Step##Toolbar", new Vector2(45, 0)))
            {
                // 1フレームステップ実行
            }
        }
        else
        {
            if (ImGui.Button("Play##Toolbar", new Vector2(45, 0)))
            {
                _gameLoop.Play();
                OnPlayStateChanged?.Invoke(true);
            }
        }

        ImGui.SameLine();
        ImGui.Text(_gameLoop.State == GameLoopManager.LoopState.Playing ? "PLAYING" : "EDIT");
    }

    private void RenderModeSelector()
    {
        if (ImGui.Button("View##Toolbar", new Vector2(40, 0)))
        {
            _mode = EditorMode.View;
            OnModeChanged?.Invoke(EditorMode.View);
        }
        ImGui.SameLine();
        if (ImGui.Button("Object##Toolbar", new Vector2(45, 0)))
        {
            _mode = EditorMode.Object;
            OnModeChanged?.Invoke(EditorMode.Object);
        }
        ImGui.SameLine();
        if (ImGui.Button("Material##Toolbar", new Vector2(50, 0)))
        {
            _mode = EditorMode.Material;
            OnModeChanged?.Invoke(EditorMode.Material);
        }

        // モード表示
        ImGui.SameLine();
        ImGui.Text($"Mode: {_mode}");
    }

    private void RenderGridSnap()
    {
        ImGui.Text("Grid:");
        ImGui.SameLine();

        var snap = 1.0f;
        if (ImGui.InputFloat("##GridSnap", ref snap, 0.1f, 1.0f, "%.1f"))
        {
            snap = Math.Max(0.1f, snap);
            OnGridSnapChanged?.Invoke(snap);
        }

        ImGui.SameLine();
        if (ImGui.Button("Snap##Toolbar", new Vector2(40, 0)))
        {
            // 選択オブジェクトをグリッドにスナップ
        }
    }

    private void RenderViewControls()
    {
        if (ImGui.Button("Camera##Toolbar", new Vector2(45, 0)))
        {
            // カメラフォーカス
        }
        ImGui.SameLine();
        if (ImGui.Button("Focus##Toolbar", new Vector2(45, 0)))
        {
            // 選択オブジェクトにフォーカス
        }
    }

    private void RenderStatus()
    {
        ImGui.Text($"FPS: {ImGui.GetIO().Framerate:F1}");
        ImGui.SameLine();
        ImGui.Text($"Objects: {_gameLoop.State}");
    }
}

/// <summary>エディターモード</summary>
public enum EditorMode
{
    View,      // ビュー操作モード
    Object,    // オブジェクト操作モード
    Material,  // マテリアル編集モード
}