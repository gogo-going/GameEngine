namespace GameEngine.Core.Windowing;

/// <summary>
/// ウィンドウファクトリ。プラットフォームに応じた IWindow 実装を生成する。
/// </summary>
public static class WindowFactory
{
    /// <summary>プラットフォーム固有のウィンドウを作成</summary>
    public static IWindow CreateWindow()
    {
#if WINDOWS
        return new Windows.Win32Window();
#elif ANDROID
        return new Android.AndroidWindow(); // 将来実装
#else
        throw new PlatformNotSupportedException("このプラットフォームはサポートされていません");
#endif
    }
}