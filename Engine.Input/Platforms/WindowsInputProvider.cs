namespace GameEngine.Input.Platforms;

/// <summary>
/// Windows Win32 入力プロバイダー。
/// Win32 WM_KEYDOWN / WM_MOUSEMOVE / WM_LBUTTONDOWN などを
/// InputEvent に変換して InputSystem へ流し込む。
///
/// 使い方:
///   var provider = new WindowsInputProvider(inputSystem);
///   // WndProc 内で:
///   provider.HandleMessage(hwnd, msg, wParam, lParam);
/// </summary>
public sealed class WindowsInputProvider
{
    private readonly IInputSystem _input;

    // Win32 メッセージ定数
    private const uint WM_KEYDOWN        = 0x0100;
    private const uint WM_KEYUP          = 0x0101;
    private const uint WM_SYSKEYDOWN     = 0x0104;
    private const uint WM_SYSKEYUP       = 0x0105;
    private const uint WM_MOUSEMOVE      = 0x0200;
    private const uint WM_LBUTTONDOWN    = 0x0201;
    private const uint WM_LBUTTONUP      = 0x0202;
    private const uint WM_RBUTTONDOWN    = 0x0204;
    private const uint WM_RBUTTONUP      = 0x0205;
    private const uint WM_MBUTTONDOWN    = 0x0207;
    private const uint WM_MBUTTONUP      = 0x0208;
    private const uint WM_MOUSEWHEEL     = 0x020A;
    private const uint WM_XBUTTONDOWN    = 0x020B;
    private const uint WM_XBUTTONUP      = 0x020C;
    private const int  WHEEL_DELTA       = 120;

    public WindowsInputProvider(IInputSystem input)
    {
        _input = input;
    }

    /// <summary>
    /// WndProc から呼び出す。メッセージを InputEvent に変換して ProcessEvent に渡す。
    /// 戻り値が true の場合はメッセージを処理済みとしてよい。
    /// </summary>
    public bool HandleMessage(IntPtr hwnd, uint msg, nint wParam, nint lParam)
    {
        switch (msg)
        {
            case WM_KEYDOWN:
            case WM_SYSKEYDOWN:
                _input.ProcessEvent(new InputEvent
                {
                    Type = InputEventType.KeyDown,
                    Key  = VirtualKeyToKeyCode((int)wParam),
                });
                return true;

            case WM_KEYUP:
            case WM_SYSKEYUP:
                _input.ProcessEvent(new InputEvent
                {
                    Type = InputEventType.KeyUp,
                    Key  = VirtualKeyToKeyCode((int)wParam),
                });
                return true;

            case WM_MOUSEMOVE:
                _input.ProcessEvent(new InputEvent
                {
                    Type   = InputEventType.MouseMove,
                    MouseX = LoWord(lParam),
                    MouseY = HiWord(lParam),
                });
                return true;

            case WM_LBUTTONDOWN:
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonDown, MouseButton = MouseButton.Left });
                return true;
            case WM_LBUTTONUP:
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonUp, MouseButton = MouseButton.Left });
                return true;

            case WM_RBUTTONDOWN:
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonDown, MouseButton = MouseButton.Right });
                return true;
            case WM_RBUTTONUP:
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonUp, MouseButton = MouseButton.Right });
                return true;

            case WM_MBUTTONDOWN:
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonDown, MouseButton = MouseButton.Middle });
                return true;
            case WM_MBUTTONUP:
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonUp, MouseButton = MouseButton.Middle });
                return true;

            case WM_XBUTTONDOWN:
            {
                var button = HiWord(wParam) == 1 ? MouseButton.X1 : MouseButton.X2;
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonDown, MouseButton = button });
                return true;
            }
            case WM_XBUTTONUP:
            {
                var button = HiWord(wParam) == 1 ? MouseButton.X1 : MouseButton.X2;
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseButtonUp, MouseButton = button });
                return true;
            }

            case WM_MOUSEWHEEL:
            {
                // wParam 上位 16bit に WHEEL_DELTA の倍数が入る
                var delta = (short)HiWord(wParam) / (float)WHEEL_DELTA;
                _input.ProcessEvent(new InputEvent { Type = InputEventType.MouseScroll, ScrollDelta = delta });
                return true;
            }
        }

        return false;
    }

    // ─── Win32 仮想キーコード → KeyCode 変換 ─────────────────

    private static KeyCode VirtualKeyToKeyCode(int vk)
    {
        // 英字 A–Z (VK: 0x41–0x5A = 65–90)
        if (vk >= 0x41 && vk <= 0x5A)
            return (KeyCode)vk;

        // 数字 0–9 (VK: 0x30–0x39 = 48–57)
        if (vk >= 0x30 && vk <= 0x39)
            return (KeyCode)vk;

        // ファンクションキー F1–F12 (VK: 0x70–0x7B = 112–123)
        if (vk >= 0x70 && vk <= 0x7B)
            return (KeyCode)vk;

        return vk switch
        {
            0x20 => KeyCode.Space,
            0x0D => KeyCode.Enter,
            0x1B => KeyCode.Escape,
            0x09 => KeyCode.Tab,
            0x08 => KeyCode.Backspace,
            0x2E => KeyCode.Delete,
            0x2D => KeyCode.Insert,
            0x24 => KeyCode.Home,
            0x23 => KeyCode.End,
            0x21 => KeyCode.PageUp,
            0x22 => KeyCode.PageDown,
            0x25 => KeyCode.Left,
            0x26 => KeyCode.Up,
            0x27 => KeyCode.Right,
            0x28 => KeyCode.Down,
            0xA0 => KeyCode.LeftShift,
            0xA1 => KeyCode.RightShift,
            0xA2 => KeyCode.LeftCtrl,
            0xA3 => KeyCode.RightCtrl,
            0xA4 => KeyCode.LeftAlt,
            0xA5 => KeyCode.RightAlt,
            0x5B => KeyCode.LeftSuper,
            0x5C => KeyCode.RightSuper,
            _    => KeyCode.Unknown,
        };
    }

    // ─── lParam / wParam ヘルパー ─────────────────────────────

    private static int LoWord(nint value) => (int)(value & 0xFFFF);
    private static int HiWord(nint value) => (int)((value >> 16) & 0xFFFF);
}
