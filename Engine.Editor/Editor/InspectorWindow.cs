using ImGui.NET;
using System.Numerics;
using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Rendering;
using GameEngine.Render3D.Materials;

namespace GameEngine.Editor.Editor;

/// <summary>
/// インスペクターウィンドウ。
/// 選択されたゲームオブジェクトのプロパティ（名前、トランスフォーム、
/// メッシュ、マテリアルなど）を編集できる。
/// </summary>
public class InspectorWindow
{
    private RenderObject? _selectedObject;
    private bool _showTransform = true;
    private bool _showMesh = true;
    private bool _showMaterial = true;

    /// <summary>選択されたオブジェクト</summary>
    public RenderObject? SelectedObject
    {
        get => _selectedObject;
        set
        {
            _selectedObject = value;
            if (_selectedObject != null)
            {
                // ワールド行列からトランスフォームを分解
                _localPosition = new Vector3(_selectedObject.WorldMatrix.M41, _selectedObject.WorldMatrix.M42, _selectedObject.WorldMatrix.M43);
                _localScale = Vector3.One;
                _localRotation = Vector3.Zero;
            }
        }
    }

    private Vector3 _localPosition = Vector3.Zero;
    private Vector3 _localRotation = Vector3.Zero;
    private Vector3 _localScale = Vector3.One;

    public InspectorWindow()
    {
    }

    /// <summary>ウィンドウを描画</summary>
    public void Render()
    {
        ImGui.Begin("Inspector");

        if (_selectedObject == null)
        {
            ImGui.Text("No object selected");
            ImGui.End();
            return;
        }

        // オブジェクト名
        var name = _selectedObject.Name ?? "";
        ImGui.PushItemWidth(-1);
        if (ImGui.InputText("Name", ref name, 128))
        {
            _selectedObject.Name = name;
        }
        ImGui.PopItemWidth();

        ImGui.Separator();

        // トランスフォーム
        if (_showTransform)
        {
            if (ImGui.CollapsingHeader("Transform", ImGuiTreeNodeFlags.DefaultOpen))
            {
                ImGui.PushItemWidth(-1);

                // 位置
                var pos = _localPosition;
                if (ImGui.DragFloat3("Position", ref pos, 0.1f))
                {
                    _localPosition = pos;
                    ApplyTransform();
                }

                // 回転
                var rot = _localRotation;
                if (ImGui.DragFloat3("Rotation", ref rot, 1.0f))
                {
                    _localRotation = rot;
                    ApplyTransform();
                }

                // スケール
                var scale = _localScale;
                if (ImGui.DragFloat3("Scale", ref scale, 0.1f))
                {
                    _localScale = scale;
                    ApplyTransform();
                }

                ImGui.PopItemWidth();
                ImGui.Separator();
            }
        }

        // メッシュ
        if (_showMesh)
        {
            if (ImGui.CollapsingHeader("Mesh", ImGuiTreeNodeFlags.DefaultOpen))
            {
                var meshName = _selectedObject.Mesh != null ? "Assigned" : "None";
                ImGui.Text($"Mesh: {meshName}");

                if (ImGui.Button("Clear Mesh"))
                {
                    _selectedObject.Mesh = null;
                }

                ImGui.Separator();
            }
        }

        // マテリアル
        if (_showMaterial)
        {
            if (ImGui.CollapsingHeader("Material", ImGuiTreeNodeFlags.DefaultOpen))
            {
                var matName = _selectedObject.Material != null ? "Assigned" : "None";
                ImGui.Text($"Material: {matName}");

                if (ImGui.Button("Clear Material"))
                {
                    _selectedObject.Material = null;
                }

                // アルベド色
                if (_selectedObject.Material is Render3D.Materials.Material mat)
                {
                    var color = ToNumericsVector4(mat.Albedo);
                    if (ImGui.ColorEdit4("Albedo", ref color))
                    {
                        mat.Albedo = ToEngineColor4(color);
                    }

                    var metallic = mat.Metallic;
                    if (ImGui.DragFloat("Metallic", ref metallic, 0.01f, 0f, 1f))
                    {
                        mat.Metallic = metallic;
                    }

                    var roughness = mat.Roughness;
                    if (ImGui.DragFloat("Roughness", ref roughness, 0.01f, 0f, 1f))
                    {
                        mat.Roughness = roughness;
                    }
                }

                ImGui.Separator();
            }
        }

        // プロパティ表示オプション
        ImGui.Checkbox("Transform", ref _showTransform);
        ImGui.SameLine();
        ImGui.Checkbox("Mesh", ref _showMesh);
        ImGui.SameLine();
        ImGui.Checkbox("Material", ref _showMaterial);

        ImGui.End();
    }

    private void ApplyTransform()
    {
        if (_selectedObject == null) return;

        var translation = Matrix4x4.CreateTranslation(_localPosition);
        var rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, _localRotation.Z).ToMatrix() *
                       Quaternion.CreateFromAxisAngle(Vector3.UnitY, _localRotation.Y).ToMatrix() *
                       Quaternion.CreateFromAxisAngle(Vector3.UnitX, _localRotation.X).ToMatrix();
        var scale = Matrix4x4.CreateScale(_localScale);

        _selectedObject.WorldMatrix = translation * rotation * scale;
    }

    /// <summary>GameEngine.Core.Math.Color4 を System.Numerics.Vector4 に変換</summary>
    private static Vector4 ToNumericsVector4(Color4 c) => new(c.R, c.G, c.B, c.A);

    /// <summary>System.Numerics.Vector4 を GameEngine.Core.Math.Color4 に変換</summary>
    private static Color4 ToEngineColor4(Vector4 v) => new(v.X, v.Y, v.Z, v.W);
}