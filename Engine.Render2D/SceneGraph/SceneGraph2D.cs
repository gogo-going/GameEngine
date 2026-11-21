namespace GameEngine.Render2D.SceneGraph;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Render2D.Cameras;
using GameEngine.Render2D.Sprites;

/// <summary>
/// 2Dシーングラフ。
/// ゲームオブジェクトの階層を管理し、カメラに基づいてスプライトバッチで描画する。
/// </summary>
public class SceneGraph2D : IDisposable
{
    private readonly SpriteBatch _spriteBatch;
    private readonly List<GameObject2D> _rootObjects = new();
    private bool _disposed;

    public SceneGraph2D(IGraphicsDevice device)
    {
        _spriteBatch = new SpriteBatch(device);
    }

    /// <summary>ルートオブジェクトを追加</summary>
    public void AddRoot(GameObject2D obj)
    {
        if (obj.Parent != null)
            obj.Parent.Children.Remove(obj);

        _rootObjects.Add(obj);
    }

    /// <summary>ルートオブジェクトを削除</summary>
    public void RemoveRoot(GameObject2D obj)
    {
        _rootObjects.Remove(obj);
    }

    /// <summary>すべてのオブジェクトを更新（Transform の伝播など）</summary>
    public void Update(float deltaTime)
    {
        // ここで個別オブジェクトの更新ロジックを呼び出せる（スクリプトなど）
        // 現在は階層構造の維持のみ
    }

    /// <summary>カメラに基づいてすべてのスプライトを描画</summary>
    public void Draw(Camera2D camera, ICommandBuffer commandBuffer, IPipeline pipeline, IShader shader)
    {
        _spriteBatch.Begin();

        foreach (var root in _rootObjects)
        {
            CollectSprites(root, camera);
        }

        _spriteBatch.End(commandBuffer, pipeline, shader);
    }

    private void CollectSprites(GameObject2D obj, Camera2D camera)
    {
        if (obj.Sprite != null)
        {
            // スプライトの位置をワールド座標に変換
            var worldPos = obj.WorldPosition;
            var sprite = obj.Sprite;

            // スプライトのコピーを作成してワールド位置を適用
            var worldSprite = new Sprite
            {
                Texture = sprite.Texture,
                Position = worldPos,
                Size = sprite.Size,
                Color = sprite.Color,
                Rotation = sprite.Rotation + obj.LocalRotation,
                LayerDepth = sprite.LayerDepth,
                FlipX = sprite.FlipX,
                FlipY = sprite.FlipY,
                SourceRect = sprite.SourceRect,
            };

            _spriteBatch.Draw(worldSprite);
        }

        foreach (var child in obj.Children)
        {
            CollectSprites(child, camera);
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            _spriteBatch.Dispose();
        }
    }
}