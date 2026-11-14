namespace GameEngine.Core.Platform;

/// <summary>
/// プラットフォーム抽象化インターフェース。
/// Windows/Android などのプラットフォーム固有処理を隠蔽する。
/// </summary>
public interface IPlatform
{
    /// <summary>プラットフォーム名（"Windows" / "Android" など）</summary>
    string Name { get; }

    /// <summary>ウィンドウハンドル（プラットフォーム依存のネイティブポインタ）</summary>
    IntPtr WindowHandle { get; }

    /// <summary>ディスプレイ幅（ピクセル）</summary>
    int DisplayWidth { get; }

    /// <summary>ディスプレイ高さ（ピクセル）</summary>
    int DisplayHeight { get; }

    /// <summary>初期化</summary>
    void Initialize();

    /// <summary>イベントループのポーリング（1フレーム分）</summary>
    void PumpEvents();

    /// <summary>終了処理</summary>
    void Shutdown();
}