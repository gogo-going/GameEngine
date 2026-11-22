namespace GameEngine.Input.Platforms;

/// <summary>
/// Android タッチ入力プロバイダー。
/// Android NativeActivity の AInputEvent（NDK）または .NET MAUI の Touch イベントを
/// InputEvent に変換して InputSystem へ流し込む。
///
/// .NET MAUI 統合例:
///   var provider = new AndroidInputProvider(inputSystem);
///   // MAUI ContentPage の Touch イベントから:
///   provider.HandleTouchBegin(id, x, y, pressure);
///   provider.HandleTouchMove(id, x, y, pressure);
///   provider.HandleTouchEnd(id);
///
/// NDK 直接統合例（Android.Game.Activity):
///   provider.HandleNativeInputEvent(aInputEvent);
/// </summary>
public sealed class AndroidInputProvider
{
    private readonly IInputSystem _input;

    // Android NDK AInputEvent 型定数
    private const int AINPUT_EVENT_TYPE_MOTION = 2;
    private const int AMOTION_EVENT_ACTION_DOWN     = 0;
    private const int AMOTION_EVENT_ACTION_UP       = 1;
    private const int AMOTION_EVENT_ACTION_MOVE     = 2;
    private const int AMOTION_EVENT_ACTION_CANCEL   = 3;
    private const int AMOTION_EVENT_ACTION_POINTER_DOWN = 5;
    private const int AMOTION_EVENT_ACTION_POINTER_UP   = 6;

    // Android KeyEvent 定数
    private const int AINPUT_EVENT_TYPE_KEY = 1;
    private const int AKEY_EVENT_ACTION_DOWN = 0;
    private const int AKEY_EVENT_ACTION_UP   = 1;

    public AndroidInputProvider(IInputSystem input)
    {
        _input = input;
    }

    // ─── .NET MAUI / Xamarin Touch イベントラッパー ───────────

    /// <summary>指が触れた（MAUI TouchEffect や GestureRecognizer から呼ぶ）</summary>
    public void HandleTouchBegin(int id, float x, float y, float pressure = 1.0f)
    {
        _input.ProcessEvent(new InputEvent
        {
            Type          = InputEventType.TouchBegin,
            TouchId       = id,
            TouchX        = x,
            TouchY        = y,
            TouchPressure = pressure,
        });
    }

    /// <summary>指が動いた</summary>
    public void HandleTouchMove(int id, float x, float y, float pressure = 1.0f)
    {
        _input.ProcessEvent(new InputEvent
        {
            Type          = InputEventType.TouchMove,
            TouchId       = id,
            TouchX        = x,
            TouchY        = y,
            TouchPressure = pressure,
        });
    }

    /// <summary>指が離れた</summary>
    public void HandleTouchEnd(int id, float x, float y)
    {
        _input.ProcessEvent(new InputEvent
        {
            Type    = InputEventType.TouchEnd,
            TouchId = id,
            TouchX  = x,
            TouchY  = y,
        });
    }

    /// <summary>タッチがキャンセルされた（電話着信など）</summary>
    public void HandleTouchCancel(int id)
    {
        _input.ProcessEvent(new InputEvent
        {
            Type    = InputEventType.TouchCancel,
            TouchId = id,
        });
    }

    // ─── バーチャルキーボード / ゲームパッドキー ──────────────

    /// <summary>Android KeyEvent から KeyCode に変換して InputSystem に流し込む</summary>
    public void HandleKeyEvent(int androidKeyCode, bool isDown)
    {
        var keyCode = AndroidKeyCodeToKeyCode(androidKeyCode);
        if (keyCode == KeyCode.Unknown) return;

        _input.ProcessEvent(new InputEvent
        {
            Type = isDown ? InputEventType.KeyDown : InputEventType.KeyUp,
            Key  = keyCode,
        });
    }

    // ─── Android NDK 直接統合（P/Invoke） ────────────────────
    // .NET MAUI では通常不要だが、NativeActivity ベースの場合に使用する。

