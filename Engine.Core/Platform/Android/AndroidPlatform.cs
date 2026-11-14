namespace GameEngine.Core.Platform.Android;

/// <summary>
/// Android プラットフォーム実装。
/// NativeActivity または .NET MAUI を使用してウィンドウ作成・イベント処理を行う。
/// </summary>
public class AndroidPlatform : IPlatform
{
    public string Name => "Android";
    public IntPtr WindowHandle => _windowHandle;
    public int DisplayWidth => _width;
    public int DisplayHeight => _height;

    private IntPtr _windowHandle;
    private int _width;
    private int _height;

    public void Initialize()
    {
        // Android NativeActivity / SurfaceView の初期化
        // ANativeWindow からウィンドウハンドルを取得
        _width = 1280;
        _height = 720;
    }

    public void PumpEvents()
    {
        // Android イベントキュー（ALooper / AInputQueue）のポーリング
    }

    public void Shutdown()
    {
        // Surface の破棄、リソース解放
    }
}