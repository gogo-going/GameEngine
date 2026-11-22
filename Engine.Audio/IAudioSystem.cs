namespace GameEngine.Audio;

/// <summary>
/// オーディオシステム抽象化インターフェース。
/// WAV / OGG 再生、音量・ピッチ制御、3D 空間音響をサポートする。
/// プラットフォーム固有実装（Windows XAudio2 / Android OpenSL ES や Oboe）は
/// このインターフェースの背後に配置する。
/// </summary>
public interface IAudioSystem
{
    // ─── 初期化・終了 ────────────────────────────────────────

    /// <summary>オーディオデバイスを初期化する</summary>
    void Initialize();

    /// <summary>リソースを解放する</summary>
    void Dispose();

    // ─── クリップ管理 ────────────────────────────────────────

    /// <summary>
    /// ファイルパスからオーディオクリップを読み込む。
    /// 対応フォーマット: WAV, OGG Vorbis
    /// </summary>
    IAudioClip LoadClip(string filePath);

    /// <summary>クリップを破棄する</summary>
    void UnloadClip(IAudioClip clip);

    // ─── 再生制御 ────────────────────────────────────────────

    /// <summary>クリップを 2D で再生する（位置に依存しない BGM・SE 向け）</summary>
    IAudioSource Play(IAudioClip clip, bool loop = false, float volume = 1.0f, float pitch = 1.0f);

    /// <summary>クリップを 3D 位置で再生する（効果音の空間音響向け）</summary>
    IAudioSource Play3D(IAudioClip clip, AudioPosition position, bool loop = false, float volume = 1.0f);

    /// <summary>全ての再生を停止する</summary>
    void StopAll();

    /// <summary>全体音量 [0, 1]</summary>
    float MasterVolume { get; set; }

    // ─── リスナー ────────────────────────────────────────────

    /// <summary>3D 音響リスナー位置・向きを更新する（通常はカメラと同期）</summary>
    void SetListenerTransform(AudioPosition position, AudioOrientation orientation);

    // ─── フレーム処理 ────────────────────────────────────────

    /// <summary>フレームごとに呼ぶ（3D 音響の距離計算・フェード処理など）</summary>
    void Update(float deltaTime);
}

// ─────────────────────────────────────────────────────────────
// オーディオクリップ
// ─────────────────────────────────────────────────────────────

/// <summary>オーディオクリップ（デコード済みまたは圧縮のままのオーディオデータ）</summary>
public interface IAudioClip : IDisposable
{
    /// <summary>クリップ名（ファイル名）</summary>
    string Name { get; }

    /// <summary>再生時間（秒）</summary>
    float Duration { get; }

    /// <summary>チャンネル数（1: モノラル, 2: ステレオ）</summary>
    int Channels { get; }

    /// <summary>サンプリングレート（Hz）</summary>
    int SampleRate { get; }

    /// <summary>フォーマット</summary>
    AudioFormat Format { get; }
}

/// <summary>オーディオフォーマット</summary>
public enum AudioFormat
{
    Wav,
    OggVorbis,
}

// ─────────────────────────────────────────────────────────────
// オーディオソース（再生中インスタンス）
// ─────────────────────────────────────────────────────────────

/// <summary>
/// 再生中のオーディオソース。
/// Play() の戻り値として取得し、音量やピッチをリアルタイムで変更できる。
/// </summary>
public interface IAudioSource : IDisposable
{
    /// <summary>現在再生中か</summary>
    bool IsPlaying { get; }

    /// <summary>ループ再生するか</summary>
    bool Loop { get; set; }

    /// <summary>音量 [0, 1]</summary>
    float Volume { get; set; }

    /// <summary>ピッチ（1.0 = 通常速度, 2.0 = 2倍速）</summary>
    float Pitch { get; set; }

    /// <summary>3D 位置（2D ソースには無効）</summary>
    AudioPosition Position { get; set; }

    /// <summary>3D 音響の最大距離</summary>
    float MaxDistance { get; set; }

    /// <summary>再生を停止する</summary>
    void Stop();

    /// <summary>一時停止する</summary>
    void Pause();

    /// <summary>再開する</summary>
    void Resume();

    /// <summary>フェードアウト（指定秒数かけて音量を 0 にして停止）</summary>
    void FadeOut(float durationSeconds);

    /// <summary>フェードイン（指定秒数かけて音量を targetVolume まで上げる）</summary>
    void FadeIn(float durationSeconds, float targetVolume = 1.0f);
}

// ─────────────────────────────────────────────────────────────
// 3D 音響 データ型
// ─────────────────────────────────────────────────────────────

/// <summary>3D 空間での位置</summary>
public readonly struct AudioPosition
{
    public float X { get; }
    public float Y { get; }
    public float Z { get; }

    public AudioPosition(float x, float y, float z) { X = x; Y = y; Z = z; }

    public static readonly AudioPosition Zero = new(0, 0, 0);

    public float DistanceTo(AudioPosition other)
    {
        var dx = X - other.X;
        var dy = Y - other.Y;
        var dz = Z - other.Z;
        return MathF.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    public override string ToString() => $"({X:F2}, {Y:F2}, {Z:F2})";
}

/// <summary>リスナーの向き（前方ベクトルと上方ベクトル）</summary>
public readonly struct AudioOrientation
{
    public float ForwardX { get; }
    public float ForwardY { get; }
    public float ForwardZ { get; }
    public float UpX { get; }
    public float UpY { get; }
    public float UpZ { get; }

    public AudioOrientation(
        float forwardX, float forwardY, float forwardZ,
        float upX, float upY, float upZ)
    {
        ForwardX = forwardX; ForwardY = forwardY; ForwardZ = forwardZ;
        UpX = upX; UpY = upY; UpZ = upZ;
    }

    /// <summary>デフォルト（前方: +Z、上方: +Y）</summary>
    public static readonly AudioOrientation Default = new(0, 0, 1, 0, 1, 0);
}
