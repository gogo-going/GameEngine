namespace GameEngine.Audio.Decoders;

/// <summary>
/// OGG Vorbis デコーダー インターフェース定義。
///
/// OGG Vorbis のデコードには NVorbis（純粋 C# 実装）を推奨する。
/// 実装クラスは NVorbis への参照を Engine.Audio.csproj に追加した後、
/// NVorbisOggDecoder として作成する。
///
/// パッケージ追加方法:
///   dotnet add Engine.Audio package NVorbis
///
/// NVorbis が利用できない環境では OggDecoderStub が代わりにサイレント音声を返す。
/// </summary>
public interface IOggDecoder
{
    /// <summary>OGG ファイルをデコードして PCM float サンプル配列を返す</summary>
    OggData Decode(string filePath);

    /// <summary>バイト配列から OGG をデコードする</summary>
    OggData DecodeFromBytes(byte[] data);
}

/// <summary>OGG デコード結果</summary>
public sealed class OggData
{
    /// <summary>PCM サンプル（インターリーブ、正規化 [-1, 1]）</summary>
    public float[] Samples    { get; init; } = Array.Empty<float>();

    /// <summary>チャンネル数</summary>
    public int Channels   { get; init; }

    /// <summary>サンプリングレート（Hz）</summary>
    public int SampleRate { get; init; }

    /// <summary>再生時間（秒）</summary>
    public float Duration  { get; init; }
}

/// <summary>
/// NVorbis を使った OGG Vorbis デコーダー実装。
/// Engine.Audio.csproj に NVorbis パッケージを追加したら有効化する。
///
/// 有効化手順:
///   1. Engine.Audio.csproj で PackageReference NVorbis を追加する
///   2. このクラスのコメントアウトを外す
/// </summary>
/// <remarks>
/// NVorbis 未追加時は OggDecoderStub を使用すること。
/// </remarks>
// public sealed class NVorbisOggDecoder : IOggDecoder
// {
//     public OggData Decode(string filePath)
//     {
//         using var vorbis = new NVorbis.VorbisReader(filePath);
//         return ReadAll(vorbis);
//     }
//
//     public OggData DecodeFromBytes(byte[] data)
//     {
//         using var ms     = new System.IO.MemoryStream(data);
//         using var vorbis = new NVorbis.VorbisReader(ms, closeStreamOnDispose: false);
//         return ReadAll(vorbis);
//     }
//
//     private static OggData ReadAll(NVorbis.VorbisReader vorbis)
//     {
//         var channels   = vorbis.Channels;
//         var sampleRate = vorbis.SampleRate;
//         var totalSamples = (int)(vorbis.TotalTime.TotalSeconds * sampleRate * channels) + 4096;
//         var buffer     = new float[totalSamples];
//         var read       = vorbis.ReadSamples(buffer, 0, buffer.Length);
//         var samples    = buffer[..read];
//         var duration   = (float)read / (channels * sampleRate);
//         return new OggData { Samples = samples, Channels = channels, SampleRate = sampleRate, Duration = duration };
//     }
// }

/// <summary>
/// OGG デコーダースタブ（NVorbis 未追加時のフォールバック）。
/// 無音の PCM データを返す。
/// </summary>
public sealed class OggDecoderStub : IOggDecoder
{
    public OggData Decode(string filePath)
        => new() { Samples = Array.Empty<float>(), Channels = 2, SampleRate = 44100, Duration = 0f };

    public OggData DecodeFromBytes(byte[] data)
        => new() { Samples = Array.Empty<float>(), Channels = 2, SampleRate = 44100, Duration = 0f };
}
