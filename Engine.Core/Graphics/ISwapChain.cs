namespace GameEngine.Core.Graphics;

/// <summary>
/// スワップチェーン抽象化インターフェース。
/// </summary>
public interface ISwapChain
{
    /// <summary>バックバッファテクスチャ</summary>
    ITexture BackBuffer { get; }

    /// <summary>現在のバッファインデックス</summary>
    int CurrentBackBufferIndex { get; }

    /// <summary>次のバッファにスワップ</summary>
    void Present();

    /// <summary>サイズ変更</summary>
    void Resize(int width, int height);
}