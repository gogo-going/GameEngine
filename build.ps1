# build.ps1
# Game Engine ビルドスクリプト
# Windows (.NET 8) および Android ビルドをサポート

param(
    [Parameter(Mandatory = $false)]
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug",

    [Parameter(Mandatory = $false)]
    [switch]$Clean,

    [Parameter(Mandatory = $false)]
    [switch]$Restore,

    [Parameter(Mandatory = $false)]
    [switch]$Aot,          # Native AOT リリースビルド（Engine.Core のみ）

    [Parameter(Mandatory = $false)]
    [switch]$Android,      # Android ビルド

    [Parameter(Mandatory = $false)]
    [switch]$Shaders,      # シェーダー事前コンパイル

    [Parameter(Mandatory = $false)]
    [switch]$Test,         # テスト実行

    [Parameter(Mandatory = $false)]
    [switch]$All           # すべて実行（Restore → Clean → Build → Shaders → Test）
)

$ErrorActionPreference = "Stop"

$SolutionPath = Join-Path $PSScriptRoot "GameEngine.sln"
$EngineCoreProject = Join-Path $PSScriptRoot "Engine.Core\Engine.Core.csproj"
$EngineAndroidProject = Join-Path $PSScriptRoot "Engine.Android\Engine.Android.csproj"
$ShaderBuildScript = Join-Path $PSScriptRoot "build-shaders.ps1"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host " Game Engine Build Script" -ForegroundColor Cyan
Write-Host " Configuration: $Configuration" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# 全フラグが指定されていない場合はヘルプを表示
if (-not ($Clean -or $Restore -or $Aot -or $Android -or $Shaders -or $Test -or $All)) {
    Write-Host @"

使用方法:
  .\build.ps1                          # ヘルプ表示
  .\build.ps1 -All                     # すべて実行（推奨）
  .\build.ps1 -Restore -Build -Test    # 個別に指定
  .\build.ps1 -Configuration Release -Aot   # リリース（Native AOT）
  .\build.ps1 -Android                 # Android ビルド
  .\build.ps1 -Shaders                 # シェーダー事前コンパイル

オプション:
  -Clean       ビルド前クリーン
  -Restore     NuGet パッケージ復元
  -Aot         Native AOT リリースビルド（Engine.Core）
  -Android     Android プロジェクトビルド
  -Shaders     シェーダー事前コンパイル（build-shaders.ps1）
  -Test        テスト実行
  -All         すべて実行
  -Configuration  ビルド構成（Debug / Release）

"@ -ForegroundColor Yellow
    exit 0
}

# All フラグが指定された場合はすべて有効にする
if ($All) {
    $Restore = $true
    $Clean = $true
    $Shaders = $true
    $Test = $true

    if ($Configuration -eq "Release") {
        $Aot = $true
    } else {
        # Debug の場合は通常ビルド
    }
}

# 1. NuGet パッケージ復元
if ($Restore) {
    Write-Host "`n[1/6] NuGet パッケージ復元..." -ForegroundColor Green
    dotnet restore $SolutionPath
    if ($LASTEXITCODE -ne 0) { Write-Host "エラー: パッケージ復元に失敗しました" -ForegroundColor Red; exit 1 }
    Write-Host "完了" -ForegroundColor Green
}

# 2. クリーン
if ($Clean) {
    Write-Host "`n[2/6] ビルド出力クリーン..." -ForegroundColor Green
    dotnet clean $SolutionPath --configuration $Configuration
    if ($LASTEXITCODE -ne 0) { Write-Host "警告: クリーン中にエラーが発生しました（無視して継続）" -ForegroundColor Yellow }
    Write-Host "完了" -ForegroundColor Green
}

# 3. ソリューションビルド
Write-Host "`n[3/6] ソリューションビルド ($Configuration)..." -ForegroundColor Green
dotnet build $SolutionPath --configuration $Configuration --no-restore
if ($LASTEXITCODE -ne 0) { Write-Host "エラー: ビルドに失敗しました" -ForegroundColor Red; exit 1 }
Write-Host "完了" -ForegroundColor Green

# 4. Native AOT リリースビルド（Engine.Core のみ）
if ($Aot) {
    Write-Host "`n[4/6] Native AOT リリースビルド (Engine.Core)..." -ForegroundColor Green
    dotnet publish $EngineCoreProject --configuration Release --no-restore
    if ($LASTEXITCODE -ne 0) { Write-Host "エラー: Native AOT ビルドに失敗しました" -ForegroundColor Red; exit 1 }
    Write-Host "完了" -ForegroundColor Green
}

# 5. Android ビルド
if ($Android) {
    Write-Host "`n[5/6] Android ビルド..." -ForegroundColor Green
    dotnet build $EngineAndroidProject --configuration $Configuration --no-restore
    if ($LASTEXITCODE -ne 0) { Write-Host "エラー: Android ビルドに失敗しました" -ForegroundColor Red; exit 1 }
    Write-Host "完了" -ForegroundColor Green
}

# 6. シェーダー事前コンパイル
if ($Shaders) {
    Write-Host "`n[6/6] シェーダー事前コンパイル..." -ForegroundColor Green
    if (Test-Path $ShaderBuildScript) {
        & $ShaderBuildScript -Force
        if ($LASTEXITCODE -ne 0) { Write-Host "警告: シェーダーコンパイルに失敗しました（継続）" -ForegroundColor Yellow }
    } else {
        Write-Warning "build-shaders.ps1 が見つかりません。スキップします。"
    }
    Write-Host "完了" -ForegroundColor Green
}

# テスト実行
if ($Test) {
    Write-Host "`n[7/7] テスト実行..." -ForegroundColor Green
    dotnet test $SolutionPath --configuration $Configuration --no-restore --verbosity normal
    if ($LASTEXITCODE -ne 0) { Write-Host "エラー: テストに失敗しました" -ForegroundColor Red; exit 1 }
    Write-Host "完了" -ForegroundColor Green
}

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host " ビルド完了!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan