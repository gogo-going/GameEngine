namespace GameEngine.Core.Shaders;

/// <summary>
/// シェーダーコンパイルキャッシュ。
/// コンパイル済みシェーダーバイナリをディスクにキャッシュし、
/// ソースファイルが変更されていなければ再コンパイルをスキップする。
/// ビルド時間の短縮と、AMD M780 のような低スペックデバイスでの
/// 起動時間短縮に寄与する。
/// </summary>
public class ShaderCompileCache
{
    private readonly string _cacheDirectory;
    private readonly ISlangCompiler _compiler;

    public ShaderCompileCache(string cacheDirectory, ISlangCompiler compiler)
    {
        _cacheDirectory = cacheDirectory;
        _compiler = compiler;

        if (!System.IO.Directory.Exists(_cacheDirectory))
            System.IO.Directory.CreateDirectory(_cacheDirectory);
    }

    /// <summary>
    /// シェーダーをコンパイル（キャッシュあり）。
    /// キャッシュが有効であればそれを返し、無効であれば再コンパイルしてキャッシュを更新する。
    /// </summary>
    public SlangCompileResult GetOrCompile(
        string sourcePath,
        SlangTarget target,
        string entryPoint,
        string profile)
    {
        var cachePath = GetCachePath(sourcePath, target, entryPoint, profile);

        // キャッシュが存在し、ソースより新しければキャッシュを使用
        if (System.IO.File.Exists(cachePath) && IsCacheValid(sourcePath, cachePath))
        {
            var bytecode = System.IO.File.ReadAllBytes(cachePath);
            return SlangCompileResult.SuccessResult(bytecode, new[] { "info: using cached shader binary" });
        }

        // コンパイル実行
        var result = _compiler.Compile(sourcePath, target, entryPoint, profile);

        if (result.Success && result.Bytecode != null)
        {
            // キャッシュを保存
            try
            {
                System.IO.File.WriteAllBytes(cachePath, result.Bytecode);
            }
            catch
            {
                // キャッシュ保存失敗は無視（コンパイル結果は返す）
            }
        }

        return result;
    }

    /// <summary>
    /// キャッシュファイルのパスを生成。
    /// </summary>
    private string GetCachePath(string sourcePath, SlangTarget target, string entryPoint, string profile)
    {
        var sourceName = System.IO.Path.GetFileNameWithoutExtension(sourcePath);
        var hash = ComputeHash($"{sourcePath}:{target}:{entryPoint}:{profile}");
        var ext = target == SlangTarget.Hlsl ? ".hlsl.cache" : ".spv.cache";
        return System.IO.Path.Combine(_cacheDirectory, $"{sourceName}_{hash}{ext}");
    }

    /// <summary>
    /// キャッシュが有効かどうか（ソースファイルがキャッシュより新しくなければ有効）。
    /// </summary>
    private bool IsCacheValid(string sourcePath, string cachePath)
    {
        try
        {
            var sourceTime = System.IO.File.GetLastWriteTimeUtc(sourcePath);
            var cacheTime = System.IO.File.GetLastWriteTimeUtc(cachePath);
            return cacheTime >= sourceTime;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// キャッシュをすべてクリアする。
    /// </summary>
    public void Clear()
    {
        if (System.IO.Directory.Exists(_cacheDirectory))
        {
            foreach (var file in System.IO.Directory.GetFiles(_cacheDirectory))
            {
                System.IO.File.Delete(file);
            }
        }
    }

    private static string ComputeHash(string input)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(input);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}