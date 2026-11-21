namespace GameEngine.Core.Resources;

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

using GameEngine.Core.Graphics;

/// <summary>
/// テクスチャファイル（PNG/JPG）を読み込むローダー。
/// SixLabors.ImageSharp を使用し、クロスプラットフォームで画像をデコードする。
/// </summary>
public static class TextureLoader
{
    /// <summary>
    /// 画像ファイルを読み込み、RGBA32 ピクセルデータとメタデータを返す。
    /// </summary>
    public static TextureData Load(string filePath)
    {
        if (!System.IO.File.Exists(filePath))
            throw new FileNotFoundException($"テクスチャファイルが見つかりません: {filePath}", filePath);

        using var image = Image.Load<Rgba32>(filePath);

        // 必要に応じてリサイズ（2の累乗に丸めるなど、GPU テクスチャ制約に合わせる）
        // ここでは元のサイズをそのまま使用

        var width = image.Width;
        var height = image.Height;
        var pixelData = new byte[width * height * 4]; // RGBA32 = 4 bytes per pixel

        image.ProcessPixelRows(accessor =>
        {
            for (int y = 0; y < accessor.Height; y++)
            {
                var row = accessor.GetRowSpan(y);
                for (int x = 0; x < row.Length; x++)
                {
                    var pixel = row[x];
                    int offset = (y * width + x) * 4;
                    pixelData[offset] = pixel.R;
                    pixelData[offset + 1] = pixel.G;
                    pixelData[offset + 2] = pixel.B;
                    pixelData[offset + 3] = pixel.A;
                }
            }
        });

        return new TextureData
        {
            Width = width,
            Height = height,
            Format = TextureFormat.R8G8B8A8_UNorm,
            PixelData = pixelData,
        };
    }

    /// <summary>
    /// 読み込まれたテクスチャデータ。
    /// </summary>
    public class TextureData
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public TextureFormat Format { get; set; }
        public byte[] PixelData { get; set; } = Array.Empty<byte>();
    }
}