using System;
using System.Numerics;
using GameEngine.Core.Graphics;

namespace GameEngine.Core.Rendering;

/// <summary>
/// レンダリングパイプラインファクトリ。
/// ゲームプロジェクト設定に基づいて IRenderPipeline インスタンスを生成する。
/// </summary>
public static class RenderPipelineFactory
{
    /// <summary>パイプラインタイプに基づいて IRenderPipeline を生成</summary>
    public static IRenderPipeline CreatePipeline(RenderPipelineType type)
    {
        return type switch
        {
            RenderPipelineType.Forward         => new ForwardPipeline(),
            RenderPipelineType.ForwardPlus     => new ForwardPlusPipeline(),
            RenderPipelineType.ClusteredForward => new ClusteredForwardPipeline(),
            RenderPipelineType.Deferred        => new DeferredPipeline(),
            _ => throw new ArgumentException($"未サポートのパイプラインタイプ: {type}", nameof(type)),
        };
    }

    /// <summary>設定ファイル（JSON など）からパイプラインタイプを解決</summary>
    public static RenderPipelineType ResolvePipelineType(string? pipelineName)
    {
        return pipelineName?.ToLowerInvariant() switch
        {
            "forward"                          => RenderPipelineType.Forward,
            "forwardplus" or "forward+"        => RenderPipelineType.ForwardPlus,
            "clusteredforward" or "clustered"  => RenderPipelineType.ClusteredForward,
            "deferred"                         => RenderPipelineType.Deferred,
            null or "default"                  => RenderPipelineType.ForwardPlus, // M780 デフォルト
            _ => throw new ArgumentException($"未知のパイプライン名: {pipelineName}", nameof(pipelineName)),
        };
    }
}

// ─────────────────────────────────────────────────────────────
// Forward
// ─────────────────────────────────────────────────────────────

/// <summary>
/// 基本フォワードレンダリングパイプライン。
/// オブジェクトを順番に描画する最もシンプルな方式。ライト数に制限あり。
/// </summary>
public class ForwardPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.Forward;

    public void Initialize(IGraphicsDevice device, int width, int height) { }

    public void RenderFrame(Scene scene, Camera camera)
    {
        // 各レンダーオブジェクトをシーンライトと共に順番に描画（スタブ）
        foreach (var obj in scene.RenderObjects)
        {
            // ライト数制限のあるシンプルフォワードシェーディング（実 GPU 実装時に展開）
            _ = obj;
        }
    }

    public void Resize(int width, int height) { }
    public void Dispose() { }
}

// ─────────────────────────────────────────────────────────────
// Forward+
// ─────────────────────────────────────────────────────────────

/// <summary>
/// Forward+（Tiled Forward）パイプライン。
/// 画面をタイルに分割し、各タイルに影響するライトのみを使って描画する。
/// M780 のデフォルト推奨方式。
/// </summary>
public class ForwardPlusPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.ForwardPlus;

    private const int TileSize = 16; // ピクセル単位のタイルサイズ
    private int _tileCountX;
    private int _tileCountY;
    private List<List<int>> _lightIndexLists = new();

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        RebuildTiles(width, height);
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        foreach (var list in _lightIndexLists)
            list.Clear();

        CullLightsToTiles(scene.Lights, camera);

        foreach (var obj in scene.RenderObjects)
        {
            // タイルのライトリストを参照してフォワードシェーディング（実 GPU 実装時に展開）
            _ = obj;
        }
    }

    private void CullLightsToTiles(List<Light> lights, Camera camera)
    {
        var viewProj = camera.ViewProjectionMatrix;
        for (int i = 0; i < lights.Count; i++)
        {
            var light = lights[i];
            var clip = Vector4.Transform(new Vector4(light.Position, 1.0f), viewProj);
            if (clip.W <= 0) continue;

            var ndcX = clip.X / clip.W;
            var ndcY = clip.Y / clip.W;
            var tileX = Math.Clamp((int)((ndcX + 1) * 0.5f * _tileCountX), 0, _tileCountX - 1);
            var tileY = Math.Clamp((int)((1 - ndcY) * 0.5f * _tileCountY), 0, _tileCountY - 1);

            // 周辺タイルにも登録（ライトの影響半径に応じた精度向上は GPU 側で行う）
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int tx = tileX + dx, ty = tileY + dy;
                if ((uint)tx < (uint)_tileCountX && (uint)ty < (uint)_tileCountY)
                    _lightIndexLists[ty * _tileCountX + tx].Add(i);
            }
        }
    }

    public void Resize(int width, int height) => RebuildTiles(width, height);

    private void RebuildTiles(int width, int height)
    {
        _tileCountX = (width  + TileSize - 1) / TileSize;
        _tileCountY = (height + TileSize - 1) / TileSize;
        _lightIndexLists = new List<List<int>>(_tileCountX * _tileCountY);
        for (int i = 0; i < _tileCountX * _tileCountY; i++)
            _lightIndexLists.Add(new List<int>());
    }

    public void Dispose() => _lightIndexLists.Clear();
}