    /// <summary>
    /// Android NDK AInputEvent を処理する。
    /// NativeActivity の android_app->onInputEvent コールバックから呼び出す。
    /// eventPtr は AInputEvent* の IntPtr。
    /// </summary>
    public bool HandleNativeInputEvent(IntPtr eventPtr)
    {
        if (eventPtr == IntPtr.Zero) return false;

        // NDK バインディング（P/Invoke）はプロジェクトのネイティブレイヤーで定義。
        // ここではインターフェースのみ定義し、実際の呼び出しはネイティブブリッジに委ねる。
        // 型チェック・タッチポインター処理はネイティブブリッジ側から
        // HandleTouchBegin / Move / End を呼ぶ形で連携する。
        return false;
    }

    // ─── Android KeyCode → KeyCode 変換 ─────────────────────

    /// <summary>
    /// Android の KEYCODE_* 定数を共通 KeyCode に変換する。
    /// https://developer.android.com/reference/android/view/KeyEvent
    /// </summary>
    private static KeyCode AndroidKeyCodeToKeyCode(int androidKeyCode)
    {
        // A–Z (Android: 29–54 = A–Z)
        if (androidKeyCode >= 29 && androidKeyCode <= 54)
            return (KeyCode)('A' + (androidKeyCode - 29));

        // 0–9 (Android: 7–16 = 0–9)
        if (androidKeyCode >= 7 && androidKeyCode <= 16)
            return (KeyCode)('0' + (androidKeyCode - 7));

        return androidKeyCode switch
        {
            62  => KeyCode.Space,
            66  => KeyCode.Enter,
            4   => KeyCode.Escape,    // KEYCODE_BACK
            61  => KeyCode.Tab,
            67  => KeyCode.Backspace, // KEYCODE_DEL
            112 => KeyCode.Delete,    // KEYCODE_FORWARD_DEL
            59  => KeyCode.LeftShift,
            60  => KeyCode.RightShift,
            113 => KeyCode.LeftCtrl,
            114 => KeyCode.RightCtrl,
            57  => KeyCode.LeftAlt,
            58  => KeyCode.RightAlt,
            19  => KeyCode.Up,
            20  => KeyCode.Down,
            21  => KeyCode.Left,
            22  => KeyCode.Right,
            _   => KeyCode.Unknown,
        };
    }
}

/// <summary>
/// タッチジェスチャー検出ユーティリティ。
/// InputSystem の TouchPoints から一般的なジェスチャーを検出する。
/// </summary>
public static class TouchGestureDetector
{
    // ─── タップ検出 ───────────────────────────────────────────

    /// <summary>
    /// シングルタップを検出する。
    /// Ended フェーズで移動量が閾値以内のタッチを「タップ」と判定する。
    /// </summary>
    public static bool IsTap(TouchPoint touch, float maxMoveDelta = 10f)
    {
        return touch.Phase == TouchPhase.Ended
            && MathF.Abs(touch.DeltaX) <= maxMoveDelta
            && MathF.Abs(touch.DeltaY) <= maxMoveDelta;
    }

    // ─── ピンチ検出 ───────────────────────────────────────────

    /// <summary>
    /// 2 点ピンチの拡縮率を返す（1.0 = 変化なし、> 1.0 = 拡大、&lt; 1.0 = 縮小）。
    /// TouchPoints に 2 点以上必要。
    /// </summary>
    public static float GetPinchScale(IReadOnlyList<TouchPoint> touches,
                                      float prevDist, out float currentDist)
    {
        currentDist = prevDist;
        if (touches.Count < 2) return 1.0f;

        var a = touches[0];
        var b = touches[1];
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        currentDist = MathF.Sqrt(dx * dx + dy * dy);

        return prevDist > 0 ? currentDist / prevDist : 1.0f;
    }

    // ─── スワイプ検出 ─────────────────────────────────────────

    /// <summary>スワイプ方向を返す（Ended フェーズで有効）</summary>
    public static SwipeDirection GetSwipeDirection(TouchPoint touch, float minDelta = 20f)
    {
        if (touch.Phase != TouchPhase.Ended) return SwipeDirection.None;

        var absDx = MathF.Abs(touch.DeltaX);
        var absDy = MathF.Abs(touch.DeltaY);

        if (absDx < minDelta && absDy < minDelta) return SwipeDirection.None;

        if (absDx > absDy)
            return touch.DeltaX > 0 ? SwipeDirection.Right : SwipeDirection.Left;
        else
            return touch.DeltaY > 0 ? SwipeDirection.Down : SwipeDirection.Up;
    }
}

/// <summary>スワイプ方向</summary>
public enum SwipeDirection
{
    None,
    Left,
    Right,
    Up,
    Down,
}
