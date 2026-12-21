namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 지형 타일 종류. 타일 하나당 1바이트로 저장된다(청크 하나 = 1KB).
    /// 값은 저장 파일과 네트워크 패킷에 그대로 들어가므로, 이미 있는 값의 번호는 바꾸지 말고 뒤에 추가만 한다.
    /// </summary>
    public enum TileType : byte
    {
        Void = 0,
        Grass = 1,
        Dirt = 2,
        Sand = 3,
        Water = 4,
        Stone = 5,
        DungeonFloor = 6,
        DungeonWall = 7,
    }

    public static class TileTypeInfo
    {
        /// <summary>정의된 타일 종류 수 (아틀라스 칸 수).</summary>
        public const int Count = 8;

        /// <summary>사람이 걸어서 지나갈 수 있는지. 길찾기에서 쓴다.</summary>
        public static bool IsWalkable(TileType type)
        {
            switch (type)
            {
                case TileType.Void:
                case TileType.Water:
                case TileType.DungeonWall:
                    return false;
                default:
                    return true;
            }
        }

        public static string DisplayName(TileType type)
        {
            switch (type)
            {
                case TileType.Grass: return "풀";
                case TileType.Dirt: return "흙";
                case TileType.Sand: return "모래";
                case TileType.Water: return "물";
                case TileType.Stone: return "바위";
                case TileType.DungeonFloor: return "던전 바닥";
                case TileType.DungeonWall: return "던전 벽";
                default: return "없음";
            }
        }
    }
}
