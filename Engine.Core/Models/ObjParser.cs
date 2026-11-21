namespace GameEngine.Core.Models;

using GameEngine.Core.Graphics;
using GameEngine.Core.Math;

/// <summary>
/// Wavefront .obj ファイルパーサー。
/// 三角形メッシュをサポートし、MeshData を生成する。
/// </summary>
public static class ObjParser
{
    /// <summary>
    /// .obj ファイルを読み込み、MeshData を返す。
    /// </summary>
    public static MeshData Parse(string filePath)
    {
        if (!System.IO.File.Exists(filePath))
            throw new FileNotFoundException($"OBJファイルが見つかりません: {filePath}", filePath);

        var meshData = new MeshData();

        foreach (var line in System.IO.File.ReadLines(filePath))
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
                continue;

            var parts = trimmed.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;

            switch (parts[0])
            {
                case "v":
                    if (parts.Length >= 4)
                    {
                        meshData.Positions.Add(new Vector3(
                            float.Parse(parts[1]),
                            float.Parse(parts[2]),
                            float.Parse(parts[3])));
                    }
                    break;

                case "vn":
                    if (parts.Length >= 4)
                    {
                        meshData.Normals.Add(new Vector3(
                            float.Parse(parts[1]),
                            float.Parse(parts[2]),
                            float.Parse(parts[3])));
                    }
                    break;

                case "vt":
                    if (parts.Length >= 3)
                    {
                        meshData.TexCoords.Add(new Vector2(
                            float.Parse(parts[1]),
                            float.Parse(parts[2])));
                    }
                    break;

                case "f":
                    ParseFace(parts, meshData);
                    break;
            }
        }

        return meshData;
    }

    private static void ParseFace(string[] parts, MeshData meshData)
    {
        var indices = new List<int>();

        for (int i = 1; i < parts.Length; i++)
        {
            var vertexParts = parts[i].Split('/');
            var posIndex = int.Parse(vertexParts[0]) - 1;
            indices.Add(posIndex);
        }

        if (indices.Count >= 3)
        {
            for (int i = 1; i < indices.Count - 1; i++)
            {
                meshData.Indices.Add(indices[0]);
                meshData.Indices.Add(indices[i]);
                meshData.Indices.Add(indices[i + 1]);
            }
        }
    }
}