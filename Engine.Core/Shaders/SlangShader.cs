namespace GameEngine.Core.Shaders;

using GameEngine.Core.Graphics;

/// <summary>
/// Slang で事前コンパイル済みシェーダーバイナリのランタイムラッパー。
/// IShader インターフェースを実装し、グラフィックデバイスにバインドする。
/// </summary>
public class SlangShader : IShader
{
    public string Name { get; set; }
    public ShaderStage Stage { get; }
    public byte[] Bytecode { get; }
    public SlangTarget Target { get; }
    public string EntryPoint { get; }
    public string Profile { get; }

    public SlangShader(string name, ShaderStage stage, byte[] bytecode, SlangTarget target, string entryPoint, string profile)
    {
        Name = name;
        Stage = stage;
        Bytecode = bytecode;
        Target = target;
        EntryPoint = entryPoint;
        Profile = profile;
    }

    /// <summary>
    /// グラフィックデバイスにシェーダーをバインドする。
    /// DirectX 12 の場合は HLSL バイトコードから ID3D12PipelineState を作成、
    /// Vulkan の場合は SPIR-V から VkShaderModule を作成する。
    /// </summary>
    public void Bind(IGraphicsDevice device)
    {
        // 実際の実装では device.CreateShader(Bytecode, Stage) を呼び出す
        // ここではスタブ
    }

    public void Dispose()
    {
        // シェーダーリソースの解放
    }
}