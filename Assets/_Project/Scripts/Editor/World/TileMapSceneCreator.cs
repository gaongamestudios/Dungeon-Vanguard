using DungeonVanguard.CameraControl;
using DungeonVanguard.World.Tiles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DungeonVanguard.Editor.World
{
    /// <summary>메뉴: Dungeon Vanguard → 타일맵 테스트 씬 만들기</summary>
    public static class TileMapSceneCreator
    {
        private const string ScenePath = "Assets/_Project/Scenes/TileMapTest.unity";

        [MenuItem("Dungeon Vanguard/타일맵 테스트 씬 만들기")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
                !EditorUtility.DisplayDialog("타일맵 테스트 씬", $"{ScenePath} 가 이미 있습니다. 새로 만들어 덮어쓸까요?", "덮어쓰기", "취소"))
                return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.1f);
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 100f;
            camGo.AddComponent<AudioListener>();
            var controller = camGo.AddComponent<TopDownCameraController>();

            var mapGo = new GameObject("TileMap");
            var renderer = mapGo.AddComponent<TileMapRenderer>();
            var bootstrap = mapGo.AddComponent<TileMapBootstrap>();

            var so = new SerializedObject(bootstrap);
            so.FindProperty("tileMapRenderer").objectReferenceValue = renderer;
            so.FindProperty("cameraController").objectReferenceValue = controller;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[TileMap] 테스트 씬을 만들었습니다: {ScenePath}. Play 를 누르면 맵이 생성됩니다.");
        }
    }
}
