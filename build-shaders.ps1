# build-shaders.ps1
# Slang シェーダーの事前コンパイルスクリプト
# .slang ファイルを HLSL (DirectX 12 用) と SPIR-V (Vulkan 用) にコンパイルし、
# Engine.Core/Shaders/Compiled/ に出力する。

param(
    [string]$SlangcPath = "slangc",
    [string]$ShaderDir = "Engine.Core\Shaders",
    [string]$OutputDir = "Engine.Core\Shaders\Compiled",
    [switch]$Force
)

$ErrorActionPreference = "Stop"

Write-Host "=== Slang Shader Build ===" -ForegroundColor Cyan

# Slang コンパイラの存在確認
try {
    $version = & $SlangcPath --version 2>$null
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "slangc が見つかりません。モックバイナリ生成モードで続行します。"
        $SlangcAvailable = $false
    } else {
        Write-Host "Slang Compiler: $version" -ForegroundColor Green
        $SlangcAvailable = $true
    }
} catch {
    Write-Warning "slangc の起動に失敗しました。モックバイナリ生成モードで続行します。"
    $SlangcAvailable = $false
}

# 出力ディレクトリ作成
if (-not (Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir -Force | Out-Null
    Write-Host "出力ディレクトリ作成: $OutputDir" -ForegroundColor Green
}

# .slang ファイル一覧取得
$slangFiles = Get-ChildItem -Path $ShaderDir -Filter "*.slang" -Recurse

if ($slangFiles.Count -eq 0) {
    Write-Warning ".slang ファイルが見つかりませんでした。"
    exit 0
}

Write-Host "検出されたシェーダー: $($slangFiles.Count) ファイル" -ForegroundColor Yellow

$successCount = 0
$failCount = 0

foreach ($slangFile in $slangFiles) {
    $sourcePath = $slangFile.FullName
    $baseName = [System.IO.Path]::GetFileNameWithoutExtension($slangFile.Name)
    
    Write-Host "`n処理中: $($slangFile.Name)" -ForegroundColor White
    
    # 各シェーダーステージとターゲットの組み合わせでコンパイル
    $stages = @(
        @{ Entry = "VSMainEntry"; Profile = "vs_6_0"; Stage = "vertex" },
        @{ Entry = "PSMainEntry"; Profile = "ps_6_0"; Stage = "fragment" },
    )
    
    $targets = @(
        @{ Name = "Hlsl";   TargetArg = "hlsl";   Ext = ".hlsl" },
        @{ Name = "SpirV";  TargetArg = "spirv";  Ext = ".spv" },
    )
    
    foreach ($stage in $stages) {
        foreach ($target in $targets) {
            $outputName = "$($baseName)_$($stage.Stage)_$($target.Name)$($target.Ext)"
            $outputPath = Join-Path $OutputDir $outputName
            
            # タイムスタンプチェック（強制でない場合はスキップ）
            if (-not $Force -and (Test-Path $outputPath)) {
                $sourceTime = (Get-Item $sourcePath).LastWriteTime
                $outputTime = (Get-Item $outputPath).LastWriteTime
                if ($sourceTime -le $outputTime) {
                    Write-Host "  スキップ (更新不要): $outputName" -ForegroundColor DarkGray
                    continue
                }
            }
            
            if ($SlangcAvailable) {
                # 実際の slangc コンパイル
                $args = "-target $($target.TargetArg) -entry $($stage.Entry) -profile $($stage.Profile) -o `"$outputPath`" `"$sourcePath`""
                & $SlangcPath $args 2>&1
                
                if ($LASTEXITCODE -eq 0) {
                    Write-Host "  成功: $outputName" -ForegroundColor Green
                    $successCount++
                } else {
                    Write-Host "  失敗: $outputName" -ForegroundColor Red
                    $failCount++
                }
            } else {
                # モックバイナリ生成（開発用）
                $mockContent = [System.Text.Encoding]::UTF8.GetBytes("MOCK_$($target.Name)_$($stage.Entry)_$($stage.Profile)_")
                $hash = [System.Security.Cryptography.SHA256]::Create().ComputeHash([System.Text.Encoding]::UTF8.GetBytes((Get-Content $sourcePath -Raw)))
                $mockBytes = New-Object byte[] ($mockContent.Length + $hash.Length)
                [System.Array]::Copy($mockContent, 0, $mockBytes, 0, $mockContent.Length)
                [System.Array]::Copy($hash, 0, $mockBytes, $mockContent.Length, $hash.Length)
                [System.IO.File]::WriteAllBytes($outputPath, $mockBytes)
                
                Write-Host "  モック生成: $outputName" -ForegroundColor DarkYellow
                $successCount++
            }
        }
    }
}

Write-Host "`n=== ビルド完了 ===" -ForegroundColor Cyan
Write-Host "成功: $successCount, 失敗: $failCount" -ForegroundColor $([math]::Max(0, $failCount) -gt 0 ? "Red" : "Green")

if ($failCount -gt 0) {
    exit 1
}