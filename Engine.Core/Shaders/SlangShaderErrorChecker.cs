using System.Collections.Generic;

namespace GameEngine.Core.Shaders;

/// <summary>
/// Slang シェーダーコンパイルエラーのチェックとデバッグ出力クラス。
/// コンパイルエラーを詳細なメッセージ（ファイル名・行番号・エラー内容）で出力する。
/// </summary>
public static class SlangShaderErrorChecker
{
    /// <summary>
    /// コンパイル結果をチェックし、失敗時は詳細エラーをスローする。
    /// 成功時は警告があればデバッグ出力する。
    /// </summary>
    public static void CheckAndThrow(SlangCompileResult result, string sourcePath, string entryPoint)
    {
        if (result.Success)
        {
            if (result.Warnings != null && result.Warnings.Length > 0)
            {
                foreach (var warning in result.Warnings)
                {
                    System.Diagnostics.Debug.WriteLine($"[Slang Warning] {sourcePath} ({entryPoint}): {warning}");
                }
            }
            return;
        }

        var errorMsg = FormatErrorMessage(result.ErrorMessage ?? "不明なエラー", sourcePath, entryPoint);
        throw new SlangShaderCompileException(errorMsg, sourcePath, entryPoint);
    }

    /// <summary>
    /// コンパイル結果をチェックし、失敗時は false を返す（例外をスローしない）。
    /// </summary>
    public static bool Check(SlangCompileResult result, string sourcePath, string entryPoint, out string? errorMessage)
    {
        errorMessage = null;

        if (result.Success)
        {
            if (result.Warnings != null && result.Warnings.Length > 0)
            {
                foreach (var warning in result.Warnings)
                {
                    System.Diagnostics.Debug.WriteLine($"[Slang Warning] {sourcePath} ({entryPoint}): {warning}");
                }
            }
            return true;
        }

        errorMessage = FormatErrorMessage(result.ErrorMessage ?? "不明なエラー", sourcePath, entryPoint);
        System.Diagnostics.Debug.WriteLine($"[Slang Error] {errorMessage}");
        return false;
    }

    /// <summary>
    /// エラーメッセージをフォーマット（ファイル名・行番号・エラー内容を抽出）。
    /// </summary>
    private static string FormatErrorMessage(string rawError, string sourcePath, string entryPoint)
    {
        var lines = new List<string>
        {
            $"=== Slang Shader Compile Error ===",
            $"File: {sourcePath}",
            $"EntryPoint: {entryPoint}",
            $"",
        };

        // slangc エラー出力からファイル名・行番号を抽出して整形
        var errorLines = rawError.Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.RemoveEmptyEntries);
        foreach (var line in errorLines)
        {
            if (line.Contains("error", System.StringComparison.OrdinalIgnoreCase) ||
                line.Contains("error", System.StringComparison.OrdinalIgnoreCase))
            {
                lines.Add($"  {line.Trim()}");
            }
        }

        if (lines.Count <= 3)
        {
            lines.Add($"  {rawError}");
        }

        lines.Add($"================================");
        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>
    /// 複数のコンパイル結果を一括チェック。
    /// 1つでも失敗すれば最初のエラーを返す。
    /// </summary>
    public static bool CheckAll(
        IEnumerable<(SlangCompileResult Result, string SourcePath, string EntryPoint)> results,
        out string? firstError)
    {
        firstError = null;

        foreach (var (result, sourcePath, entryPoint) in results)
        {
            if (!Check(result, sourcePath, entryPoint, out var error))
            {
                firstError = error;
                return false;
            }
        }

        return true;
    }
}

/// <summary>Slang シェーダーコンパイル例外</summary>
public class SlangShaderCompileException : Exception
{
    public string SourcePath { get; }
    public string EntryPoint { get; }

    public SlangShaderCompileException(string message, string sourcePath, string entryPoint)
        : base(message)
    {
        SourcePath = sourcePath;
        EntryPoint = entryPoint;
    }
}