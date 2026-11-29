# API リファレンス

## Core

### IGraphicsDevice
グラフィックデバイス抽象化インターフェース。
- `GraphicsApi Api` - グラフィックAPIの種類
- `ISwapChain SwapChain` - スワップチェーン
- `ICommandBuffer BeginCommandBuffer()` - コマンドバッファ開始
- `void Submit(ICommandBuffer)` - コマンドバッファ提出
- `void Present()` - フレーム提示
- `ITexture CreateTexture(TextureDescription)` - テクスチャ作成
- `IBuffer CreateBuffer(BufferDescription)` - バッファ作成
- `IShader CreateShader(byte[], ShaderStage)` - シェーダー作成
- `void Initialize(IntPtr, int, int)` - 初期化
- `void Resize(int, int)` - サイズ変更

### IRenderPipeline
レンダリングパイプライン抽象化インターフェース。
- `RenderPipelineType PipelineType` - パイプラインタイプ
- `void Initialize(IGraphicsDevice, int, int)` - 初期化
- `void RenderFrame(Scene, Camera)` - フレーム描画
- `void Resize(int, int)` - サイズ変更

### RenderPipelineType
- `Forward` - 基本フォワードレンダリング
- `ForwardPlus` - Tiled Forward（M780 デフォルト推奨）
- `ClusteredForward` - 3Dクラスターカリング
- `Deferred` - デファードレンダリング（上位GPU向け）

### IPhysicsSystem
物理システム抽象化インターフェース。
- `void Initialize()` - 初期化
- `void Step(float deltaTime)` - 物理ステップ
- `IRigidBody CreateRigidBody(RigidBodyDescription)` - リジッドボディ作成
- `ICollider CreateCollider(ColliderDescription)` - コライダー作成
- `bool Raycast(Vector3, Vector3, float, out RaycastHit)` - レイキャスト
- `Action<IDebugDrawer>? OnDebugDraw` - デバッグ描画コールバック

### IWindow
ウィンドウ抽象化インターフェース。
- `string Title` - ウィンドウタイトル
- `int Width, int Height` - ウィンドウサイズ
- `IntPtr NativeHandle` - ネイティブハンドル
- `bool IsClosed` - 閉じられたか
- `void Create(string, int, int, bool)` - 作成
- `void Show()` - 表示
- `void Close()` - 閉じる
- `void PollEvents()` - イベントポーリング

### IResourceManager
リソース管理インターフェース。
- `IShader LoadShader(string, ShaderStage)` - シェーダー読み込み
- `ITexture LoadTexture(string)` - テクスチャ読み込み
- `IMesh LoadMesh(string)` - メッシュ読み込み
- `T? Get<T>(string)` - キャッシュから取得

## Shaders

### ISlangCompiler
Slang コンパイラ抽象化インターフェース。
- `bool IsAvailable` - コンパイラ利用可能か
- `SlangCompileResult Compile(string, SlangTarget, string, string)` - コンパイル

### SlangCompiler
Slang コンパイラ実装クラス。slangc コマンドラインツールをラップ。

### SlangShader
Slang で事前コンパイル済みシェーダーバイナリのランタイムラッパー。

### ConstantBuffer<T>
ジェネリックコンスタントバッファクラス。シェーダー変数を GPU に転送。

### SlangShaderErrorChecker
Slang シェーダーコンパイルエラーのチェックとデバッグ出力クラス。

## Math

### Vector3, Vector4, Matrix4x4, Quaternion
軽量数学ライブラリ。System.Numerics に依存しない独自実装。

### MathHelper
Clamp, Lerp, Slerp, ラジアン変換などのユーティリティ。

## Physics

### SimplePhysicsSystem
軽量物理システム実装。AABB/円衝突判定、レイキャスト、キャラクターコントローラー。

### SpatialHashGrid
空間ハッシュグリッド。広相衝突判定の高速化。

### PhysicsDebugDrawer
物理デバッグ描画クラス。コライダーの可視化。

## Rendering

### Scene, RenderObject, Camera, Light, IMaterial
レンダリングシーンの基本要素。

### ForwardPlusPipeline, ClusteredForwardPipeline, DeferredPipeline
レンダリングパイプライン実装クラス。

## Resources

### ResourceManager
リソース管理実装クラス。キャッシュ機能付き。

### TextureLoader
PNG/JPG テクスチャローダー（SixLabors.ImageSharp 使用）。

### ObjParser
Wavefront .obj ファイルパーサー。

## Editor

### SceneEditorWindow
ImGui ベースシーンエディターウィンドウ。

### MaterialEditorWindow
マテリアルエディターウィンドウ。

### AssetImporter
ドラッグ＆ドロップアセットインポーター。

## Settings

### GraphicsSettings
グラフィック設定クラス。品質レベル（Low/Medium/High）管理。

## Memory

### MemoryManager
メモリ管理クラス。テクスチャサイズ制限、メモリ使用量監視。

## Game Loop

### GameLoopManager
ゲームループ制御クラス。実行状態管理、デルタタイム計算、フレームレート制限。

## Prefabs

### Prefab, PrefabData, PrefabManager
プレハブシステム。ゲームオブジェクトテンプレートの登録・インスタンス化。