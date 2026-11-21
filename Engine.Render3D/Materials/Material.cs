namespace GameEngine.Render3D.Materials;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Rendering;
using PaddingVector3 = GameEngine.Core.Math.Vector3;

/// <summary>
/// 基本マテリアルクラス。
/// アルベド色・テクスチャ、メタリック・ラフネス、ライティング設定を保持する。
/// </summary>
public class Material : IMaterial
{
    public string? Name { get; set; }

    public Color4 Albedo { get; set; } = new(1, 1, 1, 1);
    public ITexture? AlbedoTexture { get; set; }
    public IPipeline? Pipeline { get; set; }

    public float Metallic { get; set; } = 0.0f;
    public float Roughness { get; set; } = 0.5f;
    public bool EnableLighting { get; set; } = true;
    public bool UseAlbedoTexture { get; set; } = true;

    public Material() { }

    public Material(Color4 albedo, ITexture? albedoTexture = null, IPipeline? pipeline = null)
    {
        Albedo = albedo;
        AlbedoTexture = albedoTexture;
        Pipeline = pipeline;
    }

    /// <summary>マテリアル定数バッファデータを取得（シェーダーに渡す用）</summary>
    public MaterialConstants GetConstants()
    {
        return new MaterialConstants
        {
            Albedo = Albedo,
            Metallic = Metallic,
            Roughness = Roughness,
            UseAlbedoTexture = UseAlbedoTexture ? 1.0f : 0.0f,
            Padding = new System.Numerics.Vector3(0, 0, 0),
        };
    }
}

/// <summary>マテリアルコンスタントバッファ構造体（SimpleMesh.slang と対応）</summary>
public struct MaterialConstants
{
    public Color4 Albedo;
    public float Metallic;
    public float Roughness;
    public float UseAlbedoTexture;
    public PaddingVector3 Padding;
}