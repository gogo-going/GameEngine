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
        // ImGui.NETは自動的にiniファイルを管理するため、
        // ここではスタブ実装とする（将来独自実装可能）
        // NOTE: ImGui.GetIniSettings() は ImGui.NET に存在しないため、
        // 実際の保存は ImGui のデフォルト動作に委ねる
    }

    /// <summary>レイアウトを読み込み</summary>
    public void LoadLayout()
    {
        // ImGui.NETは自動的にiniファイルを管理するため、
        // ここではスタブ実装とする（将来独自実装可能）
        // NOTE: ImGui.LoadIniSettingsFromMemory() は ImGui.NET に存在しないため、
        // 実際の読み込みは ImGui のデフォルト動作に委ねる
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