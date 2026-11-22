using System.Collections.Generic;
using GameEngine.Core.Graphics;
using GameEngine.Core.Math;
using GameEngine.Core.Rendering;
using GameEngine.Core.Resources;

namespace GameEngine.Core.Prefabs;

/// <summary>
/// プレハブデータ。ゲームオブジェクトのテンプレートをシリアライズ可能な形式で保持する。
/// JSON などでファイルに保存・読み込み可能。
/// </summary>
public class PrefabData
{
    public string Name { get; set; } = "";
    public Vector3 Position { get; set; } = Vector3.Zero;
    public Quaternion Rotation { get; set; } = Quaternion.Identity;
    public Vector3 Scale { get; set; } = Vector3.One;

    public string? MeshName { get; set; }
    public string? MaterialName { get; set; }

    /// <summary>カスタムプロパティ（拡張用）</summary>
    public Dictionary<string, string> Properties { get; set; } = new();
}

/// <summary>
/// プレハブ。プレハブデータからゲームオブジェクトをインスタンス化する。
/// </summary>
public class Prefab
{
    public PrefabData Data { get; }

    public Prefab(PrefabData data)
    {
        Data = data;
    }

    /// <summary>プレハブからゲームオブジェクトをインスタンス化</summary>
    public RenderObject Instantiate(ResourceManager resourceManager)
    {
        var obj = new RenderObject
        {
            Name = Data.Name,
            WorldMatrix = Matrix4x4.CreateTranslation(Data.Position) *
                        Data.Rotation.ToMatrix() *
                        Matrix4x4.CreateScale(Data.Scale),
        };

        if (!string.IsNullOrEmpty(Data.MeshName))
        {
            // メッシュ名はリソースパスとして解決
            // obj.Mesh = resourceManager.LoadMesh(Data.MeshName);
        }

        if (!string.IsNullOrEmpty(Data.MaterialName))
        {
            // obj.Material = ...
        }

        return obj;
    }
}

/// <summary>
/// プレハブマネージャー。プレハブの登録・取得・インスタンス化を管理する。
/// </summary>
public class PrefabManager
{
    private readonly Dictionary<string, Prefab> _prefabs = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>プレハブを登録</summary>
    public void Register(string name, Prefab prefab)
    {
        _prefabs[name] = prefab;
    }

    /// <summary>プレハブを取得</summary>
    public Prefab? Get(string name)
    {
        return _prefabs.TryGetValue(name, out var prefab) ? prefab : null;
    }

    /// <summary>プレハブからインスタンス化</summary>
    public RenderObject? Instantiate(string name, ResourceManager resourceManager)
    {
        var prefab = Get(name);
        return prefab?.Instantiate(resourceManager);
    }

    /// <summary>すべてのプレハブ名を取得</summary>
    public IEnumerable<string> GetAllNames() => _prefabs.Keys;

    /// <summary>プレハブを削除</summary>
    public bool Unregister(string name) => _prefabs.Remove(name);
}