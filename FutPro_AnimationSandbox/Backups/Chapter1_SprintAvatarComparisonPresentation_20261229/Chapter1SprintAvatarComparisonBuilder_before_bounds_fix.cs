#if UNITY_EDITOR
using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.SceneManagement;
namespace FutPro.AnimationChapter1
{
    public static class Chapter1SprintAvatarComparisonBuilder
    {
        const string ScenePath = "Assets/Chapter1AnimationSystem/Chapter1_SprintAvatarComparison.unity";
        [MenuItem("FUT PRO/Chapter 1/Build Sprint Avatar Comparison")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); scene.name = "Chapter1_SprintAvatarComparison"; var root = new GameObject("Sprint Avatar Comparison"); root.AddComponent<AnimationEventBridge>(); var driver = root.AddComponent<Chapter1SprintAvatarComparisonRuntime>(); var player = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Player.prefab"); var original = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ExternalAnimationTests/Run_sprint.fbx"); var originalClip = LoadClip("Assets/ExternalAnimationTests/Run_sprint.fbx"); var sprint = LoadClip("Assets/ExternalAnimationTests/Run_sprint_Humanoid_Test.fbx"); var jog = LoadClip("Assets/Game/Animations/Players/Strike Foward Jog.fbx"); var so = new SerializedObject(driver); var list = so.FindProperty("lanes"); Add(list, "A — Sprint original", "Run_sprint.fbx", original, originalClip, new Vector3(-2.45f, 0, 0)); Add(list, "B — Sprint retargetado no Player", "Run_sprint_Humanoid_Test.fbx", player, sprint, Vector3.zero); Add(list, "C — Jog de referência", "Strike Foward Jog.fbx", player, jog, new Vector3(2.45f, 0, 0)); so.ApplyModifiedPropertiesWithoutUndo(); var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.name = "Comparison Floor"; floor.transform.localScale = new Vector3(4, 1, 4); var cam = new GameObject("Comparison Camera"); cam.tag = "MainCamera"; cam.AddComponent<Camera>(); var light = new GameObject("Comparison Light"); var l = light.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.2f; light.transform.rotation = Quaternion.Euler(40, -25, 0); EditorSceneManager.SaveScene(scene, ScenePath); Debug.Log("Sprint Avatar comparison created: " + ScenePath); }
        static AnimationClip LoadClip(string path) { return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__")); }
        static void Add(SerializedProperty list, string label, string fbxName, GameObject prefab, AnimationClip clip, Vector3 position) { list.arraySize++; var item = list.GetArrayElementAtIndex(list.arraySize - 1); item.FindPropertyRelative("label").stringValue = label; item.FindPropertyRelative("fbxName").stringValue = fbxName; item.FindPropertyRelative("prefab").objectReferenceValue = prefab; item.FindPropertyRelative("clip").objectReferenceValue = clip; item.FindPropertyRelative("position").vector3Value = position; }
    }
}
#endif
