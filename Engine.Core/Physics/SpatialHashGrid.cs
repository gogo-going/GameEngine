namespace GameEngine.Core.Physics;

using GameEngine.Core.Math;

/// <summary>
/// 空間ハッシュグリッド。
/// 広相衝突判定において、近接するオブジェクトのみを効率的に抽出する。
/// M780 のような低スペック CPU での物理演算コスト削減に寄与する。
/// </summary>
public class SpatialHashGrid
{
    private readonly float _cellSize;
    private readonly Dictionary<ulong, List<int>> _cells = new();
    private readonly List<int> _allObjects = new();

    public SpatialHashGrid(float cellSize = 64.0f)
    {
        _cellSize = cellSize;
    }

    /// <summary>グリッドをクリアしてオブジェクトを再登録</summary>
    public void Clear()
    {
        _cells.Clear();
        _allObjects.Clear();
    }

    /// <summary>オブジェクトをグリッドに登録</summary>
    public void Insert(int objectId, Vector3 min, Vector3 max)
    {
        _allObjects.Add(objectId);

        var minCell = WorldToCell(min);
        var maxCell = WorldToCell(max);

        for (int x = minCell.X; x <= maxCell.X; x++)
        {
            for (int y = minCell.Y; y <= maxCell.Y; y++)
            {
                for (int z = minCell.Z; z <= maxCell.Z; z++)
                {
                    var key = HashCell(x, y, z);
                    if (!_cells.TryGetValue(key, out var list))
                    {
                        list = new List<int>();
                        _cells[key] = list;
                    }
                    list.Add(objectId);
                }
            }
        }
    }

    /// <summary>指定オブジェクトと衝突しそうなオブジェクト ID 列を取得（広相）</summary>
    public List<int> GetPotentialCollisions(int objectId, Vector3 min, Vector3 max)
    {
        var candidates = new HashSet<int>();

        var minCell = WorldToCell(min);
        var maxCell = WorldToCell(max);

        for (int x = minCell.X; x <= maxCell.X; x++)
        {
            for (int y = minCell.Y; y <= maxCell.Y; y++)
            {
                for (int z = minCell.Z; z <= maxCell.Z; z++)
                {
                    var key = HashCell(x, y, z);
                    if (_cells.TryGetValue(key, out var list))
                    {
                        foreach (var id in list)
                        {
                            if (id != objectId)
                                candidates.Add(id);
                        }
                    }
                }
            }
        }

        return new List<int>(candidates);
    }

    /// <summary>すべてのオブジェクト ID を取得</summary>
    public List<int> GetAllObjects() => new(_allObjects);

    private static Vector3Int WorldToCell(Vector3 pos)
    {
        return new Vector3Int(
            (int)MathF.Floor(pos.X / 64.0f),
            (int)MathF.Floor(pos.Y / 64.0f),
            (int)MathF.Floor(pos.Z / 64.0f));
    }

    private static ulong HashCell(int x, int y, int z)
    {
        // 空間ハッシュ関数
        unchecked
        {
            var h = (uint)x * 73856093u;
            h ^= (uint)y * 19349663u;
            h ^= (uint)z * 83492791u;
            return h;
        }
    }
}

/// <summary>整数3Dベクトル（グリッド座標用）</summary>
public struct Vector3Int
{
    public int X;
    public int Y;
    public int Z;

    public Vector3Int(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }
}