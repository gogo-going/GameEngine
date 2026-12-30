using ImGui.NET;
using System.Numerics;
using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Rendering;

namespace GameEngine.Editor.Editor;

/// <summary>
/// ヒエラクシーウィンドウ（ゲームオブジェクトツリー）。
/// ゲームオブジェクトの親子関係をツリー表示し、
/// 選択・ドラッグアンドドロップで親子関係を変更できる。
/// </summary>
public class HierarchyWindow
{
    private Scene _scene;
    private int _selectedObjectIndex = -1;
    private int? _dragSourceIndex = null;
    private int? _dragTargetIndex = null;

    /// <summary>選択されたゲームオブジェクト</summary>
    public RenderObject? SelectedObject => _selectedObjectIndex >= 0 && _selectedObjectIndex < _scene.RenderObjects.Count
        ? _scene.RenderObjects[_selectedObjectIndex]
        : null;

    /// <summary>選択変更イベント</summary>
    public Action<RenderObject?>? OnSelectionChanged;

    /// <summary>親子関係変更イベント</summary>
    public Action<int, int>? OnReparented; // (childIndex, newParentIndex)

    public HierarchyWindow(Scene scene)
    {
        _scene = scene;
    }

    /// <summary>シーンを設定</summary>
    public void SetScene(Scene scene)
    {
        _scene = scene;
        _selectedObjectIndex = -1;
    }

    /// <summary>ウィンドウを描画</summary>
    public void Render()
    {
        ImGui.Begin("Hierarchy");

        // ツールバー
        if (ImGui.Button("Create Empty"))
        {
            var obj = new RenderObject
            {
                Name = "GameObject",
                WorldMatrix = Matrix4x4.Identity,
            };
            _scene.RenderObjects.Add(obj);
            _selectedObjectIndex = _scene.RenderObjects.Count - 1;
            OnSelectionChanged?.Invoke(obj);
        }

        ImGui.SameLine();
        if (ImGui.Button("Create Cube"))
        {
            var obj = new RenderObject
            {
                Name = "Cube",
                WorldMatrix = Matrix4x4.Identity,
            };
            _scene.RenderObjects.Add(obj);
            _selectedObjectIndex = _scene.RenderObjects.Count - 1;
            OnSelectionChanged?.Invoke(obj);
        }

        ImGui.SameLine();
        if (ImGui.Button("Delete"))
        {
            if (_selectedObjectIndex >= 0)
            {
                _scene.RenderObjects.RemoveAt(_selectedObjectIndex);
                if (_selectedObjectIndex >= _scene.RenderObjects.Count)
                    _selectedObjectIndex = _scene.RenderObjects.Count - 1;
                OnSelectionChanged?.Invoke(SelectedObject);
            }
        }

        ImGui.Separator();

        // オブジェクトツリー
        _dragSourceIndex = null;
        _dragTargetIndex = null;

        for (int i = 0; i < _scene.RenderObjects.Count; i++)
        {
            var obj = _scene.RenderObjects[i];
            RenderObjectNode(obj, i);
        }

        // ドラッグアンドドロップ処理
        if (_dragSourceIndex.HasValue && _dragTargetIndex.HasValue &&
            _dragSourceIndex.Value != _dragTargetIndex.Value)
        {
            OnReparented?.Invoke(_dragSourceIndex.Value, _dragTargetIndex.Value);
        }

        ImGui.End();
    }

    private void RenderObjectNode(RenderObject obj, int index)
    {
        var isSelected = _selectedObjectIndex == index;
        var flags = ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.OpenOnDoubleClick;

        if (isSelected)
            flags |= ImGuiTreeNodeFlags.Selected;

        // メッシュがあるかでアイコン変更
        var icon = obj.Mesh != null ? "📦" : "📄";

        var nodeOpen = ImGui.TreeNodeEx($"{icon} {obj.Name}##{index}", flags);

        // ドラッグアンドドロップソース
        if (ImGui.BeginDragDropSource())
        {
            _dragSourceIndex = index;
            ImGui.SetDragDropPayload("HIERARCHY_OBJECT", index);
            ImGui.Text(obj.Name);
            ImGui.EndDragDropSource();
        }

        // ドラッグアンドドロップターゲット
        if (ImGui.BeginDragDropTarget())
        {
            var payload = ImGui.AcceptDragDropPayload("HIERARCHY_OBJECT");
            if (payload.NativePtr != System.IntPtr.Zero)
            {
                _dragTargetIndex = index;
            }
            ImGui.EndDragDropTarget();
        }

        // クリック処理
        if (ImGui.IsItemClicked())
        {
            _selectedObjectIndex = index;
            OnSelectionChanged?.Invoke(obj);
        }

        if (nodeOpen)
        {
            // 子オブジェクト（現在はフラット構造なので表示しないが、
            // 将来的な親子構造対応のために予約）
            ImGui.TreePop();
        }
    }

    /// <summary>選択をクリア</summary>
    public void ClearSelection()
    {
        _selectedObjectIndex = -1;
        OnSelectionChanged?.Invoke(null);
    }
}