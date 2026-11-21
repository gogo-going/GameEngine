namespace GameEngine.Core.Graphics;

using GameEngine.Core.Math;

/// <summary>
/// 3Dメッシュ実装クラス。
/// 頂点バッファ、インデックスバッファ、頂点宣言を保持する。
/// </summary>
public class Mesh : IMesh
{
    public string? Name { get; set; }

    public IBuffer VertexBuffer { get; }
    public IBuffer? IndexBuffer { get; }
    public int IndexCount { get; }
    public int VertexCount { get; }

    public Mesh(IBuffer vertexBuffer, IBuffer? indexBuffer, int indexCount, int vertexCount)
    {
        VertexBuffer = vertexBuffer;
        IndexBuffer = indexBuffer;
        IndexCount = indexCount;
        VertexCount = vertexCount;
    }

    public void Dispose()
    {
        VertexBuffer.Dispose();
        IndexBuffer?.Dispose();
    }
}

/// <summary>メッシュデータ（CPU側、ファイル読み込み用）</summary>
public class MeshData
{
    public List<Vector3> Positions = new();
    public List<Vector3> Normals = new();
    public List<Vector2> TexCoords = new();
    public List<int> Indices = new();

    public bool HasNormals => Normals.Count > 0;
    public bool HasTexCoords => TexCoords.Count > 0;
}

/// <summary>2Dベクトル（メッシュデータ用）</summary>
public struct Vector2
{
    public float X;
    public float Y;

    public Vector2(float x, float y)
    {
        X = x;
        Y = y;
    }
}