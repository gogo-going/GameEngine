namespace GameEngine.Core.Graphics;

/// <summary>
/// GPUリソース抽象化インターフェース。
/// </summary>
public interface IResource : IDisposable
{
    /// <summary>リソース名（デバッグ用）</summary>
    string? Name { get; set; }
}

/// <summary>
/// テクスチャ抽象化インターフェース。
/// </summary>
public interface ITexture : IResource
{
    /// <summary>幅（ピクセル）</summary>
    int Width { get; }

    /// <summary>高さ（ピクセル）</summary>
    int Height { get; }

    /// <summary>フォーマット</summary>
    TextureFormat Format { get; }

    /// <summary>ピクセルデータをアップロード</summary>
    void SetData(IntPtr data, int sizeInBytes);
}

/// <summary>
/// バッファ抽象化インターフェース。
/// </summary>
public interface IBuffer : IResource
{
    /// <summary>バッファサイズ（バイト）</summary>
    int SizeInBytes { get; }

    /// <summary>データを書き込む</summary>
    void SetData(IntPtr data, int sizeInBytes, int offset = 0);
}

/// <summary>
/// シェーダー抽象化インターフェース。
/// Slang で事前コンパイル済みバイナリ（HLSL / SPIR-V）をラップする。
/// </summary>
public interface IShader : IResource
{
    /// <summary>シェーダーステージ</summary>
    ShaderStage Stage { get; }

    /// <summary>シェーダーバイトコード</summary>
    byte[] Bytecode { get; }
}