// ─────────────────────────────────────────────────────────────
// Clustered Forward
// ─────────────────────────────────────────────────────────────

/// <summary>
/// Clustered Forward パイプライン。
/// ビューフラスタムを 3D ボクセル（クラスター）に分割し、各クラスターに
/// 影響するライトのみを参照してフォワードシェーディングを行う。
/// </summary>
public class ClusteredForwardPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.ClusteredForward;

    private const int ClusterX = 16;
    private const int ClusterY = 16;
    private const int ClusterZ = 8;
    private List<List<int>> _lightIndexLists = new();

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        RebuildClusters();
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        foreach (var list in _lightIndexLists)
            list.Clear();

        CullLightsToClusters(scene.Lights, camera);

        foreach (var obj in scene.RenderObjects)
        {
            // クラスターのライトリストを参照してフォワードシェーディング（実 GPU 実装時に展開）
            _ = obj;
        }
    }

    private void CullLightsToClusters(List<Light> lights, Camera camera)
    {
        var viewProj = camera.ViewProjectionMatrix;
        var near  = camera.NearPlane;
        var far   = camera.FarPlane;
        var logFarNear = MathF.Log(far / near);

        for (int i = 0; i < lights.Count; i++)
        {
            var light = lights[i];
            var clip = Vector4.Transform(new Vector4(light.Position, 1.0f), viewProj);
            if (clip.W <= 0) continue;

            // 深度軸を対数分割でクラスター Z インデックスに変換
            var distToCamera = Vector3.Distance(camera.Position, light.Position);
            distToCamera = MathF.Max(distToCamera, near);
            var zIdx = (int)(MathF.Log(distToCamera / near) / logFarNear * ClusterZ);
            zIdx = Math.Clamp(zIdx, 0, ClusterZ - 1);

            var ndcX = clip.X / clip.W;
            var ndcY = clip.Y / clip.W;
            int xIdx = Math.Clamp((int)((ndcX + 1) * 0.5f * ClusterX), 0, ClusterX - 1);
            int yIdx = Math.Clamp((int)((1 - ndcY) * 0.5f * ClusterY), 0, ClusterY - 1);

            for (int dz = -1; dz <= 1; dz++)
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int cx = xIdx + dx, cy = yIdx + dy, cz = zIdx + dz;
                if ((uint)cx < ClusterX && (uint)cy < ClusterY && (uint)cz < ClusterZ)
                    _lightIndexLists[cz * ClusterX * ClusterY + cy * ClusterX + cx].Add(i);
            }
        }
    }

    public void Resize(int width, int height) { /* クラスター数は解像度に依存しない */ }

    private void RebuildClusters()
    {
        _lightIndexLists = new List<List<int>>(ClusterX * ClusterY * ClusterZ);
        for (int i = 0; i < ClusterX * ClusterY * ClusterZ; i++)
            _lightIndexLists.Add(new List<int>());
    }

    public void Dispose() => _lightIndexLists.Clear();
}

// ─────────────────────────────────────────────────────────────
// Deferred  (#30)
// ─────────────────────────────────────────────────────────────

