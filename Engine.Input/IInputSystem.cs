namespace GameEngine.Input;

/// <summary>
/// 入力システム抽象化インターフェース。
/// キーボード・マウス・ゲームパッド・タッチ入力を統一的に扱う。
/// プラットフォーム固有実装（Windows Win32 / Android）はこのインターフェースの背後に配置する。
/// </summary>
public interface IInputSystem
{
    // ─── キーボード ───────────────────────────────────────────

    /// <summary>指定キーが現在押されているか</summary>
    bool IsKeyDown(KeyCode key);

    /// <summary>このフレームで押されたか（エッジ検出）</summary>
    bool IsKeyPressed(KeyCode key);

    /// <summary>このフレームで離されたか（エッジ検出）</summary>
    bool IsKeyReleased(KeyCode key);

    // ─── マウス ───────────────────────────────────────────────

    /// <summary>マウスカーソル位置（ウィンドウ座標、ピクセル）</summary>
    MousePosition MousePosition { get; }

    /// <summary>前フレームからのカー���ル移動量</summary>
    MousePosition MouseDelta { get; }

    /// <summary>マウスホイール累積値（このフレームの差分）</summary>
    float MouseScrollDelta { get; }

    /// <summary>マウスボタンが現在押されているか</summary>
    bool IsMouseButtonDown(MouseButton button);

    /// <summary>このフレームで押されたか</summary>
    bool IsMouseButtonPressed(MouseButton button);

    /// <summary>このフレームで離されたか</summary>
    bool IsMouseButtonReleased(MouseButton button);

    // ─── ゲームパッド ─────────────────────────────────────────

    /// <summary>接続されているゲームパッド数</summary>
    int GamepadCount { get; }

    /// <summary>ゲームパッドのスナップショットを取得</summary>
    GamepadState GetGamepadState(int index = 0);

    // ─── タッチ ───────────────────────────────────────────────

    /// <summary>現在のタッチ点一覧（Android / タッチ対応デバイス用）</summary>
    IReadOnlyList<TouchPoint> TouchPoints { get; }

    // ─── フレーム管理 ─────────────────────────────────────────

    /// <summary>フレーム開始時に呼ぶ（前フレームの状態を保存してエッジ検出を更新）</summary>
    void BeginFrame();

    /// <summary>プラットフォームから生のイベントを処理する（PumpEvents 後に呼ぶ）</summary>
    void ProcessEvent(InputEvent ev);
}

// ─────────────────────────────────────────────────────────────
// キーコード
// ─────────────────────────────────────────────────────────────

/// <summary>
/// プラットフォーム共通キーコード。
/// Win32 仮想キー / Android KeyEvent.KEYCODE_* と対応付けて使用する。
/// </summary>
public enum KeyCode
{
    Unknown = 0,

    // 文字キー
    A = 65, B, C, D, E, F, G, H, I, J, K, L, M,
    N, O, P, Q, R, S, T, U, V, W, X, Y, Z,

    // 数字
    Num0 = 48, Num1, Num2, Num3, Num4,
    Num5, Num6, Num7, Num8, Num9,

    // ファンクション
    F1 = 112, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12,

    // 制御
    Space     = 32,
    Enter     = 13,
    Escape    = 27,
    Tab       = 9,
    Backspace = 8,
    Delete    = 46,
    Insert    = 45,
    Home      = 36,
    End       = 35,
    PageUp    = 33,
    PageDown  = 34,

    // 矢印
    Left  = 37,
    Up    = 38,
    Right = 39,
    Down  = 40,

    // 修飾
    LeftShift   = 160,
    RightShift  = 161,
    LeftCtrl    = 162,
    RightCtrl   = 163,
    LeftAlt     = 164,
    RightAlt    = 165,
    LeftSuper   = 91,
    RightSuper  = 92,
}

// ─────────────────────────────────────────────────────────────
// マウス
// ─────────────────────────────────────────────────────────────

/// <summary>マウスボタン</summary>
public enum MouseButton
{
    Left   = 0,
    Right  = 1,
    Middle = 2,
    X1     = 3,
    X2     = 4,
}

/// <summary>マウス座標（ウィンドウ左上原点、ピクセル単位）</summary>
public readonly struct MousePosition
{
    public float X { get; }
    public float Y { get; }

    public MousePosition(float x, float y) { X = x; Y = y; }

    public static MousePosition operator -(MousePosition a, MousePosition b)
        => new(a.X - b.X, a.Y - b.Y);

    public override string ToString() => $"({X:F1}, {Y:F1})";
}

