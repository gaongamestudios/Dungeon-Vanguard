using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 청크 하나를 듀얼 그리드 메시 하나로 만든다.
    ///
    /// 청크 (cx, cy) 는 화면 칸 x = cx*32-1 ~ cx*32+30 (y 도 같음)을 그린다. 맨 오른쪽/위쪽 청크는 끝 칸 하나를 더 그린다.
    /// 화면 칸마다 모서리 4타일에 들어 있는 지형을 우선순위 낮은 것부터 겹쳐 그린다.
    /// 가장 아래 지형은 꽉 찬 칸(바리에이션 중 하나), 나머지는 해당 마스크 그림이다.
    /// 칸당 최대 4장 → 정점 최대 16,384 개라 16비트 인덱스로 충분하다.
    /// </summary>
    public sealed class ChunkMeshBuilder
    {
        private const int MaxCells = (TileGrid.ChunkSize + 1) * (TileGrid.ChunkSize + 1);

        private readonly List<Vector3> vertices = new List<Vector3>(MaxCells * 8);
        private readonly List<Vector2> uvs = new List<Vector2>(MaxCells * 8);
        private readonly List<int> indices = new List<int>(MaxCells * 12);
        private readonly TileType[] layers = new TileType[4];

        public void Build(Mesh mesh, TileMapData map, Vector2Int chunk, TileAtlas atlas)
        {
            vertices.Clear();
            uvs.Clear();
            indices.Clear();

            int baseX = chunk.x * TileGrid.ChunkSize;
            int baseY = chunk.y * TileGrid.ChunkSize;
            int endX = baseX + TileGrid.ChunkSize - 1 + (chunk.x == map.ChunksX - 1 ? 1 : 0);
            int endY = baseY + TileGrid.ChunkSize - 1 + (chunk.y == map.ChunksY - 1 ? 1 : 0);

            for (int y = baseY - 1; y < endY; y++)
            {
                for (int x = baseX - 1; x < endX; x++)
                {
                    var cell = new Vector2Int(x, y);
                    DualGrid.Corners(map, cell, out TileType bl, out TileType br, out TileType tl, out TileType tr);

                    int count = CollectLayers(bl, br, tl, tr);
                    // 화면 칸의 왼아래 = 월드 (x + 0.5, y + 0.5). 청크 원점 기준 로컬 좌표로.
                    float px = (x - baseX + 0.5f) * TileGrid.TileWorldSize;
                    float py = (y - baseY + 0.5f) * TileGrid.TileWorldSize;

                    for (int i = 0; i < count; i++)
                    {
                        TileType type = layers[i];
                        if (type == TileType.Void) continue;
                        Rect uv = i == 0
                            ? atlas.GetFullUV(type, cell)
                            : atlas.GetDualGridUV(type, DualGrid.MaskFor(type, bl, br, tl, tr));
                        AddQuad(px, py, uv);
                    }
                }
            }

            mesh.Clear();
            mesh.indexFormat = IndexFormat.UInt16;
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(indices, 0, false);
            float size = (TileGrid.ChunkSize + 1) * TileGrid.TileWorldSize;
            mesh.bounds = new Bounds(new Vector3(size * 0.5f - 0.5f, size * 0.5f - 0.5f, 0f), new Vector3(size, size, 0.1f));
        }

        /// <summary>모서리 4개에 있는 서로 다른 지형을 우선순위 오름차순으로 layers 에 넣는다.</summary>
        private int CollectLayers(TileType bl, TileType br, TileType tl, TileType tr)
        {
            int n = 0;
            Add(bl, ref n);
            Add(br, ref n);
            Add(tl, ref n);
            Add(tr, ref n);

            // 최대 4개라 삽입 정렬
            for (int i = 1; i < n; i++)
            {
                TileType t = layers[i];
                int j = i - 1;
                while (j >= 0 && DualGrid.Priority(layers[j]) > DualGrid.Priority(t))
                {
                    layers[j + 1] = layers[j];
                    j--;
                }
                layers[j + 1] = t;
            }
            return n;
        }

        private void Add(TileType t, ref int n)
        {
            for (int i = 0; i < n; i++)
                if (layers[i] == t) return;
            layers[n++] = t;
        }

        private void AddQuad(float px, float py, Rect uv)
        {
            const float s = TileGrid.TileWorldSize;
            int v = vertices.Count;
            vertices.Add(new Vector3(px, py, 0f));
            vertices.Add(new Vector3(px, py + s, 0f));
            vertices.Add(new Vector3(px + s, py + s, 0f));
            vertices.Add(new Vector3(px + s, py, 0f));

            uvs.Add(new Vector2(uv.xMin, uv.yMin));
            uvs.Add(new Vector2(uv.xMin, uv.yMax));
            uvs.Add(new Vector2(uv.xMax, uv.yMax));
            uvs.Add(new Vector2(uv.xMax, uv.yMin));

            // 시계 방향 (카메라가 -Z 에서 +Z 를 바라봄). 같은 칸에서 나중에 넣은 것이 위에 그려진다.
            indices.Add(v);
            indices.Add(v + 1);
            indices.Add(v + 2);
            indices.Add(v);
            indices.Add(v + 2);
            indices.Add(v + 3);
        }
    }
}
