namespace GameEngine.Core.Shaders;

/// <summary>
/// Slang コンパイラ抽象化インターフェース。
/// .slang ソースを HLSL (DirectX 12 用) または SPIR-V (Vulkan 用) にコンパイルする。
/// </summary>
public interface ISlangCompiler
{
    /// <summary>Slang コンパイラが利用可能かどうか</summary>
    bool IsAvailable { get; }

    /// <summary>.slang ソースを指定ターゲットにコンパイル</summary>
    /// <param name="sourcePath">.slang ファイルパス</param>
    /// <param name="target">コンパイルターゲット (hlsl / spir-v)</param>
    /// <param name="entryPoint">シェーダーエントリーポイント名</param>
    /// <param name="profile">シェーダープロファイル (例: vs_6_0, ps_6_0, spirv)</param>
    /// <returns>コンパイル結果（成功時はバイトコード、失敗時はエラーメッセージ）</returns>
    SlangCompileResult Compile(string sourcePath, SlangTarget target, string entryPoint, string profile);

    /// <summary>.slang ソース文字列をコンパイル</summary>
    SlangCompileResult CompileSource(string sourceCode, string fileName, SlangTarget target, string entryPoint, string profile);
}

/// <summary>Slang コンパイルターゲット</summary>
public enum SlangTarget
{
    Hlsl,      // DirectX 12 用
    SpirV,     // Vulkan 用
}

/// <summary>Slang コンパイル結果</summary>
public readonly struct SlangCompileResult
{
    public bool Success { get; }
    public byte[]? Bytecode { get; }
    public string? ErrorMessage { get; }
    public string[]? Warnings { get; }

    public SlangCompileResult(bool success, byte[]? bytecode = null, string? errorMessage = null, string[]? warnings = null)
    {
        Success = success;
        Bytecode = bytecode;
        ErrorMessage = errorMessage;
        Warnings = warnings;
    }

    public static SlangCompileResult SuccessResult(byte[] bytecode, string[]? warnings = null) =>
        new(true, bytecode, null, warnings);

    public static SlangCompileResult FailureResult(string errorMessage, string[]? warnings = null) =>
        new(false, null, errorMessage, warnings);
}