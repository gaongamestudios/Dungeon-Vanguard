using DungeonVanguard.CameraControl;
using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// 테스트 씬용 시작점. 맵을 생성해서 렌더러에 연결하고, 카메라를 맵 가운데로 옮긴다.
    ///
    /// 디버그 조작:
    /// - 마우스를 올린 타일에 테두리 표시
    /// - 숫자키 1~7 로 타일 종류 선택, 왼쪽 클릭(드래그)으로 칠하기
    /// </summary>
    public sealed class TileMapBootstrap : MonoBehaviour
    {
        [Header("맵")]
        [Tooltip("가로 청크 수. 1청크 = 32타일.")]
        [SerializeField, Min(1)] private int chunksX = 8;
        [Tooltip("세로 청크 수. 1청크 = 32타일.")]
        [SerializeField, Min(1)] private int chunksY = 8;
        [SerializeField] private int seed = 12345;
        [SerializeField] private bool randomSeed;

        [Header("참조")]
        [SerializeField] private TileMapRenderer tileMapRenderer;
        [SerializeField] private TopDownCameraController cameraController;

        [Header("디버그")]
        [SerializeField] private bool enablePainting = true;

        private TileMapData map;
        private TileType brush = TileType.DungeonFloor;
        private LineRenderer hover;

        public TileMapData Map => map;

        private void Start()
        {
            if (randomSeed) seed = Random.Range(int.MinValue, int.MaxValue);

            float t = Time.realtimeSinceStartup;
            map = new TileMapData(chunksX, chunksY, seed);
            WorldGenerator.Generate(map);
            tileMapRenderer.Bind(map);
            Debug.Log($"[TileMap] {map.WidthInTiles}x{map.HeightInTiles} 타일 ({chunksX}x{chunksY} 청크), 시드 {seed}, " +
                      $"{(Time.realtimeSinceStartup - t) * 1000f:F0}ms");

            if (cameraController != null)
            {
                cameraController.SetBounds(new RectInt(0, 0, map.WidthInTiles, map.HeightInTiles));
                cameraController.CenterOn(new Vector2(map.WidthInTiles, map.HeightInTiles) * (TileGrid.TileWorldSize * 0.5f));
            }

            hover = CreateHoverOutline();
        }

        private void Update()
        {
            if (map == null || cameraController == null) return;

            Vector3 world = cameraController.Camera.ScreenToWorldPoint(InputCompat.PointerPosition());
            Vector2Int tile = TileGrid.WorldToTile(world);
            bool inside = map.InBounds(tile);

            hover.enabled = inside;
            if (inside)
            {
                float s = TileGrid.TileWorldSize;
                Vector3 o = new Vector3(tile.x * s, tile.y * s, -0.1f);
                hover.SetPosition(0, o);
                hover.SetPosition(1, o + new Vector3(0f, s, 0f));
                hover.SetPosition(2, o + new Vector3(s, s, 0f));
                hover.SetPosition(3, o + new Vector3(s, 0f, 0f));
                hover.widthMultiplier = cameraController.Camera.orthographicSize * 0.006f;
            }

            if (!enablePainting) return;

            int key = InputCompat.NumberKeyDown();
            if (key >= 1 && key < TileTypeInfo.Count)
            {
                brush = (TileType)key;
                Debug.Log($"[TileMap] 붓: {TileTypeInfo.DisplayName(brush)}");
            }

            if (inside && InputCompat.MouseHeld(0))
                map.SetTile(tile, brush);
        }

        private LineRenderer CreateHoverOutline()
        {
            var go = new GameObject("Hover Outline");
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.loop = true;
            lr.positionCount = 4;
            lr.numCornerVertices = 0;
            lr.startColor = lr.endColor = new Color(1f, 1f, 1f, 0.9f);
            lr.sortingOrder = 100;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader != null) lr.sharedMaterial = new Material(shader) { name = "Hover (auto)" };
            lr.enabled = false;
            return lr;
        }
    }
}
