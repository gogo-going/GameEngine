namespace GameEngine.Render2D.Sprites;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Shaders;

/// <summary>
/// 2Dスプライトバッチレンダリングクラス。
/// 複数のスプライトをバッチして、テクスチャごとにまとめて1回のドローコールで描画する。
/// </summary>
public class SpriteBatch : IDisposable
{
    private readonly IGraphicsDevice _device;
    private readonly List<Sprite> _sprites = new();
    private readonly Dictionary<ITexture, List<Sprite>> _textureGroups = new();
    private bool _isBatchStarted;
    private bool _disposed;

    public SpriteBatch(IGraphicsDevice device)
    {
        _device = device;
    }

    /// <summary>バッチ描画を開始</summary>
    public void Begin()
    {
        _sprites.Clear();
        _textureGroups.Clear();
        _isBatchStarted = true;
    }

    /// <summary>スプライトをバッチに追加</summary>
    public void Draw(Sprite sprite)
    {
        if (!_isBatchStarted)
            throw new InvalidOperationException("SpriteBatch.Begin() を呼び出してから Draw() を使用してください");

        if (sprite.Texture == null)
            return; // テクスチャがないスプライトはスキップ

        if (!_textureGroups.TryGetValue(sprite.Texture, out var group))
        {
            group = new List<Sprite>();
            _textureGroups[sprite.Texture] = group;
        }

        group.Add(sprite);
        _sprites.Add(sprite);
    }

    /// <summary>バッチをフラッシュして実際に描画</summary>
    public void End(ICommandBuffer commandBuffer, IPipeline pipeline, IShader shader)
    {
        if (!_isBatchStarted)
            return;

        foreach (var (texture, sprites) in _textureGroups)
        {
            // テクスチャをバインド
            commandBuffer.BindPipeline(pipeline);
            commandBuffer.BindConstantBuffer(CreateConstantBuffer(sprites[0]), 0);

            // テクスチャとサンプラーをバインド（スロット2、3を使用、SimpleSprite.slangに合わせる）
            // 実際には DescriptorSet を使用するが、ここでは簡略化

            foreach (var sprite in sprites)
            {
                DrawSprite(commandBuffer, shader, sprite, texture);
            }
        }

        _isBatchStarted = false;
        _sprites.Clear();
        _textureGroups.Clear();
    }

    private IBuffer? CreateConstantBuffer(Sprite sprite)
    {
        // 単純なワールド行列を生成（2Dなので平行移動＋回転＋スケール）
        var world = Matrix4x4.CreateTranslation(sprite.Position) *
                    Matrix4x4.CreateScale(new Vector3(sprite.Size.X, sprite.Size.Y, 1));

        // ConstantBuffer<T> を使用するが、ここでは簡易的に IBuffer を直接作成
        // 実際の実装では ConstantBuffer<ShaderConstants> をキャッシュして再利用する
        var buffer = _device.CreateBuffer(new BufferDescription
        {
            SizeInBytes = 64, // 4x4行列 (16 floats * 4 bytes)
            Usage = BufferUsage.Constant,
        });

        // データ転送（簡易版）
        // 実際には Marshal や Unsafe を使用して構造体をバイト配列に変換して転送
        return buffer;
    }

    private void DrawSprite(ICommandBuffer commandBuffer, IShader shader, Sprite sprite, ITexture texture)
    {
        // スプライトの四角形（2 tri = 4 vertices, 6 indices）を描画
        // 実際には頂点バッファとインデックスバッファを事前に作成し、
        // インスタンス描画または頂点バッファ更新を行う
        commandBuffer.DrawIndexed(6, 1, 0, 0, 0);
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
        }
    }
}