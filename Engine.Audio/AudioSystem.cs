namespace GameEngine.Audio;

/// <summary>
/// オーディオシステム共通実装。
/// WAV / OGG のデコード、2D / 3D 再生、フェード処理、3D 距離減衰を管理する。
///
/// プラットフォーム固有の出力（XAudio2 / OpenSL ES など）は IAudioBackend 経由で差し替え可能。
/// 実デバイスがなくても NullAudioBackend で動作するため、ゲームロジックのテストに使える。
/// </summary>
public sealed class AudioSystem : IAudioSystem
{
    private readonly IAudioBackend _backend;
    private readonly List<AudioSource> _sources = new();
    private AudioPosition    _listenerPos;
    private AudioOrientation _listenerOrientation = AudioOrientation.Default;
    private float _masterVolume = 1.0f;

    public float MasterVolume
    {
        get => _masterVolume;
        set
        {
            _masterVolume = Math.Clamp(value, 0f, 1f);
            _backend.SetMasterVolume(_masterVolume);
        }
    }

    public AudioSystem(IAudioBackend backend)
    {
        _backend = backend;
    }

    /// <summary>XAudio2（Windows）または OpenSL ES（Android）バックエンドで初期化する</summary>
    public AudioSystem() : this(new NullAudioBackend()) { }

    public void Initialize()
    {
        _backend.Initialize();
    }

    // ─── クリップ管理 ────────────────────────────────────────

    public IAudioClip LoadClip(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        AudioFormat format = ext switch
        {
            ".wav" => AudioFormat.Wav,
            ".ogg" => AudioFormat.OggVorbis,
            _ => throw new NotSupportedException($"未サポートのオーディオフォーマット: {ext}"),
        };
        return _backend.LoadClip(filePath, format);
    }

    public void UnloadClip(IAudioClip clip)
    {
        // 該当クリップを再生中のソースを停止
        foreach (var src in _sources.Where(s => s.Clip == clip))
            src.Stop();

        clip.Dispose();
    }

    // ─── 再生制御 ────────────────────────────────────────────

    public IAudioSource Play(IAudioClip clip, bool loop = false, float volume = 1.0f, float pitch = 1.0f)
    {
        var handle = _backend.CreateSource(clip);
        var source = new AudioSource(handle, clip, is3D: false)
        {
            Loop   = loop,
            Volume = volume,
            Pitch  = pitch,
        };
        _sources.Add(source);
        handle.Play();
        return source;
    }

    public IAudioSource Play3D(IAudioClip clip, AudioPosition position, bool loop = false, float volume = 1.0f)
    {
        var handle = _backend.CreateSource(clip);
        var source = new AudioSource(handle, clip, is3D: true)
        {
            Loop     = loop,
            Volume   = volume,
            Position = position,
        };
        _sources.Add(source);
        UpdateSourceAttenuation(source);
        handle.Play();
        return source;
    }

    public void StopAll()
    {
        foreach (var src in _sources)
            src.Stop();
    }

    public void SetListenerTransform(AudioPosition position, AudioOrientation orientation)
    {
        _listenerPos         = position;
        _listenerOrientation = orientation;
        _backend.SetListenerTransform(position, orientation);
    }

    // ─── フレーム処理 ────────────────────────────────────────

    public void Update(float deltaTime)
    {
        // 完了したソースを除去
        _sources.RemoveAll(s => !s.IsPlaying && s.FadeTarget < 0);

        foreach (var src in _sources)
        {
            // フェード処理
            if (src.FadeRemaining > 0)
            {
                src.FadeRemaining -= deltaTime;
                var t = 1f - MathF.Max(0, src.FadeRemaining) / src.FadeDuration;
                src.Volume = MathF.Lerp(src.FadeStartVolume, src.FadeTarget, t);
                if (src.FadeRemaining <= 0 && src.FadeTarget <= 0)
                    src.Stop();
            }

            // 3D 距離減衰
            if (src.Is3D)
                UpdateSourceAttenuation(src);
        }
    }

    private void UpdateSourceAttenuation(AudioSource src)
    {
        if (!src.Is3D) return;
        var dist = src.Position.DistanceTo(_listenerPos);
        var maxDist = MathF.Max(src.MaxDistance, 0.01f);
        // 逆二乗減衰（範囲 1m 以内はフルボリューム）
        var attenuation = MathF.Max(0f, 1f - (dist / maxDist));
        src.Handle.SetVolume(src.Volume * attenuation * _masterVolume);
        src.Handle.SetPosition(src.Position);
    }

    public void Dispose()
    {
        StopAll();
        _sources.Clear();
        _backend.Dispose();
    }
}

// ─────────────────────────────────────────────────────────────
// AudioSource 内部実装
// ─────────────────────────────────────────────────────────────

