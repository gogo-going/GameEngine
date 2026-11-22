namespace GameEngine.Input;

/// <summary>
/// プラットフォーム共通入力システム実装。
/// キーボード・マウス・ゲームパッド・タッチを一元管理する。
///
/// 使い方:
///   1. ゲームループの先頭で BeginFrame() を呼ぶ
///   2. プラットフォームのイベントを ProcessEvent() で流し込む
///   3. IsKeyDown / IsMouseButtonPressed などで状態を参照する
/// </summary>
public sealed class InputSystem : IInputSystem
{
    // ─── キーボード ───────────────────────────────────────────
    private readonly HashSet<KeyCode> _keyCurrent  = new();
    private readonly HashSet<KeyCode> _keyPrevious = new();

    // ─── マウス ───────────────────────────────────────────────
    private MousePosition _mousePosition;
    private MousePosition _mousePrevPosition;
    private float         _mouseScrollDelta;
    private readonly bool[] _mouseCurrent  = new bool[5];
    private readonly bool[] _mousePrevious = new bool[5];

    // ─── ゲームパッド ─────────────────────────────────────────
    private const int MaxGamepads = 4;
    private readonly GamepadState[] _gamepads = new GamepadState[MaxGamepads];

    // ─── タッチ ───────────────────────────────────────────────
    private readonly Dictionary<int, TouchPoint> _touchPoints = new();

    // ─── IInputSystem ─────────────────────────────────────────

    public MousePosition MousePosition    => _mousePosition;
    public MousePosition MouseDelta       => _mousePosition - _mousePrevPosition;
    public float         MouseScrollDelta => _mouseScrollDelta;
    public int           GamepadCount     => _gamepads.Count(g => g.IsConnected);

    public IReadOnlyList<TouchPoint> TouchPoints
        => (IReadOnlyList<TouchPoint>)_touchPoints.Values.ToList().AsReadOnly();

    // ─── キーボード ───────────────────────────────────────────

    public bool IsKeyDown(KeyCode key)      => _keyCurrent.Contains(key);
    public bool IsKeyPressed(KeyCode key)   => _keyCurrent.Contains(key) && !_keyPrevious.Contains(key);
    public bool IsKeyReleased(KeyCode key)  => !_keyCurrent.Contains(key) && _keyPrevious.Contains(key);

    // ─── マウス ───────────────────────────────────────────────

    public bool IsMouseButtonDown(MouseButton b)     => _mouseCurrent[(int)b];
    public bool IsMouseButtonPressed(MouseButton b)  => _mouseCurrent[(int)b] && !_mousePrevious[(int)b];
    public bool IsMouseButtonReleased(MouseButton b) => !_mouseCurrent[(int)b] && _mousePrevious[(int)b];

    // ─── ゲームパッド ─────────────────────────────────────────

    public GamepadState GetGamepadState(int index = 0)
        => (uint)index < MaxGamepads ? _gamepads[index] : default;

    // ─── フレーム管理 ─────────────────────────────────────────

    /// <summary>
    /// フレーム開始時に呼ぶ。現フレームの状態を「前フレーム」にコピーし、
    /// エッジ検出（Pressed / Released）を有効にする。
    /// </summary>
    public void BeginFrame()
    {
        // キーボード
        _keyPrevious.Clear();
        foreach (var k in _keyCurrent)
            _keyPrevious.Add(k);

        // マウス
        _mousePrevPosition = _mousePosition;
        _mouseScrollDelta  = 0f;
        Array.Copy(_mouseCurrent, _mousePrevious, _mouseCurrent.Length);

        // タッチ: Ended / Cancelled を除去
        var toRemove = _touchPoints
            .Where(kv => kv.Value.Phase is TouchPhase.Ended or TouchPhase.Cancelled)
            .Select(kv => kv.Key)
            .ToList();
        foreach (var id in toRemove)
            _touchPoints.Remove(id);

        // Moved → Stationary に遷移
        var ids = _touchPoints.Keys.ToList();
        foreach (var id in ids)
        {
            var tp = _touchPoints[id];
            if (tp.Phase == TouchPhase.Moved)
                _touchPoints[id] = tp with { Phase = TouchPhase.Stationary, DeltaX = 0, DeltaY = 0 };
        }
    }

