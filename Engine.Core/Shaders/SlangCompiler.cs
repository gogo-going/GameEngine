using System.Diagnostics;
using System.Linq;

namespace GameEngine.Core.Shaders;

/// <summary>
/// Slang コンパイラ実装クラス。
/// slangc コマンドラインツールをラップして .slang ソースをコンパイルする。
/// slangc がインストールされていない場合はスタブ動作（モックバイナリ生成）。
/// </summary>
public class SlangCompiler : ISlangCompiler
{
    private readonly string _slangcPath;

    public bool IsAvailable { get; }

    public SlangCompiler(string? slangcPath = null)
    {
        _slangcPath = slangcPath ?? "slangc";
        IsAvailable = IsSlangcAvailable();
    }

    private bool IsSlangcAvailable()
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = _slangcPath,
                Arguments = "--version",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = Process.Start(psi);
            if (process == null) return false;
            process.WaitForExit(5000);
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    public SlangCompileResult Compile(string sourcePath, SlangTarget target, string entryPoint, string profile)
    {
        if (!System.IO.File.Exists(sourcePath))
            return SlangCompileResult.FailureResult($"ファイルが見つかりません: {sourcePath}");

        var sourceCode = System.IO.File.ReadAllText(sourcePath);
        return CompileSource(sourceCode, System.IO.Path.GetFileName(sourcePath), target, entryPoint, profile);
    }

    public SlangCompileResult CompileSource(string sourceCode, string fileName, SlangTarget target, string entryPoint, string profile)
    {
        // slangc が利用できない場合はスタブ（モック）バイナリを生成
        if (!IsAvailable)
        {
            return CreateMockBinary(sourceCode, target, entryPoint, profile);
        }

        // 一時ファイルにソースを書き出し
        var tempDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "GameEngineSlang");
        System.IO.Directory.CreateDirectory(tempDir);
        var tempSource = System.IO.Path.Combine(tempDir, fileName);
        System.IO.File.WriteAllText(tempSource, sourceCode);

        var tempOutput = System.IO.Path.Combine(tempDir, System.IO.Path.GetFileNameWithoutExtension(fileName) + GetOutputExtension(target));

        var args = BuildArguments(tempSource, tempOutput, target, entryPoint, profile);

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = _slangcPath,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var process = Process.Start(psi);
            if (process == null)
                return SlangCompileResult.FailureResult("slangc プロセスの起動に失敗しました");

            var stdout = process.StandardOutput.ReadToEnd();
            var stderr = process.StandardError.ReadToEnd();
            process.WaitForExit();

            var warnings = System.Text.RegularExpressions.Regex.Split(stderr, "\r?\n")
                .Where(w => !string.IsNullOrWhiteSpace(w) && w.Contains("warning", System.StringComparison.OrdinalIgnoreCase))
                .ToArray();

            if (process.ExitCode == 0 && System.IO.File.Exists(tempOutput))
            {
                var bytecode = System.IO.File.ReadAllBytes(tempOutput);
                return SlangCompileResult.SuccessResult(bytecode, warnings);
            }

            return SlangCompileResult.FailureResult(stderr, warnings);
        }
        catch (Exception ex)
        {
            return SlangCompileResult.FailureResult($"コンパイル例外: {ex.Message}");
        }
        finally
        {
            // 一時ファイルのクリーンアップ（オプション）
            try
            {
                if (System.IO.File.Exists(tempSource)) System.IO.File.Delete(tempSource);
                if (System.IO.File.Exists(tempOutput)) System.IO.File.Delete(tempOutput);
            }
            catch { }
        }
    }

    private string GetOutputExtension(SlangTarget target)
    {
        return target switch
        {
            SlangTarget.Hlsl => ".hlsl",
            SlangTarget.SpirV => ".spv",
            _ => ".bin",
        };
    }

    private string BuildArguments(string sourcePath, string outputPath, SlangTarget target, string entryPoint, string profile)
    {
        var targetArg = target switch
        {
            SlangTarget.Hlsl => "hlsl",
            SlangTarget.SpirV => "spirv",
            _ => "hlsl",
        };

        return $"-target {targetArg} -entry {entryPoint} -profile {profile} -o \"{outputPath}\" \"{sourcePath}\"";
    }

    /// <summary>
    /// slangc が利用できない場合のモックバイナリ生成（開発・テスト用）。
    /// 実際のシェーダーバイトコードの代わりに、ソースコードのハッシュを含むダミーデータを生成。
    /// </summary>
    private SlangCompileResult CreateMockBinary(string sourceCode, SlangTarget target, string entryPoint, string profile)
    {
        // ソースコードのハッシュをダミーバイトコードとして使用（開発時のプレースホルダー）
        var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(sourceCode));
        var header = System.Text.Encoding.UTF8.GetBytes($"MOCK_{target}_{entryPoint}_{profile}_");
        var bytecode = new byte[header.Length + hash.Length];
        System.Array.Copy(header, 0, bytecode, 0, header.Length);
        System.Array.Copy(hash, 0, bytecode, header.Length, hash.Length);

        return SlangCompileResult.SuccessResult(bytecode, new[] { "warning: slangc not found, using mock binary for development" });
    }
}