using System;

namespace GameEngine.Core.Rendering;

/// <summary>
/// レンダリングパイプラインファクトリ。
/// ゲームプロジェクト設定に基づき、適切な IRenderPipeline 実装を生成する。
/// </summary>
public static class RenderPipelineFactory
{
    /// <summary>
    /// パイプラインタイプに基づき IRenderPipeline を作成
    /// </summary>
    public static IRenderPipeline CreatePipeline(RenderPipelineType type)
    {
        return type switch
        {
            RenderPipelineType.Forward => new ForwardPipeline(),
            RenderPipelineType.ForwardPlus => new ForwardPlusPipeline(),
            RenderPipelineType.ClusteredForward => new ClusteredForwardPipeline(),
            RenderPipelineType.Deferred => new DeferredPipeline(),
            _ => throw new ArgumentException($"未サポートのパイプラインタイプ: {type}", nameof(type)),
        };
    }

    /// <summary>
    /// 設定ファイル（JSON など）からパイプラインタイプを解決
    /// </summary>
    public static RenderPipelineType ResolvePipelineType(string? pipelineName)
    {
        return pipelineName?.ToLowerInvariant() switch
        {
            "forward" => RenderPipelineType.Forward,
            "forwardplus" or "forward+" => RenderPipelineType.ForwardPlus,
            "clusteredforward" or "clustered" => RenderPipelineType.ClusteredForward,
            "deferred" => RenderPipelineType.Deferred,
            null or "default" => RenderPipelineType.ForwardPlus, // M780 デフォルト
            _ => throw new ArgumentException($"未知のパイプライン名: {pipelineName}", nameof(pipelineName)),
        };
    }
}

/// <summary>基本フォワードレンダリングパイプライン（スタブ）</summary>
public class ForwardPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.Forward;

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        // Forward パイプライン初期化（単純なフォワードレンダリング）
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        // 各レンダーオブジェクトを順に描画（ライト数制限あり）
    }

    public void Resize(int width, int height)
    {
    }

    public void Dispose()
    {
    }
}

/// <summary>Forward+ (Tiled Forward) パイプライン</summary>
/// 画面をタイル分割し、各タイルに影響するライトのみをカリングしてフォワードレンダリングする。
public class ForwardPlusPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.ForwardPlus;

    private int _tileWidth = 16;
    private int _tileHeight = 16;
    private int _tileCountX;
    private int _tileCountY;
    private List<List<int>> _lightIndexLists = new();

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        _tileCountX = (width + _tileWidth - 1) / _tileWidth;
        _tileCountY = (height + _tileHeight - 1) / _tileHeight;
        _lightIndexLists = new List<List<int>>(_tileCountX * _tileCountY);
        for (int i = 0; i < _tileCountX * _tileCountY; i++)
            _lightIndexLists.Add(new List<int>());
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        // 1. タイルごとのライトインデックスリストをクリア
        foreach (var list in _lightIndexLists)
            list.Clear();

        // 2. 各ライトをタイルにカリング
        CullLightsToTiles(scene.Lights, camera);

        // 3. 各レンダーオブジェクトをフォワードレンダリング
        //    (実際にはシェーダーがタイルのライトリストを参照する)
        foreach (var obj in scene.RenderObjects)
        {
            // オブジェクトが属するタイルのライトを使用して描画（スタブ）
        }
    }

    private void CullLightsToTiles(List<Light> lights, Camera camera)
    {
        var viewProj = camera.ViewProjectionMatrix;

        for (int lightIdx = 0; lightIdx < lights.Count; lightIdx++)
        {
            var light = lights[lightIdx];

            // ライトの影響範囲（単純化：球体）
            var lightRadius = light.Range;

            // ライト位置をクリップ空間に変換
            var lightPosClip = viewProj * new Vector4(light.Position.X, light.Position.Y, light.Position.Z, 1);

            // 影響タイル範囲を概算（簡易版：ライト位置のタイルと周辺タイル）
            var tileX = (int)((lightPosClip.X + 1) * 0.5f * _tileCountX);
            var tileY = (int)((1 - lightPosClip.Y) * 0.5f * _tileCountY);

            tileX = Math.Clamp(tileX, 0, _tileCountX - 1);
            tileY = Math.Clamp(tileY, 0, _tileCountY - 1);

            // ライトが影響するタイル範囲（簡易：3x3 タイル）
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    var tx = tileX + dx;
                    var ty = tileY + dy;
                    if (tx >= 0 && tx < _tileCountX && ty >= 0 && ty < _tileCountY)
                    {
                        var tileIndex = ty * _tileCountX + tx;
                        _lightIndexLists[tileIndex].Add(lightIdx);
                    }
                }
            }
        }
    }

    public void Resize(int width, int height)
    {
        _tileCountX = (width + _tileWidth - 1) / _tileWidth;
        _tileCountY = (height + _tileHeight - 1) / _tileHeight;
        _lightIndexLists = new List<List<int>>(_tileCountX * _tileCountY);
        for (int i = 0; i < _tileCountX * _tileCountY; i++)
            _lightIndexLists.Add(new List<int>());
    }

    public void Dispose()
    {
        _lightIndexLists.Clear();
    }
}

/// <summary>Clustered Forward パイプライン（スタブ）</summary>
public class ClusteredForwardPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.ClusteredForward;

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        // 3Dクラスターバッファの作成
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        // 3Dクラスター単位でライトカリングしてフォワードレンダリング
    }

    public void Resize(int width, int height)
    {
    }

    public void Dispose()
    {
    }
}

/// <summary>Deferred レンダリングパイプライン（スタブ、上位GPU向け）</summary>
public class DeferredPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.Deferred;

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        // Gバッファ（法線、深度、材質など）の作成
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        // ジオメトリパス → デファードライティングパス
    }

    public void Resize(int width, int height)
    {
    }

    public void Dispose()
    {
    }
}