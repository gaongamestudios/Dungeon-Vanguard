using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 청크 하나(32x32 타일)를 메시 하나로 만든다. 타일당 사각형 1개(정점 4개).
    /// 32x32 = 1024 타일 → 정점 최대 4096 개라 16비트 인덱스로 충분하다.
    /// Void 타일은 건너뛴다.
    /// </summary>
    public sealed class ChunkMeshBuilder
    {
        private readonly List<Vector3> vertices = new List<Vector3>(TileGrid.TilesPerChunk * 4);
        private readonly List<Vector2> uvs = new List<Vector2>(TileGrid.TilesPerChunk * 4);
        private readonly List<ushort> indices = new List<ushort>(TileGrid.TilesPerChunk * 6);

        public void Build(Mesh mesh, byte[] tiles, TileAtlas atlas)
        {
            vertices.Clear();
            uvs.Clear();
            indices.Clear();

            const float s = TileGrid.TileWorldSize;
            for (int y = 0; y < TileGrid.ChunkSize; y++)
            {
                for (int x = 0; x < TileGrid.ChunkSize; x++)
                {
                    var type = (TileType)tiles[(y << TileGrid.ChunkShift) | x];
                    if (type == TileType.Void) continue;

                    var v = (ushort)vertices.Count;
                    float px = x * s, py = y * s;
                    vertices.Add(new Vector3(px, py, 0f));
                    vertices.Add(new Vector3(px, py + s, 0f));
                    vertices.Add(new Vector3(px + s, py + s, 0f));
                    vertices.Add(new Vector3(px + s, py, 0f));

                    Rect uv = atlas.GetUV(type);
                    uvs.Add(new Vector2(uv.xMin, uv.yMin));
                    uvs.Add(new Vector2(uv.xMin, uv.yMax));
                    uvs.Add(new Vector2(uv.xMax, uv.yMax));
                    uvs.Add(new Vector2(uv.xMax, uv.yMin));

                    // 시계 방향 (카메라가 -Z 쪽에서 +Z 를 바라봄)
                    indices.Add(v);
                    indices.Add((ushort)(v + 1));
                    indices.Add((ushort)(v + 2));
                    indices.Add(v);
                    indices.Add((ushort)(v + 2));
                    indices.Add((ushort)(v + 3));
                }
            }

            mesh.Clear();
            mesh.indexFormat = IndexFormat.UInt16;
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, false);
            mesh.bounds = new Bounds(
                new Vector3(TileGrid.ChunkSize * s * 0.5f, TileGrid.ChunkSize * s * 0.5f, 0f),
                new Vector3(TileGrid.ChunkSize * s, TileGrid.ChunkSize * s, 0.1f));
        }
    }
}
