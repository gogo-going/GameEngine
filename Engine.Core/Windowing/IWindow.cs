namespace GameEngine.Core.Windowing;

/// <summary>
/// ウィンドウ抽象化インターフェース。
/// プラットフォーム固有のウィンドウ作成・イベント処理を隠蔽する。
/// </summary>
public interface IWindow
{
    /// <summary>ウィンドウタイトル</summary>
    string Title { get; set; }

    /// <summary>ウィンドウ幅（ピクセル）</summary>
    int Width { get; }

    /// <summary>ウィンドウ高さ（ピクセル）</summary>
    int Height { get; }

    /// <summary>ネイティブウィンドウハンドル（プラットフォーム依存）</summary>
    IntPtr NativeHandle { get; }

    /// <summary>ウィンドウが閉じられたかどうか</summary>
    bool IsClosed { get; }

    /// <summary>ウィンドウを作成</summary>
    void Create(string title, int width, int height, bool fullscreen = false);

    /// <summary>ウィンドウを表示</summary>
    void Show();

    /// <summary>ウィンドウを閉じる</summary>
    void Close();

    /// <summary>イベントをポーリング（1フレーム分）</summary>
    void PollEvents();

    /// <summary>ウィンドウサイズ変更通知</summary>
    event Action<int, int>? OnResized;

    /// <summary>ウィンドウ終了通知</summary>
    event Action? OnClosed;
}