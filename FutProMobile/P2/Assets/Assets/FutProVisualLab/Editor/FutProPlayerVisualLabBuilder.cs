#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace FutPro.VisualLab
{
    public static class FutProPlayerVisualLabBuilder
    {
        const string ScenePath = "Assets/FutProVisualLab/Scenes/FutPro_PlayerVisualLab.unity";
        [MenuItem("FUT PRO/Visual Lab/Build Player Visual Lab")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); scene.name = "FutPro_PlayerVisualLab";
            var root = new GameObject("FutPro Player Visual Lab"); var runtime = root.AddComponent<FutProPlayerVisualLabRuntime>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/FutProVisualLab/Source/Player.prefab"); var idle = AssetDatabase.LoadAllAssetsAtPath("Assets/FutProVisualLab/Source/Soccer Idle.fbx").OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
            var so = new SerializedObject(runtime); so.FindProperty("playerPrefab").objectReferenceValue = prefab; so.FindProperty("idleClip").objectReferenceValue = idle; so.ApplyModifiedPropertiesWithoutUndo();
            var background = GameObject.CreatePrimitive(PrimitiveType.Plane); background.name = "Neutral Presentation Floor"; background.transform.localScale = new Vector3(3, 1, 3); var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")); mat.color = new Color(.16f, .18f, .22f); background.GetComponent<Renderer>().sharedMaterial = mat;
            var camera = new GameObject("Visual Lab Camera"); camera.tag = "MainCamera"; camera.AddComponent<Camera>();
            var light = new GameObject("Visual Lab Key Light"); var lamp = light.AddComponent<Light>(); lamp.type = LightType.Directional; lamp.intensity = 1.4f; lamp.transform.rotation = Quaternion.Euler(35, -25, 0); RenderSettings.ambientLight = new Color(.35f, .38f, .43f); RenderSettings.ambientIntensity = .8f;
            if (!AssetDatabase.IsValidFolder("Assets/FutProVisualLab/Scenes")) AssetDatabase.CreateFolder("Assets/FutProVisualLab", "Scenes"); EditorSceneManager.SaveScene(scene, ScenePath); Debug.Log("Player Visual Lab built: " + ScenePath);
        }
    }
}
#endif
