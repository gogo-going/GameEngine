# Game Engine

WindowsとAndroidで動作する軽量3D/2Dゲームエンジン。

## 特徴
- **開発言語**: C# (.NET 8)
- **シェーダー**: Slang（NVIDIA製、OpenGL/GLSL不使用）
- **グラフィックAPI**: DirectX 12 (Windows), Vulkan (Android)
- **レンダリング**: Forward Rendering / Forward+ / Clustered Forward / Deferred（切り替え可能）
- **物理**: 軽量独自物理（BEPUphysics v2 統合予定）
- **対象ハードウェア**: AMD M780 オンボードGPU でも動作する軽量設計
- **対象プラットフォーム**: Windows, Android（拡張可能）

## プロジェクト構造

```
GameEngine/
├── Engine.Core/          # コアエンジン（グラフィック、物理、数学、リソース管理など）
├── Engine.Render2D/      # 2Dレンダリングサブシステム
├── Engine.Render3D/      # 3Dレンダリングサブシステム
├── Engine.Input/         # 入力システム
├── Engine.Audio/         # オーディオシステム
├── Engine.Editor/        # エディター（ImGuiベース）
├── Engine.Android/       # Android プラットフォーム実装
└── .opencode/AGENTS.md   # 開発タスクリスト
```

## ビルド手順

### 前提条件
- .NET 8 SDK
- Windows SDK（DirectX 12 開発用）
- Android SDK + NDK（Android ビルド用）
- Slang コンパイラ（シェーダーコンパイル用、オプション）

### Windows ビルド
```bash
dotnet build GameEngine.sln --configuration Debug
```

### Release ビルド（Native AOT）
```bash
dotnet publish Engine.Core/Engine.Core.csproj --configuration Release
```

### Android ビルド
```bash
dotnet build Engine.Android/Engine.Android.csproj --configuration Debug
```

## シェーダーコンパイル

Slang シェーダーを事前コンパイルするには、ビルドスクリプトを使用します：

```bash
pwsh build-shaders.ps1
```

## アーキテクチャ

エンジンはモジュラーなサブシステムに分割されており、各サブシステムはインターフェース経由で通信します：

- **IGraphicsDevice**: グラフィックデバイス抽象化（DirectX 12 / Vulkan）
- **IRenderPipeline**: レンダリングパイプライン抽象化（Forward / Forward+ / Clustered Forward / Deferred）
- **IPhysicsSystem**: 物理システム抽象化（独自軽量物理 / BEPUphysics v2）
- **IResourceManager**: リソース管理（シェーダー、テクスチャ、メッシュ）
- **IWindow**: ウィンドウ抽象化（Win32 / Android NativeActivity）

## ライセンス

MIT License