namespace GameEngine.Render3D.LOD;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;

/// <summary>
/// 単一のLODレベル定義。
/// 距離範囲と対応するメッシュをペアにする。
/// </summary>
public class LODLevel
{
    public float MinDistance { get; set; }
    public float MaxDistance { get; set; }
    public IMesh? Mesh { get; set; }
    public IMaterial? Material { get; set; }

    public LODLevel(float minDistance, float maxDistance, IMesh? mesh = null, IMaterial? material = null)
    {
        MinDistance = minDistance;
        MaxDistance = maxDistance;
        Mesh = mesh;
        Material = material;
    }

    /// <summary>指定距離がこのLODレベルの範囲内かどうか</summary>
    public bool Contains(float distance) => distance >= MinDistance && distance < MaxDistance;
}

/// <summary>
/// LODグループ。
/// 複数のLODレベルを管理し、カメラからの距離に基づいて
/// 最適なメッシュを選択する。
/// M780 のような低スペック GPU では、遠距離オブジェクトを
/// 低ポリゴンで描画することでパフォーマンスを向上させる。
/// </summary>
public class LODGroup
{
    private readonly List<LODLevel> _levels = new();
    public GameObject3D? Owner { get; set; }

    public IReadOnlyList<LODLevel> Levels => _levels;

    /// <summary>LODレベルを追加（距離が近い順に追加することを推奨）</summary>
    public void AddLevel(float minDistance, float maxDistance, IMesh? mesh, IMaterial? material = null)
    {
        _levels.Add(new LODLevel(minDistance, maxDistance, mesh, material));
        // 距離順にソート
        _levels.Sort((a, b) => a.MinDistance.CompareTo(b.MinDistance));
    }

    /// <summary>カメラからの距離に基づいて最適なLODレベルを取得</summary>
    public (IMesh? Mesh, IMaterial? Material) GetLODAt(float distance)
    {
        // 最も近いレベルから検索
        foreach (var level in _levels)
        {
            if (level.Contains(distance))
                return (level.Mesh, level.Material);
        }

        // 範囲外の場合は最も遠いレベルを返す
        if (_levels.Count > 0)
        {
            var last = _levels[^1];
            return (last.Mesh, last.Material);
        }

        return (null, null);
    }

    /// <summary>すべてのLODレベルをクリア</summary>
    public void Clear()
    {
        _levels.Clear();
    }
}