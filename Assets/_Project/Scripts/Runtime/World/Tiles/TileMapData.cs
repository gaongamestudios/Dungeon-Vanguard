using System;
using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 타일맵의 순수 데이터. 렌더링과 분리되어 있어서 서버(헤드리스)에서도 그대로 쓸 수 있다.
    ///
    /// 청크마다 byte[1024] 하나만 가진다. 메모리 레이아웃이 단순(blittable)해서
    /// 나중에 ECS 로 옮길 때 NativeArray / DynamicBuffer 로 그대로 바꿀 수 있다.
    /// </summary>
    public sealed class TileMapData
    {
        public readonly int ChunksX;
        public readonly int ChunksY;
        public readonly int Seed;

        private readonly byte[][] chunkTiles;
        private readonly bool[] dirty;

        /// <summary>타일이 바뀐 청크 좌표를 알려준다. 렌더러 갱신과 네트워크 동기화가 구독한다.</summary>
        public event Action<Vector2Int> ChunkChanged;

        public TileMapData(int chunksX, int chunksY, int seed)
        {
            if (chunksX <= 0 || chunksY <= 0)
                throw new ArgumentOutOfRangeException(nameof(chunksX), "청크 수는 1 이상이어야 합니다.");

            ChunksX = chunksX;
            ChunksY = chunksY;
            Seed = seed;
            chunkTiles = new byte[chunksX * chunksY][];
            dirty = new bool[chunksX * chunksY];
            for (int i = 0; i < chunkTiles.Length; i++)
                chunkTiles[i] = new byte[TileGrid.TilesPerChunk];
        }

        public int WidthInTiles => ChunksX * TileGrid.ChunkSize;
        public int HeightInTiles => ChunksY * TileGrid.ChunkSize;

        public bool InBounds(Vector2Int tile)
        {
            return tile.x >= 0 && tile.y >= 0 && tile.x < WidthInTiles && tile.y < HeightInTiles;
        }

        public bool ChunkInBounds(Vector2Int chunk)
        {
            return chunk.x >= 0 && chunk.y >= 0 && chunk.x < ChunksX && chunk.y < ChunksY;
        }

        /// <summary>범위 밖은 Void 를 돌려준다.</summary>
        public TileType GetTile(Vector2Int tile)
        {
            if (!InBounds(tile)) return TileType.Void;
            return (TileType)chunkTiles[ChunkIndex(TileGrid.TileToChunk(tile))][TileGrid.LocalIndex(tile)];
        }

        /// <summary>타일을 바꾼다. 실제로 값이 바뀌었으면 true.</summary>
        public bool SetTile(Vector2Int tile, TileType type)
        {
            if (!InBounds(tile)) return false;

            Vector2Int chunk = TileGrid.TileToChunk(tile);
            byte[] tiles = chunkTiles[ChunkIndex(chunk)];
            int local = TileGrid.LocalIndex(tile);
            if (tiles[local] == (byte)type) return false;

            tiles[local] = (byte)type;
            MarkDirty(chunk);

            // 듀얼 그리드: 화면 칸은 반 칸 밀려 있어서, 청크 오른쪽/위쪽 끝 타일은 옆 청크가 그리는 칸에도 걸친다.
            bool right = (tile.x & TileGrid.ChunkMask) == TileGrid.ChunkMask;
            bool up = (tile.y & TileGrid.ChunkMask) == TileGrid.ChunkMask;
            if (right) MarkDirtyIfInBounds(chunk + new Vector2Int(1, 0));
            if (up) MarkDirtyIfInBounds(chunk + new Vector2Int(0, 1));
            if (right && up) MarkDirtyIfInBounds(chunk + new Vector2Int(1, 1));
            return true;
        }

        /// <summary>
        /// 청크의 원본 타일 배열 (읽기 전용으로 쓸 것). 메시 생성, 저장, 네트워크 전송용.
        /// 직접 고쳤다면 MarkDirty 를 불러야 한다.
        /// </summary>
        public byte[] GetChunkTiles(Vector2Int chunk)
        {
            return chunkTiles[ChunkIndex(chunk)];
        }

        public void MarkDirty(Vector2Int chunk)
        {
            int index = ChunkIndex(chunk);
            if (dirty[index]) return;
            dirty[index] = true;
            ChunkChanged?.Invoke(chunk);
        }

        private void MarkDirtyIfInBounds(Vector2Int chunk)
        {
            if (ChunkInBounds(chunk)) MarkDirty(chunk);
        }

        public bool IsDirty(Vector2Int chunk) => dirty[ChunkIndex(chunk)];

        public void ClearDirty(Vector2Int chunk) => dirty[ChunkIndex(chunk)] = false;

        public void MarkAllDirty()
        {
            for (int y = 0; y < ChunksY; y++)
                for (int x = 0; x < ChunksX; x++)
                    MarkDirty(new Vector2Int(x, y));
        }

        private int ChunkIndex(Vector2Int chunk)
        {
            if (!ChunkInBounds(chunk))
                throw new ArgumentOutOfRangeException(nameof(chunk), $"청크 좌표 {chunk} 가 맵 밖입니다.");
            return chunk.y * ChunksX + chunk.x;
        }
    }
}
