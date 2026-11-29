using ImGui.NET;
using System.Numerics;
using GameEngine.Core.Settings;
using GameEngine.Core.Rendering;

namespace GameEngine.Editor.Editor;

/// <summary>
/// プロジェクト/ビルド設定ウィンドウ。
/// グラフィック品質レベル、レンダリングパイプライン、プラットフォーム設定などを編集できる。
/// </summary>
public class ProjectSettingsWindow
{
    private GraphicsSettings _settings;
    private bool _isOpen = true;

    /// <summary>グラフィック設定</summary>
    public GraphicsSettings Settings => _settings;

    /// <summary>ウィンドウが開いているか</summary>
    public bool IsOpen => _isOpen;

    public ProjectSettingsWindow(GraphicsSettings settings)
    {
        _settings = settings;
    }

    /// <summary>ウィンドウを描画</summary>
    public void Render()
    {
        if (!_isOpen) return;

        ImGui.Begin("Project Settings", ref _isOpen);

        // 品質レベル
        RenderQualityLevel();

        ImGui.Separator();

        // レンダリングパイプライン
        RenderPipelineSettings();

        ImGui.Separator();

        // ビルド設定
        RenderBuildSettings();

        ImGui.Separator();

        // プラットフォーム
        RenderPlatformSettings();

        ImGui.End();
    }

    private void RenderQualityLevel()
    {
        if (!ImGui.CollapsingHeader("Graphics Quality", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var mode = (int)_settings.QualityMode;
        if (ImGui.Combo("Quality Level", ref mode, "Low\0Medium\0High\0"))
        {
            _settings.QualityMode = (GraphicsQualityMode)mode;
        }

        ImGui.Text($"Max Texture Size: {_settings.GetMaxTextureSize()} px");
        ImGui.Text($"MSAA: {_settings.MsaaSampleCount}x");
        ImGui.Text($"V-Sync: {(_settings.VSync ? "On" : "Off")}");
        ImGui.Text($"Max Frame Rate: {_settings.MaxFrameRate} fps");
        ImGui.Text($"Render Scale: {_settings.RenderScale:F2}");
        ImGui.Text($"Depth Prepass: {(_settings.DepthPrepass ? "On" : "Off")}");
    }

    private void RenderPipelineSettings()
    {
        if (!ImGui.CollapsingHeader("Rendering Pipeline", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var pipelineNames = "Forward\0Forward+\0Clustered Forward\0Deferred\0";
        var currentPipeline = (int)RenderPipelineType.ForwardPlus; // デフォルト

        // 現在はForwardPlusをデフォルトとして表示
        ImGui.Text($"Default Pipeline: Forward+ (M780 recommended)");
        ImGui.Text($"Forward: Lightweight, limited lights per object");
        ImGui.Text($"Forward+: Tiled light culling, many lights");
        ImGui.Text($"Clustered Forward: 3D light culling, more accurate");
        ImGui.Text($"Deferred: Many lights, heavy memory (not recommended for M780)");

        if (ImGui.Button("Apply Default (Forward+)"))
        {
            // デフォルトパイプラインをForward+に設定
        }
    }

    private void RenderBuildSettings()
    {
        if (!ImGui.CollapsingHeader("Build Settings", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        ImGui.Text("Target Platform:");
        ImGui.SameLine();
        if (ImGui.Button("Windows")) { }
        ImGui.SameLine();
        if (ImGui.Button("Android")) { }

        ImGui.Text("Build Configuration:");
        ImGui.SameLine();
        if (ImGui.Button("Debug")) { }
        ImGui.SameLine();
        if (ImGui.Button("Release")) { }

        ImGui.Text("Native AOT:");
        ImGui.SameLine();
        ImGui.Checkbox("##NativeAOT", ref _settings.VSync); // プレースホルダー

        if (ImGui.Button("Build"))
        {
            // ビルド実行（外部スクリプト呼び出し）
        }
    }

    private void RenderPlatformSettings()
    {
        if (!ImGui.CollapsingHeader("Platform Settings", ImGuiTreeNodeFlags.DefaultOpen))
            return;

        ImGui.Text("Android:");
        ImGui.SameLine();
        if (ImGui.Button("Vulkan")) { }

        ImGui.Text("Windows:");
        ImGui.SameLine();
        if (ImGui.Button("DirectX 12")) { }
        ImGui.SameLine();
        if (ImGui.Button("Vulkan")) { }
    }
}