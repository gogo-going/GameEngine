using ImGui.NET;
using System.Numerics;
using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Rendering;
using GameEngine.Render3D.Materials;

namespace GameEngine.Editor.Editor;

/// <summary>
/// マテリアルエディターウィンドウ。
/// ImGui を使用してマテリアルのプロパティ（アルベド色、テクスチャ、
/// メタリック、ラフネスなど）を編集する。
/// </summary>
public class MaterialEditorWindow
{
    private IMaterial? _material;
    private bool _isOpen = true;
    private string _texturePath = "";

    /// <summary>編集対象マテリアル</summary>
    public IMaterial? Material
    {
        get => _material;
        set
        {
            _material = value;
            if (_material != null && _material.AlbedoTexture != null)
                _texturePath = _material.AlbedoTexture.Name ?? "";
        }
    }

    /// <summary>ウィンドウが開いているか</summary>
    public bool IsOpen => _isOpen;

    /// <summary>ウィンドウを描画</summary>
    public void Render()
    {
        if (!_isOpen) return;

        ImGui.Begin("Material Editor", ref _isOpen);

        if (_material == null)
        {
            ImGui.Text("No material selected");
            ImGui.End();
            return;
        }

        // マテリアル名
        var name = _material.GetType().Name;
        ImGui.Text($"Material: {name}");
        ImGui.Separator();

        // アルベド色
        var color = ToNumericsVector4(_material.Albedo);
        if (ImGui.ColorEdit4("Albedo", ref color))
        {
            _material.Albedo = ToEngineColor4(color);
        }

        // テクスチャパス
        ImGui.InputText("Texture Path", ref _texturePath, 256);
        ImGui.SameLine();
        if (ImGui.Button("Load"))
        {
            // テクスチャロード処理（スタブ）
        }

        // メタリック
        var metallic = _material.GetType().GetProperty("Metallic")?.GetValue(_material) as float? ?? 0f;
        if (ImGui.DragFloat("Metallic", ref metallic, 0.01f, 0f, 1f))
        {
            // プロパティ設定（リフレクションまたは直接キャスト）
            // Materialクラスの場合は直接設定可能
            if (_material is Materials.Material mat)
                mat.Metallic = metallic;
        }

        // ラフネス
        var roughness = _material.GetType().GetProperty("Roughness")?.GetValue(_material) as float? ?? 0.5f;
        if (ImGui.DragFloat("Roughness", ref roughness, 0.01f, 0f, 1f))
        {
            if (_material is Materials.Material mat)
                mat.Roughness = roughness;
        }

        // ライティング有効
        var enableLighting = _material.GetType().GetProperty("EnableLighting")?.GetValue(_material) as bool? ?? true;
        if (ImGui.Checkbox("Enable Lighting", ref enableLighting))
        {
            if (_material is Materials.Material mat)
                mat.EnableLighting = enableLighting;
        }

        ImGui.Separator();
        ImGui.Text("Pipeline: " + (_material.Pipeline != null ? "Assigned" : "None"));

        ImGui.End();
    }

    /// <summary>GameEngine.Core.Math.Color4 を System.Numerics.Vector4 に変換</summary>
    private static Vector4 ToNumericsVector4(Color4 c) => new(c.R, c.G, c.B, c.A);

    /// <summary>System.Numerics.Vector4 を GameEngine.Core.Math.Color4 に変換</summary>
    private static Color4 ToEngineColor4(Vector4 v) => new(v.X, v.Y, v.Z, v.W);
}