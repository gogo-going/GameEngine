using ImGui.NET;
using System.Numerics;
using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Rendering;

namespace GameEngine.Editor.Editor;

/// <summary>
/// シーンエディターウィンドウ。
/// ImGui を使用して、階層ビュー、インスペクター、ビューポートを提供する。
/// ゲームオブジェクトの作成・編集・削除を行うエディターインターフェース。
/// </summary>
public class SceneEditorWindow
{
    private bool _showHierarchy = true;
    private bool _showInspector = true;
    private bool _showViewport = true;
    private string _newObjectName = "NewObject";
    private int _selectedObjectIndex = -1;

    /// <summary>エディターウィンドウを描画</summary>
    public void Render(Scene scene, Camera camera)
    {
        ImGui.Begin("Scene Editor");

        // ツールバー
        RenderToolbar(scene);

        ImGui.Separator();

        // メインエリアを3パネルに分割
        var contentWidth = ImGui.GetContentRegionAvail().X;
        var panelWidth = contentWidth * 0.25f;

        // 階層ビュー（左）
        if (_showHierarchy)
        {
            ImGui.BeginChild("Hierarchy", new Vector2(panelWidth, 0), true);
            RenderHierarchy(scene);
            ImGui.EndChild();
        }

        ImGui.SameLine();

        // ビューポート（中央）
        if (_showViewport)
        {
            var viewportWidth = contentWidth * 0.5f;
            ImGui.BeginChild("Viewport", new Vector2(viewportWidth, 0), true);
            RenderViewport(camera);
            ImGui.EndChild();
        }

        ImGui.SameLine();

        // インスペクター（右）
        if (_showInspector)
        {
            ImGui.BeginChild("Inspector", new Vector2(panelWidth, 0), true);
            RenderInspector(scene);
            ImGui.EndChild();
        }

        ImGui.End();
    }

    private void RenderToolbar(Scene scene)
    {
        if (ImGui.Button("Add Object"))
        {
            var obj = new RenderObject
            {
                Name = _newObjectName,
                WorldMatrix = Matrix4x4.Identity,
            };
            scene.RenderObjects.Add(obj);
            _selectedObjectIndex = scene.RenderObjects.Count - 1;
        }

        ImGui.SameLine();
        ImGui.InputText("##NewObjectName", ref _newObjectName, 64);

        ImGui.SameLine();
        if (ImGui.Button("Delete Selected"))
        {
            if (_selectedObjectIndex >= 0 && _selectedObjectIndex < scene.RenderObjects.Count)
            {
                scene.RenderObjects.RemoveAt(_selectedObjectIndex);
                _selectedObjectIndex = -1;
            }
        }

        ImGui.SameLine();
        ImGui.Text($"FPS: {ImGui.GetIO().Framerate:F1}");
    }

    private void RenderHierarchy(Scene scene)
    {
        ImGui.Text("Hierarchy");
        ImGui.Separator();

        for (int i = 0; i < scene.RenderObjects.Count; i++)
        {
            var obj = scene.RenderObjects[i];
            var isSelected = _selectedObjectIndex == i;
            var flags = isSelected ? ImGuiTreeNodeFlags.Selected : ImGuiTreeNodeFlags.None;

            if (ImGui.TreeNodeEx($"{obj.Name}##{i}", flags))
            {
                if (ImGui.IsItemClicked())
                    _selectedObjectIndex = i;

                ImGui.TreePop();
            }
            else if (ImGui.IsItemClicked())
            {
                _selectedObjectIndex = i;
            }
        }
    }

    private void RenderViewport(Camera camera)
    {
        ImGui.Text("Viewport");
        ImGui.Separator();

        // ビューポート領域（プレースホルダー：実際のレンダリングは別途実装）
        var viewportSize = ImGui.GetContentRegionAvail();
        var drawList = ImGui.GetWindowDrawList();
        var cursorPos = ImGui.GetCursorScreenPos();

        // ビューポート枠を描画
        drawList.AddRect(cursorPos, cursorPos + viewportSize, ImGui.GetColorU32(new Vector4(0.5f, 0.5f, 0.5f, 1)));

        // カメラ情報を表示
        ImGui.Text($"Camera Position: ({camera.Position.X:F2}, {camera.Position.Y:F2}, {camera.Position.Z:F2})");
        ImGui.Text($"FOV: {camera.FieldOfView:F2}");
        ImGui.Text($"Aspect: {camera.AspectRatio:F2}");
    }

    private void RenderInspector(Scene scene)
    {
        ImGui.Text("Inspector");
        ImGui.Separator();

        if (_selectedObjectIndex < 0 || _selectedObjectIndex >= scene.RenderObjects.Count)
        {
            ImGui.Text("No object selected");
            return;
        }

        var obj = scene.RenderObjects[_selectedObjectIndex];

        // 名前編集
        var nameBuf = obj.Name ?? "";
        if (ImGui.InputText("Name", ref nameBuf, 64))
            obj.Name = nameBuf;

        // 位置編集
        var pos = new Vector3(obj.WorldMatrix.M41, obj.WorldMatrix.M42, obj.WorldMatrix.M43);
        if (ImGui.DragFloat3("Position", ref pos, 0.1f))
        {
            obj.WorldMatrix = Matrix4x4.CreateTranslation(pos);
        }

        // スケール編集
        var scale = new Vector3(1, 1, 1);
        if (ImGui.DragFloat3("Scale", ref scale, 0.1f))
        {
            obj.WorldMatrix = Matrix4x4.CreateScale(scale) * obj.WorldMatrix;
        }

        // 回転編集
        var rotation = new Vector3(0, 0, 0);
        if (ImGui.DragFloat3("Rotation", ref rotation, 1.0f))
        {
            // 簡易：回転は適用しない（スタブ）
        }

        ImGui.Separator();
        ImGui.Text($"Mesh: {(obj.Mesh != null ? "Assigned" : "None")}");
        ImGui.Text($"Material: {(obj.Material != null ? "Assigned" : "None")}");
    }
}

/// <summary>System.Numerics.Matrix4x4 から GameEngine.Core.Math.Matrix4x4 への変換ヘルパー</summary>
public static class SceneEditorMathHelper
{
    public static GameEngine.Core.Math.Matrix4x4 ToEngineMatrix(this System.Numerics.Matrix4x4 m)
    {
        return new GameEngine.Core.Math.Matrix4x4(
            m.M11, m.M12, m.M13, m.M14,
            m.M21, m.M22, m.M23, m.M24,
            m.M31, m.M32, m.M33, m.M34,
            m.M41, m.M42, m.M43, m.M44);
    }
}