using System.Numerics;
using GameEngine.Core.Graphics;
namespace GameEngine.Core.Rendering;
/// <summary>
/// レンダリングパイプライン抽象化インターフェース。
/// Forward / Forward+ / Clustered Forward / Deferred を切り替え可能にする。
/// ゲームプロジェクト作成時に任意のパイプラインを選択できる。
/// </summary>
public interface IRenderPipeline
{
    /// <summary>パイプラインタイプ</summary>
    RenderPipelineType PipelineType { get; }
    /// <summary>初期化</summary>
    void Initialize(IGraphicsDevice device, int width, int height);
    /// <summary>1フレーム描画</summary>
    void RenderFrame(Scene scene, Camera camera);
    /// <summary>サイズ変更</summary>
    void Resize(int width, int height);
    /// <summary>解放</summary>
    void Dispose();
}
/// <summary>レンダリングパイプラインタイプ</summary>
public enum RenderPipelineType
{
    /// <summary>基本フォワードレンダリング（ライト数制限あり、最軽量）</summary>
    Forward,
    /// <summary>Forward+ (Tiled Forward)（タイル単位ライトカリング、M780 デフォルト推奨）</summary>
    ForwardPlus,
    /// <summary>Clustered Forward（3Dクラスターカリング、より正確なライトカリング）</summary>
    ClusteredForward,
    /// <summary>Deferred Rendering（Gバッファ方式、上位GPU向け、M780 非推奨）</summary>
    Deferred,
}
/// <summary>シーン抽象化（レンダリング対象オブジェクト集合）</summary>
public class Scene
{
    public List<RenderObject> RenderObjects { get; } = new();
    public List<Light> Lights { get; } = new();
}
/// <summary>レンダリングオブジェクト</summary>
public class RenderObject
{
    public string? Name { get; set; }
    public IMesh? Mesh { get; set; }
    public IMaterial? Material { get; set; }
    public Matrix4x4 WorldMatrix { get; set; } = Matrix4x4.Identity;
}
/// <summary>マテリアル抽象化</summary>
public interface IMaterial
{
    /// <summary>アルベドカラー</summary>
    Color4 Albedo { get; set; }
    /// <summary>アルベドテクスチャ</summary>
    ITexture? AlbedoTexture { get; set; }
    /// <summary>パイプライン</summary>
    IPipeline? Pipeline { get; set; }
}
/// <summary>ライト抽象化</summary>
public class Light
{
    public LightType Type { get; set; }
    public Vector3 Position { get; set; }
    public Vector3 Direction { get; set; } = Vector3.UnitZ;
    public Color4 Color { get; set; } = Color4.White;
    public float Range { get; set; } = 10.0f;
    public float Intensity { get; set; } = 1.0f;
}
/// <summary>ライトタイプ</summary>
public enum LightType
{
    Directional,
    Point,
    Spot,
}
/// <summary>カメラ抽象化</summary>
public class Camera
{
    public Vector3 Position { get; set; }
    public Vector3 Target { get; set; }
    public Vector3 Up { get; set; } = Vector3.UnitY;
    public float FieldOfView { get; set; } = MathF.PI / 4.0f;
    public float AspectRatio { get; set; } = 16.0f / 9.0f;
    public float NearPlane { get; set; } = 0.1f;
    public float FarPlane { get; set; } = 100.0f;
    /// <summary>ビュー行列</summary>
    public Matrix4x4 ViewMatrix { get; set; } = Matrix4x4.Identity;
    /// <summary>プロジェクション行列</summary>
    public Matrix4x4 ProjectionMatrix { get; set; } = Matrix4x4.Identity;
    /// <summary>ビュー×プロジェクション合成行列</summary>
    public Matrix4x4 ViewProjectionMatrix => ViewMatrix * ProjectionMatrix;
}
/// <summary>メッシュ抽象化</summary>
public interface IMesh : IResource
{
    /// <summary>頂点バッファ</summary>
    IBuffer VertexBuffer { get; }
    /// <summary>インデックスバッファ</summary>
    IBuffer? IndexBuffer { get; }
    /// <summary>インデックス数</summary>
    int IndexCount { get; }
    /// <summary>頂点数</summary>
    int VertexCount { get; }
}