/// <summary>
/// Deferred Rendering パイプライン。
/// ジオメトリパスで G-Buffer（アルベド・法線・深度・マテリアルパラメーター）を構築し、
/// ライティングパスで全ライトをフルスクリーンクワッドで合成する。
/// 上位 GPU 向けオプション（AMD M780 では VRAM・帯域幅の制約により非推奨）。
/// </summary>
public class DeferredPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.Deferred;

    // ── G-Buffer スロット定義 ──────────────────────────────────
    // Slot 0: Albedo.rgb + Metallic.a   (R8G8B8A8_UNorm)
    // Slot 1: Normal.xyz + Roughness.a  (R8G8B8A8_UNorm、法線は [0,1] にエンコード)
    // Slot 2: Emissive.rgb + AO.a       (R8G8B8A8_UNorm)
    // Slot 3: Depth                     (D32_Float)
    // ─────────────────────────────────────────────────────────
    private const int GBufferSlotCount = 3; // カラーバッファ数（深度除く）

    private IGraphicsDevice? _device;
    private int _width;
    private int _height;

    // G-Buffer レンダーターゲット（実 GPU 実装時は ITexture として確保）
    private readonly GBuffer _gBuffer = new();

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        _device  = device;
        _width   = width;
        _height  = height;
        AllocateGBuffer(width, height);
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        // ── パス 1: ジオメトリパス ─────────────────────────────
        // G-Buffer に AlbedoMetallic / NormalRoughness / EmissiveAO / Depth を書き込む。
        // 実 GPU 実装では ICommandBuffer.BeginRenderPass(_gBuffer.RenderPass, ...) を呼ぶ。
        GeometryPass(scene, camera);

        // ── パス 2: ライティングパス ───────────────────────────
        // G-Buffer テクスチャをサンプリングしながらフルスクリーンクワッドを描画し、
        // 全ライトのディフューズ・スペキュラーを加算合成する。
        LightingPass(scene, camera);
    }

    /// <summary>
    /// ジオメトリパス：各オブジェクトを G-Buffer に書き込む。
    /// シェーダーは Slang の gbuffer.slang を使用する想定。
    /// </summary>
    private void GeometryPass(Scene scene, Camera camera)
    {
        var viewProj = camera.ViewProjectionMatrix;

        foreach (var obj in scene.RenderObjects)
        {
            if (obj.Mesh == null || obj.Material == null)
                continue;

            // GPU 実装時:
            //   cmd.BeginRenderPass(_gBuffer.RenderPass, colorTargets, depthTarget)
            //   cmd.BindPipeline(_geometryPipeline)
            //   cmd.BindConstantBuffer(perObjectCB { world=obj.WorldMatrix, viewProj }, slot:0)
            //   cmd.BindDescriptorSet(albedoSet, firstSet:1)
            //   cmd.BindVertexBuffer(obj.Mesh.VertexBuffer)
            //   cmd.BindIndexBuffer(obj.Mesh.IndexBuffer)
            //   cmd.DrawIndexed(obj.Mesh.IndexCount)
            //   cmd.EndRenderPass()
            _ = viewProj;
        }
    }

    /// <summary>
    /// ライティングパス：G-Buffer を入力としてフルスクリーンクワッドで合成する。
    /// シェーダーは Slang の deferred_lighting.slang を使用する想定。
    /// </summary>
    private void LightingPass(Scene scene, Camera camera)
    {
        foreach (var light in scene.Lights)
        {
            // GPU 実装時:
            //   cmd.BeginRenderPass(hdrColorTarget, null)
            //   cmd.BindPipeline(_lightingPipeline)
            //   cmd.BindDescriptorSet(gBufferSet, firstSet:0)   // G-Buffer サンプリング
            //   cmd.BindConstantBuffer(lightCB { type, pos, dir, color, range }, slot:1)
            //   cmd.Draw(3)  // フルスクリーントライアングル 1 枚
            //   cmd.EndRenderPass()
            _ = light;
        }
    }

    public void Resize(int width, int height)
    {
        _width  = width;
        _height = height;
        _gBuffer.Release();
        AllocateGBuffer(width, height);
    }

    private void AllocateGBuffer(int width, int height)
    {
        if (_device == null) return;

        // G-Buffer テクスチャ記述
        var colorDesc = new TextureDescription
        {
            Width      = width,
            Height     = height,
            ArrayLayers = 1,
            MipLevels  = 1,
            Format     = TextureFormat.R8G8B8A8_UNorm,
            Usage      = TextureUsage.RenderTarget | TextureUsage.Sampled,
        };
        var depthDesc = new TextureDescription
        {
            Width      = width,
            Height     = height,
            ArrayLayers = 1,
            MipLevels  = 1,
            Format     = TextureFormat.D32_Float,
            Usage      = TextureUsage.DepthStencil | TextureUsage.Sampled,
        };

        _gBuffer.AlbedoMetallic    = _device.CreateTexture(colorDesc);
        _gBuffer.AlbedoMetallic.Name = "GBuffer_AlbedoMetallic";

        _gBuffer.NormalRoughness   = _device.CreateTexture(colorDesc);
        _gBuffer.NormalRoughness.Name = "GBuffer_NormalRoughness";

        _gBuffer.EmissiveAO        = _device.CreateTexture(colorDesc);
        _gBuffer.EmissiveAO.Name   = "GBuffer_EmissiveAO";

        _gBuffer.Depth             = _device.CreateTexture(depthDesc);
        _gBuffer.Depth.Name        = "GBuffer_Depth";
    }

    public void Dispose()
    {
        _gBuffer.Release();
    }
}

/// <summary>
/// G-Buffer：Deferred Rendering で使用する中間バッファ群。
/// </summary>
internal sealed class GBuffer
{
    /// <summary>Slot 0: Albedo (RGB) + Metallic (A)</summary>
    public ITexture? AlbedoMetallic { get; set; }

    /// <summary>Slot 1: World Normal (RGB, [0,1] エンコード) + Roughness (A)</summary>
    public ITexture? NormalRoughness { get; set; }

    /// <summary>Slot 2: Emissive (RGB) + Ambient Occlusion (A)</summary>
    public ITexture? EmissiveAO { get; set; }

    /// <summary>深度バッファ (D32_Float)</summary>
    public ITexture? Depth { get; set; }

    public void Release()
    {
        AlbedoMetallic?.Dispose();  AlbedoMetallic  = null;
        NormalRoughness?.Dispose(); NormalRoughness = null;
        EmissiveAO?.Dispose();      EmissiveAO      = null;
        Depth?.Dispose();           Depth           = null;
    }
}
