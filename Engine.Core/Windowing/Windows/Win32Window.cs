using System.Runtime.InteropServices;

namespace GameEngine.Core.Windowing.Windows;

/// <summary>
/// Windows (Win32) ウィンドウ実装。
/// Win32 API (WndProc, RegisterClass, CreateWindow など) を P/Invoke で呼び出す。
/// </summary>
public class Win32Window : IWindow
{
    // Win32 API 定数
    private const int WS_OVERLAPPEDWINDOW = 0x00CF0000;
    private const int WS_VISIBLE = 0x10000000;
    private const int WS_CLIPSIBLINGS = 0x04000000;
    private const int WS_CLIPCHILDREN = 0x02000000;
    private const int SW_SHOW = 5;
    private const int WM_CLOSE = 0x0010;
    private const int WM_DESTROY = 0x0002;
    private const int WM_SIZE = 0x0005;
    private const int CW_USEDEFAULT = 0x80000000;

    // Win32 API 関数インポート
    [DllImport("user32.dll", EntryPoint = "RegisterClassW", CharSet = CharSet.Unicode)]
    private static extern ushort RegisterClassW(ref WNDCLASSW lpWndClass);

    [DllImport("user32.dll", EntryPoint = "CreateWindowExW", CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateWindowExW(
        int dwExStyle,
        string lpClassName,
        string lpWindowName,
        int dwStyle,
        int x, int y, int nWidth, int nHeight,
        IntPtr hWndParent, IntPtr hMenu, IntPtr hInstance, IntPtr lpParam);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool UpdateWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool GetMessageW(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

    [DllImport("user32.dll")]
    private static extern bool TranslateMessage(ref MSG lpMsg);

    [DllImport("user32.dll")]
    private static extern int DispatchMessageW(ref MSG lpMsg);

    [DllImport("user32.dll")]
    private static extern bool DestroyWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern int GetClientRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetModuleHandleW(string? lpModuleName);

    // ウィンドウプロシージャのデリゲート
    private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WNDCLASSW
    {
        public uint style;
        public WndProcDelegate lpfnWndProc;
        public int cbClsExtra;
        public int cbWndExtra;
        public IntPtr hInstance;
        public IntPtr hIcon;
        public IntPtr hCursor;
        public IntPtr hbrBackground;
        public string lpszMenuName;
        public string lpszClassName;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MSG
    {
        public IntPtr hwnd;
        public uint message;
        public IntPtr wParam;
        public IntPtr lParam;
        public uint time;
        public int ptX;
        public int ptY;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    // インスタンス
    private IntPtr _hInstance;
    private IntPtr _hWnd;
    private string _className = "GameEngineWindowClass";
    private WndProcDelegate _wndProc;
    private bool _isClosed;

    public string Title { get; set; } = "GameEngine Window";
    public int Width { get; private set; }
    public int Height { get; private set; }
    public IntPtr NativeHandle => _hWnd;
    public bool IsClosed => _isClosed;

    public event Action<int, int>? OnResized;
    public event Action? OnClosed;

    public Win32Window()
    {
        _hInstance = GetModuleHandleW(null);
        _wndProc = WndProc;
    }

    public void Create(string title, int width, int height, bool fullscreen = false)
    {
        Title = title;
        Width = width;
        Height = height;

        var wc = new WNDCLASSW
        {
            style = 0,
            lpfnWndProc = _wndProc,
            cbClsExtra = 0,
            cbWndExtra = 0,
            hInstance = _hInstance,
            hIcon = IntPtr.Zero,
            hCursor = IntPtr.Zero,
            hbrBackground = IntPtr.Zero,
            lpszMenuName = null,
            lpszClassName = _className
        };

        if (RegisterClassW(ref wc) == 0)
            throw new InvalidOperationException("ウィンドウクラスの登録に失敗しました");

        int style = WS_OVERLAPPEDWINDOW | WS_VISIBLE | WS_CLIPSIBLINGS | WS_CLIPCHILDREN;
        if (fullscreen)
            style = WS_VISIBLE | WS_CLIPSIBLINGS | WS_CLIPCHILDREN;

        _hWnd = CreateWindowExW(
            0, _className, Title, style,
            CW_USEDEFAULT, CW_USEDEFAULT, Width, Height,
            IntPtr.Zero, IntPtr.Zero, _hInstance, IntPtr.Zero);

        if (_hWnd == IntPtr.Zero)
            throw new InvalidOperationException("ウィンドウの作成に失敗しました");

        ShowWindow(_hWnd, SW_SHOW);
        UpdateWindow(_hWnd);
    }

    public void Show()
    {
        if (_hWnd != IntPtr.Zero)
            ShowWindow(_hWnd, SW_SHOW);
    }

    public void Close()
    {
        _isClosed = true;
        if (_hWnd != IntPtr.Zero)
            DestroyWindow(_hWnd);
        OnClosed?.Invoke();
    }

    public void PollEvents()
    {
        // Win32 メッセージループ（PeekMessage ベースのノンブロッキングポーリング）
        // 実際には PeekMessageW を使用してノンブロッキングでメッセージを処理
        // ここではスタブとして実装
    }

    private IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        switch (msg)
        {
            case WM_SIZE:
                GetClientRect(hWnd, out var rect);
                Width = rect.Right - rect.Left;
                Height = rect.Bottom - rect.Top;
                OnResized?.Invoke(Width, Height);
                break;

            case WM_CLOSE:
                Close();
                break;

            case WM_DESTROY:
                _isClosed = true;
                OnClosed?.Invoke();
                break;
        }

        return DefWindowProc(hWnd, msg, wParam, lParam);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
}