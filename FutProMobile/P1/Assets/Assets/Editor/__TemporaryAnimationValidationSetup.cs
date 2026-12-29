using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FutPro.Editor
{
    public static class TemporaryAnimationValidationSetup
    {
        const string ScenePath = "Assets/__TemporaryAnimationValidation22.unity";

        [MenuItem("FUT PRO/Temporary Animation Validation 22/Open Test Scene")]
        public static void OpenTestScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            lightObject.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
            new GameObject("Animation Validation Harness").AddComponent<TemporaryAnimationValidationHarness>();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.Refresh();
        }
    }
}
