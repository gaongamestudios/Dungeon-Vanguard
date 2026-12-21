using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 실제 아트가 나오기 전까지 쓰는 64x64 임시 타일 그림을 코드로 만든다.
    /// pixelcore 로 만든 타일이 준비되면 TileMapRenderer 의 Tile Textures 에 넣으면 대체된다.
    /// </summary>
    public static class PlaceholderTileArt
    {
        public static Color32[] Generate(TileType type, int seed)
        {
            const int size = TileGrid.PixelsPerTile;
            var pixels = new Color32[size * size];
            var rng = new System.Random(seed * 31 + (int)type);

            Color32 baseColor, darkColor, lightColor;
            float speckle;
            switch (type)
            {
                case TileType.Grass:        baseColor = Hex(0x5A8F3C); darkColor = Hex(0x467530); lightColor = Hex(0x74A84A); speckle = 0.18f; break;
                case TileType.Dirt:         baseColor = Hex(0x8A6440); darkColor = Hex(0x6F4F31); lightColor = Hex(0x9E7650); speckle = 0.15f; break;
                case TileType.Sand:         baseColor = Hex(0xD8C48A); darkColor = Hex(0xC2AD73); lightColor = Hex(0xE8D8A4); speckle = 0.10f; break;
                case TileType.Water:        baseColor = Hex(0x3A6EA5); darkColor = Hex(0x2F5C8C); lightColor = Hex(0x5B8FC4); speckle = 0.06f; break;
                case TileType.Stone:        baseColor = Hex(0x7D7D82); darkColor = Hex(0x626268); lightColor = Hex(0x97979C); speckle = 0.14f; break;
                case TileType.DungeonFloor: baseColor = Hex(0x4A4350); darkColor = Hex(0x3A3440); lightColor = Hex(0x5A5262); speckle = 0.05f; break;
                case TileType.DungeonWall:  baseColor = Hex(0x2B2530); darkColor = Hex(0x1E1A22); lightColor = Hex(0x3D3545); speckle = 0.05f; break;
                default:                    baseColor = Hex(0x000000); darkColor = baseColor; lightColor = baseColor; speckle = 0f; break;
            }

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Color32 c = baseColor;
                    double r = rng.NextDouble();
                    if (r < speckle * 0.5) c = darkColor;
                    else if (r < speckle) c = lightColor;
                    pixels[y * size + x] = c;
                }
            }

            int u = size / 32; // 32px 기준으로 그린 무늬를 크기에 맞춰 늘린다
            switch (type)
            {
                case TileType.Water:
                    // 잔물결 두 줄
                    for (int x = 4 * u; x < 14 * u; x++) pixels[22 * u * size + x] = lightColor;
                    for (int x = 18 * u; x < 28 * u; x++) pixels[10 * u * size + x] = lightColor;
                    break;
                case TileType.DungeonFloor:
                    // 돌판 4장으로 나눈 줄눈
                    for (int i = 0; i < size; i++)
                    {
                        pixels[0 * size + i] = darkColor;
                        pixels[(size / 2) * size + i] = darkColor;
                        pixels[i * size + 0] = darkColor;
                        pixels[i * size + size / 2] = darkColor;
                    }
                    break;
                case TileType.DungeonWall:
                    // 벽돌 무늬
                    int brick = 8 * u;
                    for (int y = 0; y < size; y += brick)
                        for (int x = 0; x < size; x++)
                            pixels[y * size + x] = lightColor;
                    for (int y = 0; y < size; y++)
                    {
                        int offset = ((y / brick) % 2) * brick;
                        for (int x = offset; x < size; x += brick * 2)
                            pixels[y * size + x] = lightColor;
                    }
                    break;
            }

            return pixels;
        }

        /// <summary>
        /// 꽉 찬 타일 그림에서 듀얼 그리드 마스크에 해당하는 사분면만 남긴 임시 그림.
        /// 사분면 모서리는 2px 깎아서 경계가 계단처럼 보이지 않게 한다.
        /// </summary>
        public static Color32[] DualGridCell(Color32[] full, int mask)
        {
            const int size = TileGrid.PixelsPerTile;
            const int half = size / 2;
            var result = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int bit = (y < half ? 0 : 2) + (x < half ? 0 : 1); // 0 BL, 1 BR, 2 TL, 3 TR
                    if ((mask & (1 << bit)) == 0) continue;

                    // 이웃 사분면이 비어 있으면 경계에서 살짝 안쪽으로 둥글게
                    bool hasH = (mask & (1 << (bit ^ 1))) != 0;
                    bool hasV = (mask & (1 << (bit ^ 2))) != 0;
                    int dx = x < half ? half - 1 - x : x - half;
                    int dy = y < half ? half - 1 - y : y - half;
                    if (!hasH && !hasV && dx < 2 && dy < 2) continue;

                    result[y * size + x] = full[y * size + x];
                }
            }
            return result;
        }

        private static Color32 Hex(int rgb)
        {
            return new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }
    }
}
