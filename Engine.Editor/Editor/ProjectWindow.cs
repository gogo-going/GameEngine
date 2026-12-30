using ImGui.NET;
using System.Numerics;
using System.IO;

namespace GameEngine.Editor.Editor;

/// <summary>
/// プロジェクトウィンドウ（アセットブラウザ）。
/// プロジェクトフォルダ内のアセットをブラウズし、
/// ドラッグアンドドロップでシーンエディターに追加できる。
/// </summary>
public class ProjectWindow
{
    private string _projectRoot = "";
    private string _currentPath = "";
    private string[] _extensions = { ".png", ".jpg", ".jpeg", ".obj", ".fbx", ".slang", ".wav", ".ogg", ".mp3" };
    private Vector2 _scroll;
    private string _searchFilter = "";
    private bool _showFolders = true;
    private bool _showMetaFiles = false;

    private List<string> _folders = new();
    private List<string> _files = new();

    /// <summary>選択されたアセットパス</summary>
    public string? SelectedAsset { get; private set; }

    /// <summary>アセット選択イベント</summary>
    public Action<string>? OnAssetSelected;

    /// <summary>アセットダブルクリックイベント</summary>
    public Action<string>? OnAssetDoubleClicked;

    public ProjectWindow(string projectRoot)
    {
        _projectRoot = projectRoot;
        _currentPath = projectRoot;
        Refresh();
    }

    /// <summary>プロジェクトルートを変更</summary>
    public void SetProjectRoot(string root)
    {
        _projectRoot = root;
        _currentPath = root;
        Refresh();
    }

    /// <summary>ウィンドウを描画</summary>
    public void Render()
    {
        ImGui.Begin("Project");

        // ツールバー
        RenderToolbar();

        ImGui.Separator();

        // コンテンツ表示
        ImGui.BeginChild("ProjectContent", new Vector2(0, 0), true);

        // フォルダ一覧
        if (_showFolders && _folders.Count > 0)
        {
            foreach (var folder in _folders)
            {
                var folderName = Path.GetFileName(folder);
                if (folderName == "") folderName = folder;

                var treeFlags = ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.OpenOnDoubleClick;
                if (IsPathSelected(folder))
                    treeFlags |= ImGuiTreeNodeFlags.Selected;

                if (ImGui.TreeNodeEx($"📁 {folderName}", treeFlags))
                {
                    if (ImGui.IsItemClicked())
                    {
                        SelectPath(folder);
                        OnAssetSelected?.Invoke(folder);
                    }
                    if (ImGui.IsItemDoubleClicked())
                    {
                        _currentPath = folder;
                        Refresh();
                        ImGui.TreePop();
                    }
                    else
                    {
                        ImGui.TreePop();
                    }
                }
            }
        }

        // ファイル一覧
        foreach (var file in _files)
        {
            var fileName = Path.GetFileName(file);
            var ext = Path.GetExtension(file).ToLowerInvariant();

            // 検索フィルタ
            if (!string.IsNullOrEmpty(_searchFilter) &&
                !fileName.Contains(_searchFilter, StringComparison.OrdinalIgnoreCase))
                continue;

            // メタファイル非表示設定
            if (!_showMetaFiles && fileName.EndsWith(".meta"))
                continue;

            var icon = GetFileIcon(ext);
            var treeFlags = ImGuiTreeNodeFlags.Leaf | ImGuiTreeNodeFlags.NoTreePushOnOpen;
            if (IsPathSelected(file))
                treeFlags |= ImGuiTreeNodeFlags.Selected;

            ImGui.TreeNodeEx($"{icon} {fileName}", treeFlags);

            if (ImGui.IsItemClicked())
            {
                SelectPath(file);
                OnAssetSelected?.Invoke(file);
            }

            if (ImGui.IsItemDoubleClicked())
            {
                OnAssetDoubleClicked?.Invoke(file);
            }

            // ドラッグアンドドロップソース
            if (ImGui.BeginDragDropSource())
            {
                ImGui.SetDragDropPayload("ASSET_PATH", file);
                ImGui.Text(fileName);
                ImGui.EndDragDropSource();
            }
        }

        ImGui.EndChild();

        // パス表示
        ImGui.Separator();
        var relativePath = GetRelativePath(_currentPath);
        ImGui.Text($"Path: {relativePath}");

        ImGui.End();
    }

    private void RenderToolbar()
    {
        // 上へ移動
        if (ImGui.Button("↑ Up"))
        {
            GoUp();
        }

        ImGui.SameLine();

        // 検索
        ImGui.PushItemWidth(200);
        if (ImGui.InputText("##Search", ref _searchFilter, 128))
        {
            // 検索フィルタ変更（即時反映）
        }
        ImGui.PopItemWidth();

        ImGui.SameLine();

        // 表示オプション
        ImGui.Checkbox("Folders", ref _showFolders);
        ImGui.SameLine();
        ImGui.Checkbox("Meta Files", ref _showMetaFiles);

        ImGui.SameLine();

        if (ImGui.Button("Refresh"))
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        _folders.Clear();
        _files.Clear();

        if (!Directory.Exists(_currentPath))
            return;

        // フォルダ
        foreach (var dir in Directory.GetDirectories(_currentPath))
        {
            _folders.Add(dir);
        }
        _folders.Sort();

        // ファイル
        foreach (var file in Directory.GetFiles(_currentPath))
        {
            var ext = Path.GetExtension(file).ToLowerInvariant();
            if (_extensions.Contains(ext) || ext == ".meta")
            {
                _files.Add(file);
            }
        }
        _files.Sort();
    }

    private void GoUp()
    {
        var parent = Directory.GetParent(_currentPath);
        if (parent != null && parent.FullName != _projectRoot)
        {
            _currentPath = parent.FullName;
            Refresh();
        }
        else if (parent != null)
        {
            // ルートに戻った場合はそのまま
            _currentPath = parent.FullName;
            Refresh();
        }
    }

    private void SelectPath(string path)
    {
        SelectedAsset = path;
    }

    private bool IsPathSelected(string path)
    {
        return SelectedAsset != null && SelectedAsset == path;
    }

    private string GetRelativePath(string absolutePath)
    {
        if (absolutePath.StartsWith(_projectRoot))
        {
            var rel = absolutePath.Substring(_projectRoot.Length).TrimStart('\\', '/');
            return rel == "" ? "Assets" : rel;
        }
        return absolutePath;
    }

    private static string GetFileIcon(string ext)
    {
        return ext.ToLowerInvariant() switch
        {
            ".png" or ".jpg" or ".jpeg" => "🖼️",
            ".obj" or ".fbx" => "📦",
            ".slang" => "🎨",
            ".wav" or ".ogg" or ".mp3" => "🔊",
            ".cs" => "📄",
            ".meta" => "📋",
            _ => "📄",
        };
    }
}