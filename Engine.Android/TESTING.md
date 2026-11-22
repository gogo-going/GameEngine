# Android テスト手順

## 概要
GameEngine.Android プロジェクトの実機・エミュレータでのテスト手順を記載する。

## 前提条件
- Android SDK がインストールされていること
- Android NDK がインストールされていること（Vulkan 開発用）
- Java JDK 11 以上がインストールされていること
- .NET 8 SDK に Android ワークロードがインストールされていること

## エミュレータでのテスト

### 1. エミュレータの作成
```bash
# Android エミュレータのデバイス定義を作成
avdmanager create avd -n game_engine_test -k "system-images;android-31;google_apis_playstore;x86_64" -d "pixel_4"

# エミュレータを起動
emulator -avd game_engine_test -gpu host -verbose
```

### 2. アプリのビルドとインストール
```bash
# プロジェクトのルートディレクトリで実行
cd Engine.Android

# デバッグビルド
dotnet build -c Debug -f net8.0-android

# APK のインストール（エミュレータ接続後）
adb install bin/Debug/net8.0-android/com.gameengine.android-Signed.apk
```

### 3. 実行と確認
- アプリが起動し、黒い画面（クリアカラー）が表示されることを確認
- Vulkan 初期化エラーがログに出力されていないことを確認
- `adb logcat` でログを監視

```bash
adb logcat -s GameEngine:* AndroidRuntime:* -e "ERROR"
```

## 実機でのテスト

### 1. 開発者オプションの有効化
- 端末の「設定」→「端末情報」→「ビルド番号」を7回タップ
- 「設定」→「システム」→「開発者オプション」→「USBデバッグ」を有効化

### 2. USB 接続とデバッグ
```bash
# デバイスが認識されているか確認
adb devices

# APK のインストール
adb install bin/Debug/net8.0-android/com.gameengine.android-Signed.apk
```

### 3. パフォーマンス確認
- AMD M780 相当のオンボードGPU搭載 Android デバイスでの動作確認
- 60fps 維持の確認（2Dスプライト描画）
- メモリ使用量の確認

## トラブルシューティング

### Vulkan 初期化エラー
- デバイスが Vulkan 1.1 以上に対応しているか確認
- `adb logcat` で Vulkan 関連エラーを確認

### ビルドエラー
- Android SDK の API レベルがプロジェクト設定と一致しているか確認
- .NET Android ワークロードがインストールされているか確認 (`dotnet workload list`)

## 成功基準
- [ ] エミュレータでアプリが起動する
- [ ] 実機でアプリが起動する
- [ ] Vulkan 初期化エラーが出力されない
- [ ] 2Dスプライトが描画される
- [ ] 60fps 程度のフレームレートが維持される