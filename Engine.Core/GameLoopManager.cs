namespace GameEngine.Core;

/// <summary>
/// ゲームループ制御クラス。
/// 実行状態（プレイ/一時停止/停止）を管理し、デルタタイム計算、
/// フレームレート制限を行う。
/// </summary>
public class GameLoopManager
{
    public enum LoopState
    {
        Stopped,
        Playing,
        Paused,
    }

    private LoopState _state = LoopState.Stopped;
    private double _lastTime;
    private double _accumulatedDelta;
    private int _frameCount;
    private double _fpsTimer;

    /// <summary>現在のループ状態</summary>
    public LoopState State => _state;

    /// <summary>前フレームからのデルタタイム（秒）</summary>
    public float DeltaTime { get; private set; }

    /// <summary>スムーズ化されたデルタタイム（秒）</summary>
    public float SmoothDeltaTime { get; private set; }

    /// <summary>タイムスケール（1.0=通常、0.5=半速、0=一時停止相当）</summary>
    public float TimeScale { get; set; } = 1.0f;

    /// <summary>最大フレームレート（0=無制限）</summary>
    public int MaxFrameRate { get; set; } = 60;

    /// <summary>現在のFPS</summary>
    public float CurrentFPS { get; private set; }

    /// <summary>ループを開始</summary>
    public void Play()
    {
        _state = LoopState.Playing;
        _lastTime = GetTime();
        _accumulatedDelta = 0;
        _frameCount = 0;
        _fpsTimer = 0;
    }

    /// <summary>ループを一時停止</summary>
    public void Pause()
    {
        if (_state == LoopState.Playing)
            _state = LoopState.Paused;
    }

    /// <summary>ループを再開</summary>
    public void Resume()
    {
        if (_state == LoopState.Paused)
            _state = LoopState.Playing;
    }

    /// <summary>ループを停止</summary>
    public void Stop()
    {
        _state = LoopState.Stopped;
        DeltaTime = 0;
        SmoothDeltaTime = 0;
        CurrentFPS = 0;
    }

    /// <summary>
    /// 1フレーム分の更新を行う。呼び出し元で毎フレーム呼ばれることを想定。
    /// 戻り値：true=フレーム処理を実行すべき、false=スキップ（フレームレート制限）
    /// </summary>
    public bool Tick()
    {
        if (_state != LoopState.Playing)
        {
            DeltaTime = 0;
            return false;
        }

        var currentTime = GetTime();
        var rawDelta = currentTime - _lastTime;
        _lastTime = currentTime;

        // フレームレート制限
        if (MaxFrameRate > 0)
        {
            var targetDelta = 1.0 / MaxFrameRate;
            if (rawDelta < targetDelta)
            {
                // 目標フレームレートに達していない場合はスキップ
                return false;
            }
        }

        // タイムスケールを適用
        DeltaTime = (float)(rawDelta * TimeScale);

        // デルタタイムのスムーズ化（指数移動平均）
        SmoothDeltaTime = SmoothDeltaTime * 0.9f + DeltaTime * 0.1f;

        // FPS計算
        _frameCount++;
        _fpsTimer += rawDelta;
        if (_fpsTimer >= 1.0)
        {
            CurrentFPS = (float)(_frameCount / _fpsTimer);
            _frameCount = 0;
            _fpsTimer = 0;
        }

        return true;
    }

    private static double GetTime()
    {
        return System.Diagnostics.Stopwatch.GetTimestamp() / (double)System.Diagnostics.Stopwatch.Frequency;
    }
}