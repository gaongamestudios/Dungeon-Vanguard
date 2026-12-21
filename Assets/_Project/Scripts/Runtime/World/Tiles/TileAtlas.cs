using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 모든 타일 그림을 텍스처 한 장에 모은 아틀라스. 청크 메시는 이 텍스처 하나만 쓰므로
    /// 화면 전체 지형이 머티리얼 하나(드로우콜 배칭 가능)로 그려진다.
    ///
    /// 각 칸은 32px 그림 주위에 1px 씩 가장자리 픽셀을 복사(extrude)해서 34px 로 넣는다.
    /// 줌아웃 시 옆 칸 색이 번지는 현상(텍스처 블리딩)을 막기 위해서다.
    /// </summary>
    public sealed class TileAtlas
    {
        private const int Padding = 1;
        private const int Cell = TileGrid.PixelsPerTile + Padding * 2;

        public Texture2D Texture { get; }

        private readonly Rect[] uvRects;

        private TileAtlas(Texture2D texture, Rect[] uvRects)
        {
            Texture = texture;
            this.uvRects = uvRects;
        }

        /// <summary>TileType 순서대로 32x32 텍스처를 받아 아틀라스를 만든다. null 이면 임시 그림을 쓴다.</summary>
        public static TileAtlas Build(Texture2D[] tileTextures, int seed)
        {
            int count = TileTypeInfo.Count;
            int columns = Mathf.CeilToInt(Mathf.Sqrt(count));
            int rows = Mathf.CeilToInt(count / (float)columns);

            var atlas = new Texture2D(columns * Cell, rows * Cell, TextureFormat.RGBA32, false)
            {
                name = "TileAtlas",
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            atlas.SetPixels32(new Color32[atlas.width * atlas.height]);

            var rects = new Rect[count];
            const int size = TileGrid.PixelsPerTile;

            for (int i = 0; i < count; i++)
            {
                Color32[] src = ReadTile(tileTextures, i, seed);
                int ox = (i % columns) * Cell;
                int oy = (i / columns) * Cell;

                for (int y = -Padding; y < size + Padding; y++)
                {
                    int sy = Mathf.Clamp(y, 0, size - 1);
                    for (int x = -Padding; x < size + Padding; x++)
                    {
                        int sx = Mathf.Clamp(x, 0, size - 1);
                        atlas.SetPixel(ox + Padding + x, oy + Padding + y, src[sy * size + sx]);
                    }
                }

                rects[i] = new Rect(
                    (ox + Padding) / (float)atlas.width,
                    (oy + Padding) / (float)atlas.height,
                    size / (float)atlas.width,
                    size / (float)atlas.height);
            }

            atlas.Apply(false, true);
            return new TileAtlas(atlas, rects);
        }

        public Rect GetUV(TileType type)
        {
            int i = (int)type;
            return (uint)i < (uint)uvRects.Length ? uvRects[i] : uvRects[0];
        }

        private static Color32[] ReadTile(Texture2D[] textures, int index, int seed)
        {
            const int size = TileGrid.PixelsPerTile;
            if (textures != null && index < textures.Length && textures[index] != null)
            {
                Texture2D tex = textures[index];
                if (tex.width == size && tex.height == size && tex.isReadable)
                    return tex.GetPixels32();

                Debug.LogWarning($"[TileAtlas] {(TileType)index} 텍스처는 {size}x{size} 크기에 Read/Write 가 켜져 있어야 합니다. 임시 그림을 씁니다.", tex);
            }

            return PlaceholderTileArt.Generate((TileType)index, seed);
        }
    }
}
