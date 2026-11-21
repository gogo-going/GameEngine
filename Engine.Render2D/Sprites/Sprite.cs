namespace GameEngine.Render2D.Sprites;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;

/// <summary>
/// 2Dスプライトの基本データ。
/// テクスチャ、位置、サイズ、色、回転、レイヤー深度を保持する。
/// </summary>
public class Sprite
{
    public string? Name { get; set; }
    public ITexture? Texture { get; set; }

    public Vector3 Position { get; set; }
    public Vector2 Size { get; set; } = new(1, 1);
    public Vector4 Color { get; set; } = new(1, 1, 1, 1);
    public float Rotation { get; set; }
    public float LayerDepth { get; set; }
    public bool FlipX { get; set; }
    public bool FlipY { get; set; }

    /// <summary>ソース矩形（テクスチャ内の使用領域、正規化座標 0〜1）</summary>
    public RectangleF SourceRect { get; set; } = new(0, 0, 1, 1);

    public Sprite() { }

    public Sprite(ITexture? texture, Vector3 position, Vector2 size, Vector4? color = null)
    {
        Texture = texture;
        Position = position;
        Size = size;
        Color = color ?? new Vector4(1, 1, 1, 1);
    }
}

/// <summary>正規化された矩形（0〜1範囲）</summary>
public struct RectangleF
{
    public float X;
    public float Y;
    public float Width;
    public float Height;

    public RectangleF(float x, float y, float width, float height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }
}