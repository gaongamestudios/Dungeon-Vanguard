using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 시드 기반 지형 생성 (임시 버전). 같은 시드면 항상 같은 맵이 나오므로
    /// 멀티플레이에서는 시드만 보내고 각자 생성한 뒤, 바뀐 청크만 동기화하면 된다.
    /// </summary>
    public static class WorldGenerator
    {
        public static void Generate(TileMapData map)
        {
            // 시드로 노이즈 좌표를 흩어서 시드마다 다른 지형이 나오게 한다.
            var rng = new System.Random(map.Seed);
            float ox = rng.Next(-100000, 100000);
            float oy = rng.Next(-100000, 100000);
            float mx = rng.Next(-100000, 100000);
            float my = rng.Next(-100000, 100000);

            int w = map.WidthInTiles;
            int h = map.HeightInTiles;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float height = Fbm(x + ox, y + oy, 0.02f);
                    float moisture = Fbm(x + mx, y + my, 0.035f);
                    map.SetTile(new Vector2Int(x, y), Classify(height, moisture));
                }
            }

            CarveDungeonEntrance(map, rng);
        }

        private static TileType Classify(float height, float moisture)
        {
            if (height < 0.32f) return TileType.Water;
            if (height < 0.37f) return TileType.Sand;
            if (height > 0.72f) return TileType.Stone;
            if (moisture < 0.38f) return TileType.Dirt;
            return TileType.Grass;
        }

        /// <summary>맵 중앙 근처에 작은 던전 방 하나를 판다 (던전 타일 확인용).</summary>
        private static void CarveDungeonEntrance(TileMapData map, System.Random rng)
        {
            const int roomW = 9, roomH = 7;
            int cx = map.WidthInTiles / 2 + rng.Next(-8, 9);
            int cy = map.HeightInTiles / 2 + rng.Next(-8, 9);
            int x0 = cx - roomW / 2, y0 = cy - roomH / 2;

            for (int y = -1; y <= roomH; y++)
            {
                for (int x = -1; x <= roomW; x++)
                {
                    bool edge = x == -1 || y == -1 || x == roomW || y == roomH;
                    map.SetTile(new Vector2Int(x0 + x, y0 + y), edge ? TileType.DungeonWall : TileType.DungeonFloor);
                }
            }

            // 입구
            map.SetTile(new Vector2Int(x0 + roomW / 2, y0 - 1), TileType.DungeonFloor);
        }

        private static float Fbm(float x, float y, float frequency)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            for (int octave = 0; octave < 4; octave++)
            {
                sum += Mathf.PerlinNoise(x * frequency, y * frequency) * amp;
                norm += amp;
                amp *= 0.5f;
                frequency *= 2f;
            }
            return sum / norm;
        }
    }
}
