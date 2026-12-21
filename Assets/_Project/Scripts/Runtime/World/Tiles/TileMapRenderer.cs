using System.Collections.Generic;
using UnityEngine;

namespace DungeonVanguard.World.Tiles
{
    /// <summary>
    /// TileMapData 를 청크 메시로 화면에 그린다. 청크마다 자식 GameObject 하나(MeshFilter + MeshRenderer).
    /// 타일이 바뀌면 그 청크만 LateUpdate 에서 다시 만든다.
    ///
    /// 나중에 ECS 로 옮길 때는 이 클래스만 Entities Graphics 기반 시스템으로 바꾸고 TileMapData 는 그대로 둔다.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TileMapRenderer : MonoBehaviour
    {
        [Tooltip("지형별 듀얼 그리드 시트 (TileType 순서, 256x256 = 64px 4x4칸, Read/Write 켜기). 비어 있으면 임시 그림.")]
        [SerializeField] private Texture2D[] dualGridSheets = new Texture2D[TileTypeInfo.Count];

        [Tooltip("지형별 꽉 찬 칸 바리에이션 줄 (TileType 순서, 세로 64px, 가로 64px x 1~8장, Read/Write 켜기). 비어 있으면 임시 그림.")]
        [SerializeField] private Texture2D[] variationSheets = new Texture2D[TileTypeInfo.Count];

        [Tooltip("비워 두면 렌더 파이프라인에 맞는 기본 셰이더로 자동 생성한다.")]
        [SerializeField] private Material materialOverride;

        [SerializeField] private int sortingOrder = -100;

        private TileMapData map;
        private TileAtlas atlas;
        private Material material;
        private readonly ChunkMeshBuilder builder = new ChunkMeshBuilder();
        private readonly Dictionary<Vector2Int, Mesh> chunkMeshes = new Dictionary<Vector2Int, Mesh>();
        private readonly Queue<Vector2Int> pending = new Queue<Vector2Int>();

        public TileMapData Map => map;

        public void Bind(TileMapData data)
        {
            Unbind();
            map = data;
            EnsureResources();

            for (int y = 0; y < map.ChunksY; y++)
            {
                for (int x = 0; x < map.ChunksX; x++)
                {
                    var chunk = new Vector2Int(x, y);
                    CreateChunkObject(chunk);
                    builder.Build(chunkMeshes[chunk], map, chunk, atlas);
                    map.ClearDirty(chunk);
                }
            }

            map.ChunkChanged += OnChunkChanged;
        }

        private void LateUpdate()
        {
            RebuildPending();
        }

        private void OnDestroy()
        {
            Unbind();
            if (atlas != null) Destroy(atlas.Texture);
            if (material != null && material != materialOverride) Destroy(material);
        }

        private void OnChunkChanged(Vector2Int chunk) => pending.Enqueue(chunk);

        private void RebuildPending()
        {
            if (map == null) return;
            while (pending.Count > 0)
            {
                Vector2Int chunk = pending.Dequeue();
                if (!map.IsDirty(chunk)) continue;
                builder.Build(chunkMeshes[chunk], map, chunk, atlas);
                map.ClearDirty(chunk);
            }
        }

        private void EnsureResources()
        {
            if (atlas == null)
                atlas = TileAtlas.Build(dualGridSheets, variationSheets, 0);

            if (material == null)
            {
                material = materialOverride != null ? materialOverride : CreateDefaultMaterial();
            }
            material.mainTexture = atlas.Texture;
        }

        private static Material CreateDefaultMaterial()
        {
            // 듀얼 그리드는 겹쳐 그리므로 알파 블렌딩되는 스프라이트 셰이더를 쓴다. URP 2D, 빌트인 순서. 빌드에 포함하려면 materialOverride 에 머티리얼을 넣어 두는 것이 안전하다.
            string[] candidates =
            {
                "Universal Render Pipeline/2D/Sprite-Unlit-Default",
                "Sprites/Default",
                "Unlit/Transparent",
            };
            foreach (string name in candidates)
            {
                Shader shader = Shader.Find(name);
                if (shader != null)
                    return new Material(shader) { name = "TileMap (auto)" };
            }

            Debug.LogError("[TileMapRenderer] 쓸 수 있는 셰이더를 찾지 못했습니다. Material Override 를 지정해 주세요.");
            return new Material(Shader.Find("Hidden/InternalErrorShader"));
        }

        private void CreateChunkObject(Vector2Int chunk)
        {
            var go = new GameObject($"Chunk {chunk.x},{chunk.y}");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(
                chunk.x * TileGrid.ChunkSize * TileGrid.TileWorldSize,
                chunk.y * TileGrid.ChunkSize * TileGrid.TileWorldSize,
                0f);

            var mesh = new Mesh { name = go.name };
            mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;

            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = material;
            mr.sortingOrder = sortingOrder;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;

            chunkMeshes[chunk] = mesh;
        }

        private void Unbind()
        {
            if (map != null) map.ChunkChanged -= OnChunkChanged;
            map = null;
            pending.Clear();

            foreach (Mesh mesh in chunkMeshes.Values)
                if (mesh != null) Destroy(mesh);
            chunkMeshes.Clear();

            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);
        }
    }
}
