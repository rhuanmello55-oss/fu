#if UNITY_EDITOR
using System.IO; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.SceneManagement;
namespace FutPro.AnimationChapter1
{
    public static class Chapter1LabBuilder
    {
        const string ScenePath = "Assets/Chapter1AnimationSystem/Chapter1_AnimationLab.unity";
        [MenuItem("FUT PRO/Chapter 1/Build Independent Animation Lab")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); scene.name = "Chapter1_AnimationLab"; var root = new GameObject("Chapter1 Animation Lab"); root.AddComponent<AnimationEventBridge>(); var lab = root.AddComponent<Chapter1AnimationLabRuntime>();
            var so = new SerializedObject(lab); so.FindProperty("playerPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Player.prefab"); so.FindProperty("goalkeeperPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Goalkeeper.prefab"); var list = so.FindProperty("clips"); var files = Directory.GetFiles(Path.Combine(Application.dataPath, "Game/Animations/Players"), "*.fbx").OrderBy(x => x).ToArray(); foreach (var file in files) { var asset = "Assets" + file.Substring(Application.dataPath.Length).Replace('\\', '/'); var clip = AssetDatabase.LoadAllAssetsAtPath(asset).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__")); if (!clip) continue; list.arraySize++; var item = list.GetArrayElementAtIndex(list.arraySize - 1); item.FindPropertyRelative("category").stringValue = file.ToLowerInvariant().Contains("goalkeeper") || file.ToLowerInvariant().Contains("goalie") ? "GOLEIRO" : "JOGADOR"; item.FindPropertyRelative("sourceFbx").stringValue = Path.GetFileName(file); item.FindPropertyRelative("clip").objectReferenceValue = clip; } so.ApplyModifiedPropertiesWithoutUndo();
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.name = "Lab Floor"; floor.transform.localScale = new Vector3(5, 1, 5);
            var cam = new GameObject("Lab Camera"); cam.tag = "MainCamera"; cam.AddComponent<Camera>(); cam.transform.position = new Vector3(0, 2.2f, 7); cam.transform.LookAt(Vector3.up);
            var light = new GameObject("Lab Key Light"); var l = light.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.2f; light.transform.rotation = Quaternion.Euler(40, -25, 0);
            EditorSceneManager.SaveScene(scene, ScenePath); Debug.Log("Independent Chapter 1 lab created: " + ScenePath);
        }
    }
}
#endif