    /// <summary>プラットフォームから生のイベントを受け取り状態に反映する</summary>
    public void ProcessEvent(InputEvent ev)
    {
        switch (ev.Type)
        {
            case InputEventType.KeyDown:
                _keyCurrent.Add(ev.Key);
                break;

            case InputEventType.KeyUp:
                _keyCurrent.Remove(ev.Key);
                break;

            case InputEventType.MouseMove:
                _mousePosition = new MousePosition(ev.MouseX, ev.MouseY);
                break;

            case InputEventType.MouseButtonDown:
                _mouseCurrent[(int)ev.MouseButton] = true;
                break;

            case InputEventType.MouseButtonUp:
                _mouseCurrent[(int)ev.MouseButton] = false;
                break;

            case InputEventType.MouseScroll:
                _mouseScrollDelta += ev.ScrollDelta;
                break;

            case InputEventType.GamepadConnected:
                if ((uint)ev.GamepadIndex < MaxGamepads)
                    _gamepads[ev.GamepadIndex] = _gamepads[ev.GamepadIndex] with { IsConnected = true };
                break;

            case InputEventType.GamepadDisconnected:
                if ((uint)ev.GamepadIndex < MaxGamepads)
                    _gamepads[ev.GamepadIndex] = default;
                break;

            case InputEventType.GamepadButton:
                UpdateGamepadButton(ev.GamepadIndex, ev.GamepadButton, pressed: true);
                break;

            case InputEventType.GamepadAxis:
                UpdateGamepadAxis(ev.GamepadIndex, ev.GamepadButton, ev.AxisValue);
                break;

            case InputEventType.TouchBegin:
                _touchPoints[ev.TouchId] = new TouchPoint
                {
                    Id       = ev.TouchId,
                    X        = ev.TouchX,
                    Y        = ev.TouchY,
                    Pressure = ev.TouchPressure,
                    Phase    = TouchPhase.Began,
                };
                break;

            case InputEventType.TouchMove:
                if (_touchPoints.TryGetValue(ev.TouchId, out var prev))
                {
                    _touchPoints[ev.TouchId] = prev with
                    {
                        DeltaX   = ev.TouchX - prev.X,
                        DeltaY   = ev.TouchY - prev.Y,
                        X        = ev.TouchX,
                        Y        = ev.TouchY,
                        Pressure = ev.TouchPressure,
                        Phase    = TouchPhase.Moved,
                    };
                }
                break;

            case InputEventType.TouchEnd:
                if (_touchPoints.TryGetValue(ev.TouchId, out var ended))
                    _touchPoints[ev.TouchId] = ended with { Phase = TouchPhase.Ended };
                break;

            case InputEventType.TouchCancel:
                if (_touchPoints.TryGetValue(ev.TouchId, out var cancelled))
                    _touchPoints[ev.TouchId] = cancelled with { Phase = TouchPhase.Cancelled };
                break;
        }
    }

    // ─── ゲームパッド内部更新 ─────────────────────────────────

    private void UpdateGamepadButton(int index, GamepadButton button, bool pressed)
    {
        if ((uint)index >= MaxGamepads) return;
        var state = _gamepads[index];
        var newButtons = pressed
            ? state.Buttons | button
            : state.Buttons & ~button;
        _gamepads[index] = state with { Buttons = newButtons };
    }

    /// <summary>
    /// ゲームパッド軸更新。
    /// ev.GamepadButton を軸の識別子として使用する（左スティック X: LeftThumb など）。
    /// </summary>
    private void UpdateGamepadAxis(int index, GamepadButton axisId, float value)
    {
        if ((uint)index >= MaxGamepads) return;
        var s = _gamepads[index];
        _gamepads[index] = axisId switch
        {
            GamepadButton.LeftThumb  => s with { LeftStickX  = value },
            GamepadButton.RightThumb => s with { RightStickX = value },
            GamepadButton.LeftBumper => s with { LeftTrigger  = value },
            GamepadButton.RightBumper => s with { RightTrigger = value },
            _ => s,
        };
    }
}
