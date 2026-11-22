namespace GameEngine.Audio.Decoders;

/// <summary>
/// WAV ファイルデコーダー。
/// PCM (8-bit / 16-bit / 32-bit float) の RIFF/WAVE フォーマットを読み込む。
/// 外部ライブラリ不要の純粋 C# 実装。
/// </summary>
public static class WavDecoder
{
    // RIFF チャンク識別子
    private const uint RIFF_ID = 0x46464952; // "RIFF"
    private const uint WAVE_ID = 0x45564157; // "WAVE"
    private const uint FMT_ID  = 0x20746D66; // "fmt "
    private const uint DATA_ID = 0x61746164; // "data"

    private const ushort FORMAT_PCM        = 1;
    private const ushort FORMAT_IEEE_FLOAT = 3;
    private const ushort FORMAT_EXTENSIBLE = 0xFFFE;

    /// <summary>WAV ファイルをデコードして PCM float サンプル配列を返す</summary>
    /// <param name="filePath">ファイルパス</param>
    /// <returns>デコード結果</returns>
    public static WavData Decode(string filePath)
    {
        using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        using var br = new BinaryReader(fs);
        return Decode(br);
    }

    /// <summary>バイト配列から WAV をデコードする</summary>
    public static WavData DecodeFromBytes(byte[] data)
    {
        using var ms = new MemoryStream(data);
        using var br = new BinaryReader(ms);
        return Decode(br);
    }

    private static WavData Decode(BinaryReader br)
    {
        // ── RIFF ヘッダー ──────────────────────────────────────
        var riffId   = br.ReadUInt32();
        var fileSize = br.ReadUInt32(); // ファイルサイズ - 8
        var waveId   = br.ReadUInt32();

        if (riffId != RIFF_ID || waveId != WAVE_ID)
            throw new InvalidDataException("WAV ファイルではありません (RIFF/WAVE ヘッダー不正)");

        // ── チャンクを読み進める ──────────────────────────────
        int   channels   = 0;
        int   sampleRate = 0;
        ushort bitsPerSample = 0;
        ushort audioFormat   = 0;
        byte[]? pcmData = null;

        while (br.BaseStream.Position < br.BaseStream.Length - 4)
        {
            var chunkId   = br.ReadUInt32();
            var chunkSize = br.ReadUInt32();

            if (chunkId == FMT_ID)
            {
                // ── fmt チャンク ──────────────────────────────
                audioFormat   = br.ReadUInt16();
                channels      = br.ReadUInt16();
                sampleRate    = br.ReadInt32();
                /*byteRate*/   br.ReadInt32();
                /*blockAlign*/ br.ReadUInt16();
                bitsPerSample = br.ReadUInt16();

                // fmt チャンクの残りをスキップ（EXTENSIBLE など）
                var remaining = (int)chunkSize - 16;
                if (remaining > 0)
                    br.BaseStream.Seek(remaining, SeekOrigin.Current);
            }
            else if (chunkId == DATA_ID)
            {
                // ── data チャンク ─────────────────────────────
                pcmData = br.ReadBytes((int)chunkSize);
            }
            else
            {
                // 未知チャンクはスキップ
                br.BaseStream.Seek(chunkSize, SeekOrigin.Current);
            }
        }

        if (pcmData == null || channels == 0 || sampleRate == 0)
            throw new InvalidDataException("WAV の fmt / data チャンクが見つかりません");

        // ── PCM → float 変換 ──────────────────────────────────
        var samples = ConvertToFloat(pcmData, audioFormat, bitsPerSample);
        var duration = (float)samples.Length / (channels * sampleRate);

        return new WavData
        {
            Samples    = samples,
            Channels   = channels,
            SampleRate = sampleRate,
            Duration   = duration,
        };
    }

    private static float[] ConvertToFloat(byte[] pcmData, ushort audioFormat, ushort bitsPerSample)
    {
        if (audioFormat == FORMAT_IEEE_FLOAT && bitsPerSample == 32)
        {
            // 既に float
            var floats = new float[pcmData.Length / 4];
            Buffer.BlockCopy(pcmData, 0, floats, 0, pcmData.Length);
            return floats;
        }

        if (audioFormat == FORMAT_PCM || audioFormat == FORMAT_EXTENSIBLE)
        {
            switch (bitsPerSample)
            {
                case 8:
                {
                    // unsigned 8-bit → [-1, 1]
                    var result = new float[pcmData.Length];
                    for (int i = 0; i < pcmData.Length; i++)
                        result[i] = (pcmData[i] - 128) / 128.0f;
                    return result;
                }
                case 16:
                {
                    // signed 16-bit little-endian → [-1, 1]
                    var result = new float[pcmData.Length / 2];
                    for (int i = 0; i < result.Length; i++)
                    {
                        var sample = (short)(pcmData[i * 2] | (pcmData[i * 2 + 1] << 8));
                        result[i] = sample / 32768.0f;
                    }
                    return result;
                }
                case 24:
                {
                    // signed 24-bit little-endian → [-1, 1]
                    var result = new float[pcmData.Length / 3];
                    for (int i = 0; i < result.Length; i++)
                    {
                        int sample = pcmData[i * 3]
                                   | (pcmData[i * 3 + 1] << 8)
                                   | (pcmData[i * 3 + 2] << 16);
                        // 符号拡張
                        if ((sample & 0x800000) != 0)
                            sample |= unchecked((int)0xFF000000);
                        result[i] = sample / 8388608.0f;
                    }
                    return result;
                }
                case 32:
                {
                    // signed 32-bit PCM → [-1, 1]
                    var result = new float[pcmData.Length / 4];
                    for (int i = 0; i < result.Length; i++)
                    {
                        int sample = pcmData[i * 4]
                                   | (pcmData[i * 4 + 1] << 8)
                                   | (pcmData[i * 4 + 2] << 16)
                                   | (pcmData[i * 4 + 3] << 24);
                        result[i] = sample / 2147483648.0f;
                    }
                    return result;
                }
            }
        }

        throw new NotSupportedException(
            $"未サポートの WAV フォーマット: audioFormat={audioFormat}, bitsPerSample={bitsPerSample}");
    }
}

/// <summary>WAV デコード結果</summary>
public sealed class WavData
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
