using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 듀얼 그리드(dual grid) 규칙.
    ///
    /// 데이터 타일은 그대로 두고, 화면에 그리는 칸을 반 칸씩 밀어서 놓는다.
    /// 화면 칸 하나는 데이터 타일 4개(왼아래, 오른아래, 왼위, 오른위)의 모서리에 걸치므로
    /// 지형 하나당 그림 16장(4비트 마스크)이면 모든 경계를 그릴 수 있다. 47종 블롭 오토타일보다 아트가 훨씬 적다.
    ///
    /// 여러 지형이 만나면 우선순위가 낮은 지형부터 겹쳐 그린다. 가장 낮은 지형은 꽉 찬 칸(마스크 15)으로 깔아서 빈틈이 없다.
    ///
    /// 시트 배치: 지형마다 4열 x 4행, 64px 칸 (256x256). 칸 번호 = 마스크, 왼쪽→오른쪽, 위→아래.
    /// 마스크 비트: 1 = 왼아래, 2 = 오른아래, 4 = 왼위, 8 = 오른위 (그 모서리 타일이 이 지형인지).
    /// 예) 0번 = 빈 칸, 15번 = 꽉 찬 칸, 3번 = 아래쪽 절반.
    /// </summary>
    public static class DualGrid
    {
        public const int VariantCount = 16;
        public const int SheetColumns = 4;
        public const int SheetRows = 4;

        public const int BottomLeft = 1, BottomRight = 2, TopLeft = 4, TopRight = 8, Full = 15;

        /// <summary>그리는 순서(아래 → 위). 앞쪽일수록 아래에 깔린다.</summary>
        private static readonly TileType[] drawOrder =
        {
            TileType.Water, TileType.Sand, TileType.Dirt, TileType.Grass,
            TileType.Stone, TileType.DungeonFloor, TileType.DungeonWall,
        };

        private static readonly int[] priority = BuildPriority();

        public static int Priority(TileType type) => priority[(int)type];

        /// <summary>
        /// 화면 칸 cell 의 모서리 타일 4개. 화면 칸 (x, y) 는 데이터 타일 (x, y) ~ (x+1, y+1) 사이에 걸치고
        /// 월드 위치는 (x + 0.5, y + 0.5) 부터 한 칸이다. 맵 밖은 가장 가까운 타일로 본다(가장자리가 잘리지 않게).
        /// </summary>
        public static void Corners(TileMapData map, Vector2Int cell, out TileType bl, out TileType br, out TileType tl, out TileType tr)
        {
            bl = Clamped(map, cell.x, cell.y);
            br = Clamped(map, cell.x + 1, cell.y);
            tl = Clamped(map, cell.x, cell.y + 1);
            tr = Clamped(map, cell.x + 1, cell.y + 1);
        }

        public static int MaskFor(TileType type, TileType bl, TileType br, TileType tl, TileType tr)
        {
            int m = 0;
            if (bl == type) m |= BottomLeft;
            if (br == type) m |= BottomRight;
            if (tl == type) m |= TopLeft;
            if (tr == type) m |= TopRight;
            return m;
        }

        private static TileType Clamped(TileMapData map, int x, int y)
        {
            x = Mathf.Clamp(x, 0, map.WidthInTiles - 1);
            y = Mathf.Clamp(y, 0, map.HeightInTiles - 1);
            return map.GetTile(new Vector2Int(x, y));
        }

        private static int[] BuildPriority()
        {
            var p = new int[TileTypeInfo.Count];
            for (int i = 0; i < drawOrder.Length; i++) p[(int)drawOrder[i]] = i + 1; // Void = 0
            return p;
        }
    }
}
