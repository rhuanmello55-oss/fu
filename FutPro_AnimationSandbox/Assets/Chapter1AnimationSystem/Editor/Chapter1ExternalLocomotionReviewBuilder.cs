#if UNITY_EDITOR
using System.IO; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.SceneManagement;
namespace FutPro.AnimationChapter1
{
    public static class Chapter1ExternalLocomotionReviewBuilder
    {
        const string ScenePath = "Assets/Chapter1AnimationSystem/Chapter1_ExternalLocomotionReview.unity";
        static readonly string[] Names = { "Soccer Idle.fbx", "Strike Foward Jog.fbx", "Run_sprint_Humanoid_Test.fbx", "Jog Strafe Right_Humanoid_Test.fbx", "Jog Backward Diagonal_Humanoid_Test.fbx" };
        [MenuItem("FUT PRO/Chapter 1/Build External Locomotion Review")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); scene.name = "Chapter1_ExternalLocomotionReview"; var root = new GameObject("External Locomotion Review"); root.AddComponent<AnimationEventBridge>(); var review = root.AddComponent<Chapter1ExternalLocomotionReviewRuntime>(); var so = new SerializedObject(review); so.FindProperty("playerPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Player.prefab"); var list = so.FindProperty("entries"); foreach (var name in Names) { var path = name.Contains(".fbx") && name.Contains("_Humanoid_Test") ? "Assets/ExternalAnimationTests/" + name : name.Contains(".fbx") ? (name == "Soccer Idle.fbx" || name == "Strike Foward Jog.fbx" ? "Assets/Game/Animations/Players/" + name : "Assets/ExternalAnimationTests/" + name) : ""; var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__")); if (!clip) { Debug.LogWarning("External review clip not found: " + path); continue; } list.arraySize++; var item = list.GetArrayElementAtIndex(list.arraySize - 1); item.FindPropertyRelative("fbx").stringValue = path.Replace("Assets/", ""); item.FindPropertyRelative("clip").objectReferenceValue = clip; } so.ApplyModifiedPropertiesWithoutUndo(); var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.name = "Review Floor"; floor.transform.localScale = new Vector3(3, 1, 3); var cam = new GameObject("Review Camera"); cam.tag = "MainCamera"; cam.AddComponent<Camera>(); var light = new GameObject("Review Key Light"); var l = light.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.2f; light.transform.rotation = Quaternion.Euler(40, -25, 0); EditorSceneManager.SaveScene(scene, ScenePath); Debug.Log("External locomotion review scene created: " + ScenePath); }
    }
}
#endif
