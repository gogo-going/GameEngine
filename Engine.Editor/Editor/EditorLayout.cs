using ImGui.NET;
using System.Numerics;
using System.IO;
using System.Text.Json;

namespace GameEngine.Editor.Editor;

/// <summary>
/// エディターレイアウト管理クラス。
/// ImGui Dockingを使用してウィンドウをドッキング可能にし、
/// レイアウトの保存・読み込みを行う。
/// </summary>
public class EditorLayout
{
    private readonly EditorWindow[] _windows;
    private bool _dockspaceInitialized = false;
    private string _layoutFilePath = "";

    /// <summary>レイアウトファイルパス</summary>
    public string LayoutFilePath
    {
        get => _layoutFilePath;
        set => _layoutFilePath = value;
    }

    /// <summary>ウィンドウ一覧</summary>
    public IReadOnlyList<EditorWindow> Windows => _windows;

    public EditorLayout(params EditorWindow[] windows)
    {
        _windows = windows;
    }

    /// <summary>レイアウトを描画</summary>
    public void Render()
    {
        // DockSpaceの初期化（一度だけ）
        if (!_dockspaceInitialized)
        {
            var dockspaceId = ImGui.GetID("MainDockSpace");
            ImGui.DockSpaceOverViewport(dockspaceId, ImGui.GetMainViewport(), ImGuiDockNodeFlags.PassthruCentralNode);
            _dockspaceInitialized = true;
        }

        // 各ウィンドウを描画
        foreach (var window in _windows)
        {
            window.Render();
        }
    }

    /// <summary>レイアウトを保存</summary>
    public void SaveLayout()
    {
        if (string.IsNullOrEmpty(_layoutFilePath))
            return;

        try
        {
            var ini = ImGui.GetIniSettings();
            var dir = Path.GetDirectoryName(_layoutFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            File.WriteAllText(_layoutFilePath, ini);
        }
        catch
        {
            // 保存失敗は無視
        }
    }

    /// <summary>レイアウトを読み込み</summary>
    public void LoadLayout()
    {
        if (string.IsNullOrEmpty(_layoutFilePath) || !File.Exists(_layoutFilePath))
            return;

        try
        {
            var ini = File.ReadAllText(_layoutFilePath);
            ImGui.LoadIniSettingsFromMemory(ini);
        }
        catch
        {
            // 読み込み失敗は無視
        }
    }

    /// <summary>デフォルトレイアウトを適用</summary>
    public void ApplyDefaultLayout()
    {
        // デフォルトではすべてのウィンドウをドッキング
        // ImGuiのDockSpace機能により、ユーザーが自由に配置可能
    }
}

/// <summary>エディターウィンドウの基底クラス</summary>
public abstract class EditorWindow
{
    /// <summary>ウィンドウタイトル</summary>
    public abstract string Title { get; }

    /// <summary>ウィンドウが開いているか</summary>
    public bool IsOpen { get; set; } = true;

    /// <summary>ウィンドウフラグ</summary>
    public ImGuiWindowFlags WindowFlags { get; set; } = ImGuiWindowFlags.None;

    /// <summary>描画</summary>
    public abstract void Render();

    /// <summary>描画（ラッパー）</summary>
    public void RenderWrapper()
    {
        if (!IsOpen) return;

        ImGui.Begin(Title, ref IsOpen, WindowFlags);
        Render();
        ImGui.End();
    }
}