using ImGui.NET;
using System.Numerics;
using System.Runtime.InteropServices;
using GameEngine.Core.Resources;

namespace GameEngine.Editor.Editor;

/// <summary>
/// アセットインポーター。
/// ImGui のドラッグ＆ドロップを使用して、外部アセットファイルを
/// ゲームエンジンのリソースとしてインポートする。
/// </summary>
public class AssetImporter
{
    private readonly IResourceManager _resourceManager;

    public AssetImporter(IResourceManager resourceManager)
    {
        _resourceManager = resourceManager;
    }

    /// <summary>
    /// ドラッグ＆ドロップ UI を描画し、ドロップされたファイルをインポートする。
    /// </summary>
    public void RenderDropTarget(string label, float width)
    {
        ImGui.BeginChild(label, new System.Numerics.Vector2(width, 0), true);

        ImGui.Text("Drop assets here");
        ImGui.Separator();

        // ドロップターゲット領域
        if (ImGui.BeginDragDropTarget())
        {
            var payload = ImGui.AcceptDragDropPayload("FILE_PATH");
            if (payload.NativePtr != System.IntPtr.Zero)
            {
                var filePath = System.Runtime.InteropServices.Marshal.PtrToStringAnsi(payload.NativePtr);
                if (!string.IsNullOrEmpty(filePath))
                {
                    ImportAsset(filePath);
                }
            }
            ImGui.EndDragDropTarget();
        }

        // ファイル選択ダイアログ（簡易：ImGui FileBrowser は別途必要）
        if (ImGui.Button("Browse..."))
        {
            // 実際のファイルダイアログはプラットフォーム固有実装が必要
            // ここではスタブ
        }

        ImGui.EndChild();
    }

    /// <summary>
    /// ドロップされたファイルをインポートし、リソースマネージャーに登録する。
    /// </summary>
    public void ImportAsset(string filePath)
    {
        var ext = System.IO.Path.GetExtension(filePath).ToLowerInvariant();

        switch (ext)
        {
            case ".png":
            case ".jpg":
            case ".jpeg":
                ImportTexture(filePath);
                break;

            case ".obj":
                ImportMesh(filePath);
                break;

            case ".slang":
                ImportShader(filePath);
                break;

            default:
                // サポートされていない形式
                break;
        }
    }

    private void ImportTexture(string filePath)
    {
        // ResourceManager.LoadTexture を使用してテクスチャを読み込み
        // Engine.Core の TextureLoader (SixLabors.ImageSharp) を使用
        try
        {
            _resourceManager.LoadTexture(filePath);
        }
        catch
        {
            // 読み込み失敗は無視
        }
    }

    private void ImportMesh(string filePath)
    {
        try
        {
            _resourceManager.LoadMesh(filePath);
        }
        catch
        {
            // 読み込み失敗は無視
        }
    }

    private void ImportShader(string filePath)
    {
        // シェーダーはビルド時にコンパイルされるため、ここではパスを記録するだけ
        // 実際には SlangCompiler でコンパイルして IShader として登録
    }
}