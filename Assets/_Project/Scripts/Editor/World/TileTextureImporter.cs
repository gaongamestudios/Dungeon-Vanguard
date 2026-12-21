using DungeonVanguard.World.Tiles;
using UnityEditor;

namespace DungeonVanguard.Editor.World
{
    /// <summary>
    /// Assets/_Project/Art/Sprites/Tiles/ 아래에 넣은 이미지를 타일용 설정으로 자동 임포트한다.
    /// PPU 64, Point 필터, 압축 없음, 밉맵 없음, Read/Write 켜기 (아틀라스로 합치기 위해 필요).
    /// 처음 임포트할 때만 적용하므로, 이후 인스펙터에서 바꾼 값은 유지된다.
    /// </summary>
    public sealed class TileTextureImporter : AssetPostprocessor
    {
        private const string TileFolder = "Assets/_Project/Art/Sprites/Tiles/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(TileFolder)) return;
            if (!assetImporter.importSettingsMissing) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = TileGrid.PixelsPerTile;
            importer.filterMode = UnityEngine.FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.isReadable = true;
            importer.wrapMode = UnityEngine.TextureWrapMode.Clamp;
        }
    }
}
