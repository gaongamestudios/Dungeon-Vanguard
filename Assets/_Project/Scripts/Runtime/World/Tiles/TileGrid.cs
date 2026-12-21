using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 타일 그리드의 기준값. 게임 전체가 이 값을 기준으로 맞춰진다.
    ///
    /// - 타일 한 칸 = 월드 1 유닛 (1m 로 취급). 좌표 계산, 길찾기, ECS 의 int2 좌표 변환이 가장 단순해진다.
    /// - 타일 아트 = 32x32 픽셀, PPU(Pixels Per Unit) 32. 스프라이트 임포트 시 PPU 를 32 로 맞춘다.
    /// - 청크 = 32x32 타일. 메시 하나, 저장/네트워크 동기화 단위 하나, (나중에) ECS 엔티티 하나.
    /// </summary>
    public static class TileGrid
    {
        /// <summary>타일 한 칸의 월드 크기 (유닛).</summary>
        public const float TileWorldSize = 1f;

        /// <summary>타일 한 칸의 픽셀 크기. 스프라이트 PPU 와 같아야 한다.</summary>
        public const int PixelsPerTile = 32;

        /// <summary>한 청크의 가로/세로 타일 수.</summary>
        public const int ChunkSize = 32;

        /// <summary>log2(ChunkSize). 타일 좌표 → 청크 좌표 변환에 쓰는 비트 시프트 값.</summary>
        public const int ChunkShift = 5;

        /// <summary>ChunkSize - 1. 타일 좌표 → 청크 내부 좌표 변환에 쓰는 마스크.</summary>
        public const int ChunkMask = ChunkSize - 1;

        /// <summary>한 청크의 타일 수.</summary>
        public const int TilesPerChunk = ChunkSize * ChunkSize;

        /// <summary>월드 좌표가 속한 타일 좌표. 타일 (0,0) 은 월드 (0,0)~(1,1) 영역이다.</summary>
        public static Vector2Int WorldToTile(Vector3 world)
        {
            return new Vector2Int(Mathf.FloorToInt(world.x / TileWorldSize), Mathf.FloorToInt(world.y / TileWorldSize));
        }

        /// <summary>타일 중심의 월드 좌표.</summary>
        public static Vector3 TileToWorldCenter(Vector2Int tile, float z = 0f)
        {
            return new Vector3((tile.x + 0.5f) * TileWorldSize, (tile.y + 0.5f) * TileWorldSize, z);
        }

        /// <summary>타일 좌표가 속한 청크 좌표. 음수 좌표에서도 올바르게 동작한다(산술 시프트).</summary>
        public static Vector2Int TileToChunk(Vector2Int tile)
        {
            return new Vector2Int(tile.x >> ChunkShift, tile.y >> ChunkShift);
        }

        /// <summary>청크 안에서의 타일 인덱스 (0 ~ TilesPerChunk-1). 행 우선(y * ChunkSize + x).</summary>
        public static int LocalIndex(Vector2Int tile)
        {
            return ((tile.y & ChunkMask) << ChunkShift) | (tile.x & ChunkMask);
        }
    }
}
