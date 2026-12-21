using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 모든 타일 그림을 텍스처 한 장에 모은 아틀라스. 청크 메시는 이 텍스처 하나만 쓰므로
    /// 화면 전체 지형이 머티리얼 하나로 그려진다.
    ///
    /// 지형 종류마다 칸 24개를 가진다.
    /// - 0~15: 듀얼 그리드 16종 (DualGrid 마스크 번호)
    /// - 16~23: 꽉 찬 칸의 바리에이션 최대 8종 (돌 무늬 다른 것 등). 마스크 15 칸에 위치별로 골라 쓴다.
    ///
    /// 그림이 없는 지형은 임시 그림을 만들어 채운다.
    /// 각 칸은 그림 주위에 1px 씩 가장자리 픽셀을 복사(extrude)해서 줌아웃 시 옆 칸 색이 번지는 것을 막는다.
    /// </summary>
    public sealed class TileAtlas
    {
        public const int MaxVariations = 8;
        private const int SlotsPerType = DualGrid.VariantCount + MaxVariations;

        private const int Padding = 1;
        private const int Size = TileGrid.PixelsPerTile;
        private const int Cell = Size + Padding * 2;
        private const int Columns = 32; // 아틀라스 한 줄의 칸 수

        public Texture2D Texture { get; }

        private readonly Rect[] uvRects;        // [type * SlotsPerType + slot]
        private readonly int[] variationCounts; // [type]

        private TileAtlas(Texture2D texture, Rect[] uvRects, int[] variationCounts)
        {
            Texture = texture;
            this.uvRects = uvRects;
            this.variationCounts = variationCounts;
        }

        /// <param name="dualGridSheets">TileType 순서의 듀얼 그리드 시트 (256x256 = 64px x 4열 x 4행, Read/Write).</param>
        /// <param name="variationSheets">TileType 순서의 바리에이션 줄 (가로 64px x N장, 세로 64px, N ≤ 8, Read/Write).</param>
        public static TileAtlas Build(Texture2D[] dualGridSheets, Texture2D[] variationSheets, int seed)
        {
            int types = TileTypeInfo.Count;
            int slots = types * SlotsPerType;
            int rows = Mathf.CeilToInt(slots / (float)Columns);

            var atlas = new Texture2D(Columns * Cell, rows * Cell, TextureFormat.RGBA32, false)
            {
                name = "TileAtlas",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            var dst = new Color32[atlas.width * atlas.height];
            var rects = new Rect[slots];
            var counts = new int[types];

            for (int t = 0; t < types; t++)
            {
                var type = (TileType)t;
                Color32[] sheet = Read(dualGridSheets, t, DualGrid.SheetColumns * Size, DualGrid.SheetRows * Size, "듀얼 그리드 시트");
                Color32[][] full = ReadVariations(variationSheets, t, seed);
                counts[t] = full.Length;

                for (int mask = 0; mask < DualGrid.VariantCount; mask++)
                {
                    Color32[] src = sheet != null ? CutSheetCell(sheet, mask) : PlaceholderTileArt.DualGridCell(full[0], mask);
                    Blit(dst, atlas.width, t * SlotsPerType + mask, src, rects, atlas);
                }

                for (int v = 0; v < MaxVariations; v++)
                    Blit(dst, atlas.width, t * SlotsPerType + DualGrid.VariantCount + v, full[v % full.Length], rects, atlas);
            }

            atlas.SetPixels32(dst);
            atlas.Apply(false, true);
            return new TileAtlas(atlas, rects, counts);
        }

        public Rect GetDualGridUV(TileType type, int mask)
        {
            return uvRects[(int)type * SlotsPerType + (mask & 15)];
        }

        /// <summary>꽉 찬 칸 바리에이션. 같은 위치면 항상 같은 그림이 나오도록 해시로 고른다.</summary>
        public Rect GetFullUV(TileType type, Vector2Int cell)
        {
            int count = variationCounts[(int)type];
            uint h = (uint)(cell.x * 73856093) ^ (uint)(cell.y * 19349663);
            h ^= h >> 13;
            h *= 0x5bd1e995;
            h ^= h >> 15;
            int v = (int)(h % (uint)count);
            return uvRects[(int)type * SlotsPerType + DualGrid.VariantCount + v];
        }

        private static void Blit(Color32[] dst, int dstWidth, int slot, Color32[] src, Rect[] rects, Texture2D atlas)
        {
            int ox = (slot % Columns) * Cell + Padding;
            int oy = (slot / Columns) * Cell + Padding;
            for (int y = -Padding; y < Size + Padding; y++)
            {
                int sy = Mathf.Clamp(y, 0, Size - 1);
                for (int x = -Padding; x < Size + Padding; x++)
                {
                    int sx = Mathf.Clamp(x, 0, Size - 1);
                    dst[(oy + y) * dstWidth + ox + x] = src[sy * Size + sx];
                }
            }
            rects[slot] = new Rect(ox / (float)atlas.width, oy / (float)atlas.height, Size / (float)atlas.width, Size / (float)atlas.height);
        }

        /// <summary>시트(위→아래 번호)에서 mask 번 칸을 잘라낸다. 텍스처 픽셀은 아래 줄이 0 이다.</summary>
        private static Color32[] CutSheetCell(Color32[] sheet, int mask)
        {
            int sheetW = DualGrid.SheetColumns * Size;
            int col = mask % DualGrid.SheetColumns;
            int row = mask / DualGrid.SheetColumns;
            int y0 = (DualGrid.SheetRows - 1 - row) * Size;
            var cell = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    cell[y * Size + x] = sheet[(y0 + y) * sheetW + col * Size + x];
            return cell;
        }

        private static Color32[][] ReadVariations(Texture2D[] sheets, int t, int seed)
        {
            Texture2D tex = sheets != null && t < sheets.Length ? sheets[t] : null;
            if (tex != null)
            {
                int n = tex.width / Size;
                if (tex.height == Size && tex.width % Size == 0 && n >= 1 && n <= MaxVariations && tex.isReadable)
                {
                    Color32[] all = tex.GetPixels32();
                    var result = new Color32[n][];
                    for (int v = 0; v < n; v++)
                    {
                        result[v] = new Color32[Size * Size];
                        for (int y = 0; y < Size; y++)
                            for (int x = 0; x < Size; x++)
                                result[v][y * Size + x] = all[y * tex.width + v * Size + x];
                    }
                    return result;
                }
                Debug.LogWarning($"[TileAtlas] {(TileType)t} 바리에이션 줄은 세로 {Size}px, 가로 {Size}px x 1~{MaxVariations}장, Read/Write 켜기여야 합니다. 임시 그림을 씁니다.", tex);
            }

            var placeholder = new Color32[4][];
            for (int v = 0; v < placeholder.Length; v++)
                placeholder[v] = PlaceholderTileArt.Generate((TileType)t, seed + v * 7919);
            return placeholder;
        }

        private static Color32[] Read(Texture2D[] textures, int index, int w, int h, string label)
        {
            if (textures == null || index >= textures.Length || textures[index] == null) return null;
            Texture2D tex = textures[index];
            if (tex.width == w && tex.height == h && tex.isReadable) return tex.GetPixels32();

            Debug.LogWarning($"[TileAtlas] {(TileType)index} {label}는 {w}x{h} 크기에 Read/Write 가 켜져 있어야 합니다. 임시 그림을 씁니다.", tex);
            return null;
        }
    }
}
