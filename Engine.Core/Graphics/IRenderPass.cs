namespace GameEngine.Core.Graphics;

/// <summary>
/// レンダーパス抽象化インターフェース。
/// 2Dパス / 3Dパス / UIパス などを定義する。
/// </summary>
public interface IRenderPass
{
    /// <summary>レンダーパス名</summary>
    string Name { get; }

    /// <summary>クリアカラー</summary>
    Color4 ClearColor { get; set; }

    /// <summary>クリアフラグ</summary>
    ClearFlags ClearFlags { get; set; }
}

/// <summary>カラーフォーマット付きRGBA</summary>
public struct Color4
{
    public float R, G, B, A;
    public Color4(float r, float g, float b, float a) { R = r; G = g; B = b; A = a; }
}

/// <summary>クリアフラグ</summary>
[Flags]
public enum ClearFlags
{
    None = 0,
    Color = 1 << 0,
    Depth = 1 << 1,
    Stencil = 1 << 2,
    All = Color | Depth | Stencil,
}