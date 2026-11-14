namespace GameEngine.Core.Platform.Windows;

/// <summary>
/// Windows プラットフォーム実装。
/// Win32 API を使用してウィンドウ作成・イベント処理を行う。
/// </summary>
public class WindowsPlatform : IPlatform
{
    public string Name => "Windows";
    public IntPtr WindowHandle => _windowHandle;
    public int DisplayWidth => _width;
    public int DisplayHeight => _height;

    private IntPtr _windowHandle;
    private int _width;
    private int _height;
    private bool _running;

    public void Initialize()
    {
        // Win32 ウィンドウ作成はここで実装（WndProc, RegisterClass, CreateWindow など）
        // 現在はスタブとして幅・高さをデフォルト値で設定
        _width = 1280;
        _height = 720;
        _running = true;
    }

    public void PumpEvents()
    {
        // Win32 メッセージループ（GetMessage / TranslateMessage / DispatchMessage）をここで実装
    }

    public void Shutdown()
    {
        _running = false;
        // ウィンドウ破棄、リソース解放
    }
}