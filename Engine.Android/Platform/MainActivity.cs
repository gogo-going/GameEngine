using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.App;
using GameEngine.Core.Graphics;

namespace GameEngine.Android.Platform;

/// <summary>
/// Android メインアクティビティ。
/// ゲームエンジンのエントリーポイントとして機能し、
/// Vulkan コンテキストのための SurfaceView を管理する。
/// </summary>
[Activity(
    Label = "@string/app_name",
    Theme = "@style/AppTheme",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden,
    ScreenOrientation = ScreenOrientation.SensorLandscape)]
public class MainActivity : AppCompatActivity
{
    private GameView? _gameView;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // フルスクリーン設定
        Window.AddFlags(WindowManagerFlags.Fullscreen);
        Window.ClearFlags(WindowManagerFlags.ForceNotFullscreen);

        // ゲームビュー（SurfaceView）を作成
        _gameView = new GameView(this);
        SetContentView(_gameView);
    }

    protected override void OnResume()
    {
        base.OnResume();
        _gameView?.OnResume();
    }

    protected override void OnPause()
    {
        base.OnPause();
        _gameView?.OnPause();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        _gameView?.Dispose();
    }

    public override void OnBackPressed()
    {
        // バックキーでアプリ終了
        base.OnBackPressed();
        FinishAffinity();
    }
}

/// <summary>
/// ゲームビュー（SurfaceView）。
/// Vulkan または OpenGL ES の描画サーフェスを提供する。
/// </summary>
public class GameView : SurfaceView, ISurfaceHolderCallback, IRunnable
{
    private readonly Context _context;
    private Thread? _renderThread;
    private bool _running;
    private SurfaceHolder? _holder;

    public GameView(Context context) : base(context)
    {
        _context = context;
        _holder = Holder;
        _holder.AddCallback(this);
        SetFocusable(true);
        SetFocusableInTouchMode(true);
    }

    public void SurfaceCreated(ISurfaceHolder holder)
    {
        // Android ネイティブウィンドウ（ANativeWindow）ハンドルを取得
        // Xamarin.Android では Surface から直接 ANativeWindow を取得するには JNI 呼び出しが必要だが、
        // ここでは簡略化のため IntPtr.Zero を渡し、実際の Vulkan 初期化はプラットフォーム固有コードで行う
        IntPtr nativeWindow = IntPtr.Zero;

        // 幅・高さを取得
        var width = Width > 0 ? Width : 1280;
        var height = Height > 0 ? Height : 720;

        // エンジンを初期化（Vulkan コンテキスト作成）
        EngineAndroid.Instance.Initialize(Context, nativeWindow, width, height);

        _running = true;
        _renderThread = new Thread(this)
        {
            Name = "GameRenderThread",
            IsBackground = true
        };
        _renderThread.Start();
    }

    public void SurfaceChanged(ISurfaceHolder holder, [GeneratedEnum] Format format, int width, int height)
    {
        // ビューポートサイズ変更をエンジンに通知
        EngineAndroid.Instance?.OnSurfaceChanged(width, height);
    }

    public void SurfaceDestroyed(ISurfaceHolder holder)
    {
        _running = false;
        _renderThread?.Join(1000);
        _renderThread = null;
    }

    public void Run()
    {
        while (_running)
        {
            if (_holder?.Surface.IsValid == true)
            {
                // エンジンのフレーム更新・描画
                EngineAndroid.Instance?.OnUpdate();
                EngineAndroid.Instance?.OnRender();

                // サーフェスにコミット
                var canvas = _holder.LockCanvas();
                if (canvas != null)
                {
                    try
                    {
                        _holder.UnlockCanvasAndPost(canvas);
                    }
                    catch { }
                }
            }

            // 簡易フレーム制限（60fps目標）
            Thread.Sleep(16);
        }
    }

    public void OnResume()
    {
        _running = true;
    }

    public void OnPause()
    {
        _running = false;
    }

    public void Dispose()
    {
        _running = false;
        _renderThread?.Join(1000);
        _renderThread = null;
        _holder?.RemoveCallback(this);
    }
}

/// <summary>
/// Android プラットフォーム上のエンジンエントリーポイント。
/// ゲームエンジンの初期化・更新・描画を管理するシングルトン。
/// </summary>
public sealed class EngineAndroid
{
    private static readonly Lazy<EngineAndroid> _instance = new(() => new EngineAndroid());
    public static EngineAndroid Instance => _instance.Value;

    private bool _initialized;
    private IGraphicsDevice? _graphicsDevice;
    private int _width;
    private int _height;

    private EngineAndroid() { }

    /// <summary>
    /// Vulkan コンテキストを初期化し、エンジンを起動する。
    /// Android SurfaceView から Vulkan Surface を作成し、
    /// Engine.Core の VulkanDevice を使用してグラフィックデバイスを構築する。
    /// </summary>
    public void Initialize(Context context, IntPtr nativeWindow, int width, int height)
    {
        if (_initialized) return;

        _width = width;
        _height = height;

        // Vulkan デバイスを作成（Engine.Core の抽象化レイヤー）
        _graphicsDevice = GraphicsDeviceFactory.CreateDevice(GraphicsApi.Vulkan);

        // Android ネイティブウィンドウ（ANativeWindow）から Vulkan コンテキストを初期化
        // 実際には VK_ANDROID_surface 拡張を使用して VkSurfaceKHR を作成し、
        // VulkanDevice.Initialize にネイティブウィンドウハンドルを渡す
        _graphicsDevice.Initialize(nativeWindow, width, height);

        _initialized = true;
    }

    public void OnSurfaceChanged(int width, int height)
    {
        _width = width;
        _height = height;
        _graphicsDevice?.Resize(width, height);
    }

    public void OnUpdate()
    {
        // ゲームロジック更新（入力処理、物理更新、アニメーションなど）
    }

    public void OnRender()
    {
        if (!_initialized || _graphicsDevice == null) return;

        // フレーム描画
        var commandBuffer = _graphicsDevice.BeginCommandBuffer();
        // レンダーパス開始、パイプラインバインド、ドローコール発行など
        _graphicsDevice.Submit(commandBuffer);
        _graphicsDevice.Present();
    }

    public IGraphicsDevice? GraphicsDevice => _graphicsDevice;
}