namespace GameEngine.Core.Settings;

/// <summary>
/// グラフィック設定クラス。
/// 品質レベル（低/中/高）に基づいてレンダリングパラメータを管理し、
/// AMD M780 のようなオンボード GPU でも動作するよう最適化されたデフォルト値を提供する。
/// </summary>
public class GraphicsSettings
{
    public event Action? OnQualityChanged;

    private GraphicsQualityMode _qualityMode = GraphicsQualityMode.Medium;

    public GraphicsQualityMode QualityMode
    {
        get => _qualityMode;
        set
        {
            if (_qualityMode == value) return;
            _qualityMode = value;
            ApplyQualityPreset(value);
            OnQualityChanged?.Invoke();
        }
    }

    /// <summary>シャドウ品質（0=無効, 1=低, 2=中, 3=高）</summary>
    public int ShadowQuality { get; private set; } = 1;

    /// <summary>テクスチャ品質（0=低, 1=中, 2=高）</summary>
    public int TextureQuality { get; private set; } = 1;

    /// <summary>MSAA サンプル数（1=無効, 2, 4, 8）</summary>
    public int MsaaSampleCount { get; private set; } = 2;

    /// <summary>V-Sync 有効</summary>
    public bool VSync { get; set; } = true;

    /// <summary>レンダースケール（0.5〜1.5、1.0=ネイティブ解像度）</summary>
    public float RenderScale { get; set; } = 1.0f;

    /// <summary>最大フレームレート（0=無制限）</summary>
    public int MaxFrameRate { get; set; } = 60;

    /// <summary>デプスプリパス 有効</summary>
    public bool DepthPrepass { get; set; } = false;

    /// <summary>コンストラクタ。デフォルトは Medium（M780 に適したバランス）</summary>
    public GraphicsSettings()
    {
        ApplyQualityPreset(GraphicsQualityMode.Medium);
    }

    /// <summary>品質プリセットを適用</summary>
    public void ApplyQualityPreset(GraphicsQualityMode mode)
    {
        switch (mode)
        {
            case GraphicsQualityMode.Low:
                ShadowQuality = 0;
                TextureQuality = 0;
                MsaaSampleCount = 1;
                VSync = true;
                RenderScale = 0.75f;
                MaxFrameRate = 30;
                DepthPrepass = false;
                break;

            case GraphicsQualityMode.Medium:
                ShadowQuality = 1;
                TextureQuality = 1;
                MsaaSampleCount = 2;
                VSync = true;
                RenderScale = 1.0f;
                MaxFrameRate = 60;
                DepthPrepass = false;
                break;

            case GraphicsQualityMode.High:
                ShadowQuality = 2;
                TextureQuality = 2;
                MsaaSampleCount = 4;
                VSync = true;
                RenderScale = 1.0f;
                MaxFrameRate = 60;
                DepthPrepass = true;
                break;
        }
    }

    /// <summary>テクスチャ最大サイズを品質に基づいて取得</summary>
    public int GetMaxTextureSize()
    {
        return TextureQuality switch
        {
            0 => 512,
            1 => 1024,
            _ => 2048,
        };
    }
}

/// <summary>グラフィック品質モード</summary>
public enum GraphicsQualityMode
{
    Low,
    Medium,
    High,
}