using DungeonVanguard.World.Tiles;
using UnityEngine;

namespace DungeonVanguard.CameraControl
{
    /// <summary>
    /// 탑뷰 직교 카메라. WASD/방향키로 이동(Shift = 빠르게), 마우스 휠로 줌, 가운데 버튼 드래그로 이동.
    ///
    /// 줌은 "화면 픽셀 : 아트 픽셀" 배율 단계로 움직인다. 1, 2, 3 처럼 정수 배율이면 픽셀아트가 뭉개지지 않는다.
    /// 1 미만은 콜로니 전체를 내려다보는 전략 시점용이다.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class TopDownCameraController : MonoBehaviour
    {
        [SerializeField] private float[] zoomSteps = { 0.25f, 0.5f, 1f, 2f, 3f, 4f };
        [SerializeField] private int zoomIndex = 3;
        [SerializeField] private float panSpeedTilesPerSecond = 20f;
        [SerializeField] private float fastMultiplier = 3f;

        [Tooltip("이동 가능 영역 (타일 단위). 크기가 0 이면 제한 없음.")]
        [SerializeField] private RectInt bounds;

        private Camera cam;
        private Vector2 dragOriginWorld;
        private bool dragging;
        private int lastScreenHeight;

        public Camera Camera => cam;

        public void SetBounds(RectInt tileBounds) => bounds = tileBounds;

        public void CenterOn(Vector2 world)
        {
            transform.position = new Vector3(world.x, world.y, transform.position.z);
            Clamp();
        }

        private void Awake()
        {
            cam = GetComponent<Camera>();
            cam.orthographic = true;
            zoomIndex = Mathf.Clamp(zoomIndex, 0, zoomSteps.Length - 1);
            ApplyZoom();
        }

        private void Update()
        {
            if (Screen.height != lastScreenHeight) ApplyZoom();

            float scroll = InputCompat.Scroll();
            if (scroll != 0f)
            {
                int next = Mathf.Clamp(zoomIndex + (int)scroll, 0, zoomSteps.Length - 1);
                if (next != zoomIndex)
                {
                    // 마우스 아래 지점이 줌 후에도 같은 자리에 있도록 보정
                    Vector3 before = cam.ScreenToWorldPoint(InputCompat.PointerPosition());
                    zoomIndex = next;
                    ApplyZoom();
                    Vector3 after = cam.ScreenToWorldPoint(InputCompat.PointerPosition());
                    transform.position += new Vector3(before.x - after.x, before.y - after.y, 0f);
                }
            }

            Vector2 move = InputCompat.Move();
            if (move != Vector2.zero)
            {
                float speed = panSpeedTilesPerSecond * TileGrid.TileWorldSize / zoomSteps[zoomIndex];
                if (InputCompat.FastModifier()) speed *= fastMultiplier;
                transform.position += (Vector3)(move.normalized * (speed * Time.unscaledDeltaTime));
            }

            Vector2 pointerWorld = cam.ScreenToWorldPoint(InputCompat.PointerPosition());
            if (InputCompat.MouseHeld(2))
            {
                if (!dragging)
                {
                    dragging = true;
                    dragOriginWorld = pointerWorld;
                }
                else
                {
                    Vector2 delta = dragOriginWorld - pointerWorld;
                    transform.position += new Vector3(delta.x, delta.y, 0f);
                }
            }
            else
            {
                dragging = false;
            }

            Clamp();
        }

        private void ApplyZoom()
        {
            // 화면 세로 픽셀 / (아트 PPU * 배율) = 화면에 보이는 세로 유닛 수
            lastScreenHeight = Screen.height;
            float zoom = zoomSteps[zoomIndex];
            cam.orthographicSize = Screen.height / (2f * TileGrid.PixelsPerTile * zoom) * TileGrid.TileWorldSize;
        }

        private void Clamp()
        {
            if (bounds.width <= 0 || bounds.height <= 0) return;
            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, bounds.xMin * TileGrid.TileWorldSize, bounds.xMax * TileGrid.TileWorldSize);
            p.y = Mathf.Clamp(p.y, bounds.yMin * TileGrid.TileWorldSize, bounds.yMax * TileGrid.TileWorldSize);
            transform.position = p;
        }
    }
}