// ─────────────────────────────────────────────────────────────
// ゲームパッド
// ─────────────────────────────────────────────────────────────

/// <summary>ゲームパッドボタンビットフラグ</summary>
[Flags]
public enum GamepadButton
{
    None        = 0,
    A           = 1 << 0,
    B           = 1 << 1,
    X           = 1 << 2,
    Y           = 1 << 3,
    LeftBumper  = 1 << 4,
    RightBumper = 1 << 5,
    Back        = 1 << 6,
    Start       = 1 << 7,
    Guide       = 1 << 8,
    LeftThumb   = 1 << 9,
    RightThumb  = 1 << 10,
    DPadUp      = 1 << 11,
    DPadDown    = 1 << 12,
    DPadLeft    = 1 << 13,
    DPadRight   = 1 << 14,
}

/// <summary>ゲームパッド状態スナップショット</summary>
public readonly struct GamepadState
{
    /// <summary>接続されているか</summary>
    public bool IsConnected { get; init; }

    /// <summary>押されているボタン（ビットフラグ）</summary>
    public GamepadButton Buttons { get; init; }

    /// <summary>左スティック X [-1, 1]</summary>
    public float LeftStickX { get; init; }

    /// <summary>左スティック Y [-1, 1]（上が +1）</summary>
    public float LeftStickY { get; init; }

    /// <summary>右スティック X [-1, 1]</summary>
    public float RightStickX { get; init; }

    /// <summary>右スティック Y [-1, 1]（上が +1）</summary>
    public float RightStickY { get; init; }

    /// <summary>左トリガー [0, 1]</summary>
    public float LeftTrigger { get; init; }

    /// <summary>右トリガー [0, 1]</summary>
    public float RightTrigger { get; init; }

    /// <summary>指定ボタンが押されているか</summary>
    public bool IsButtonDown(GamepadButton button) => (Buttons & button) != 0;
}

// ─────────────────────────────────────────────────────────────
// タッチ
// ─────────────────────────────────────────────────────────────

/// <summary>タッチフェーズ</summary>
public enum TouchPhase
{
    Began,    // 指が触れた
    Moved,    // 指が動いた
    Stationary, // 触れたまま動かない
    Ended,    // 指が離れた
    Cancelled, // システムがキャンセル
}

/// <summary>タッチ点情報</summary>
public readonly struct TouchPoint
{
    /// <summary>タッチ ID（マルチタッチ識別用）</summary>
    public int Id { get; init; }

    /// <summary>スクリーン座標 (ピクセル)</summary>
    public float X { get; init; }
    public float Y { get; init; }

    /// <summary>前フレームからの移動量</summary>
    public float DeltaX { get; init; }
    public float DeltaY { get; init; }

    /// <summary>圧力 [0, 1]（非対応デバイスは 1.0）</summary>
    public float Pressure { get; init; }

    /// <summary>タッチフェーズ</summary>
    public TouchPhase Phase { get; init; }
}

// ─────────────────────────────────────────────────────────────
// 生入力イベント（プラットフォームから InputSystem へ渡す）
// ─────────────────────────────────────────────────────────────

/// <summary>入力イベント種別</summary>
public enum InputEventType
{
    KeyDown,
    KeyUp,
    MouseMove,
    MouseButtonDown,
    MouseButtonUp,
    MouseScroll,
    GamepadConnected,
    GamepadDisconnected,
    GamepadAxis,
    GamepadButton,
    TouchBegin,
    TouchMove,
    TouchEnd,
    TouchCancel,
}

/// <summary>生入力イベント（プラットフォーム → InputSystem）</summary>
public sealed class InputEvent
{
    public InputEventType Type { get; init; }

    // キーボード
    public KeyCode Key { get; init; }

    // マウス
    public float MouseX { get; init; }
    public float MouseY { get; init; }
    public MouseButton MouseButton { get; init; }
    public float ScrollDelta { get; init; }

    // ゲームパッド
    public int GamepadIndex { get; init; }
    public GamepadButton GamepadButton { get; init; }
    public float AxisValue { get; init; }

    // タッチ
    public int TouchId { get; init; }
    public float TouchX { get; init; }
    public float TouchY { get; init; }
    public float TouchPressure { get; init; }
}
