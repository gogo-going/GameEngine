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

/// <summary>Forward+ (Tiled Forward) パイプライン（スタブ）</summary>
public class ForwardPlusPipeline : IRenderPipeline
{
    public RenderPipelineType PipelineType => RenderPipelineType.ForwardPlus;

    public void Initialize(IGraphicsDevice device, int width, int height)
    {
        // タイル分割バッファ、ライトインデックスリストの作成
    }

    public void RenderFrame(Scene scene, Camera camera)
    {
        // タイル単位でライトカリングしてフォワードレンダリング
    }

    public void Resize(int width, int height)
    {
    }

    public void Dispose()
    {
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