internal sealed class AudioSource : IAudioSource
{
    internal IAudioSourceHandle Handle  { get; }
    internal IAudioClip         Clip    { get; }
    internal bool               Is3D    { get; }

    // フェード制御
    internal float FadeRemaining  { get; set; } = -1f;
    internal float FadeDuration   { get; set; } = 1f;
    internal float FadeStartVolume { get; set; }
    internal float FadeTarget     { get; set; } = -1f;

    private float _volume = 1.0f;

    public bool IsPlaying => Handle.IsPlaying;
    public bool Loop
    {
        get => Handle.Loop;
        set => Handle.Loop = value;
    }
    public float Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0f, 1f);
            Handle.SetVolume(_volume);
        }
    }
    public float Pitch
    {
        get => Handle.Pitch;
        set => Handle.Pitch = value;
    }
    public AudioPosition Position { get; set; }
    public float MaxDistance { get; set; } = 50f;

    public AudioSource(IAudioSourceHandle handle, IAudioClip clip, bool is3D)
    {
        Handle = handle;
        Clip   = clip;
        Is3D   = is3D;
    }

    public void Stop()    => Handle.Stop();
    public void Pause()   => Handle.Pause();
    public void Resume()  => Handle.Resume();

    public void FadeOut(float durationSeconds)
    {
        FadeStartVolume = _volume;
        FadeTarget      = 0f;
        FadeDuration    = MathF.Max(durationSeconds, 0.001f);
        FadeRemaining   = FadeDuration;
    }

    public void FadeIn(float durationSeconds, float targetVolume = 1.0f)
    {
        FadeStartVolume = 0f;
        Volume          = 0f;
        FadeTarget      = MathF.Clamp(targetVolume, 0f, 1f);
        FadeDuration    = MathF.Max(durationSeconds, 0.001f);
        FadeRemaining   = FadeDuration;
    }

    public void Dispose() => Handle.Dispose();
}

// ─────────────────────────────────────────────────────────────
// バックエンド抽象化
// ─────────────────────────────────────────────────────────────

/// <summary>
/// プラットフォーム固有オーディオ出力バックエンド。
/// Windows: XAudio2Backend / Android: OboeBackend などを実装する。
/// </summary>
public interface IAudioBackend : IDisposable
{
    void Initialize();
    IAudioClip         LoadClip(string filePath, AudioFormat format);
    IAudioSourceHandle CreateSource(IAudioClip clip);
    void SetMasterVolume(float volume);
    void SetListenerTransform(AudioPosition position, AudioOrientation orientation);
}

/// <summary>個々の再生チャンネルを操作するハンドル</summary>
public interface IAudioSourceHandle : IDisposable
{
    bool  IsPlaying { get; }
    bool  Loop { get; set; }
    float Pitch { get; set; }
    void  Play();
    void  Stop();
    void  Pause();
    void  Resume();
    void  SetVolume(float volume);
    void  SetPosition(AudioPosition position);
}

// ─────────────────────────────────────────────────────────────
// NullAudioBackend（テスト・ヘッドレス環境用）
// ─────────────────────────────────────────────────────────────

/// <summary>
/// 音声を出力しないダミーバックエンド。
/// テスト・ヘッドレスサーバー・オーディオデバイスなし環境で使用する。
/// </summary>
public sealed class NullAudioBackend : IAudioBackend
{
    public void Initialize() { }

    public IAudioClip LoadClip(string filePath, AudioFormat format)
        => new NullAudioClip(Path.GetFileNameWithoutExtension(filePath), format);

    public IAudioSourceHandle CreateSource(IAudioClip clip)
        => new NullAudioSourceHandle();

    public void SetMasterVolume(float volume) { }
    public void SetListenerTransform(AudioPosition position, AudioOrientation orientation) { }
    public void Dispose() { }
}

internal sealed class NullAudioClip : IAudioClip
{
    public string      Name       { get; }
    public float       Duration   => 0f;
    public int         Channels   => 2;
    public int         SampleRate => 44100;
    public AudioFormat Format     { get; }

    public NullAudioClip(string name, AudioFormat format) { Name = name; Format = format; }
    public void Dispose() { }
}

internal sealed class NullAudioSourceHandle : IAudioSourceHandle
{
    public bool  IsPlaying { get; private set; }
    public bool  Loop      { get; set; }
    public float Pitch     { get; set; } = 1f;

    public void Play()    => IsPlaying = true;
    public void Stop()    => IsPlaying = false;
    public void Pause()   => IsPlaying = false;
    public void Resume()  => IsPlaying = true;
    public void SetVolume(float volume) { }
    public void SetPosition(AudioPosition position) { }
    public void Dispose() => IsPlaying = false;
}
