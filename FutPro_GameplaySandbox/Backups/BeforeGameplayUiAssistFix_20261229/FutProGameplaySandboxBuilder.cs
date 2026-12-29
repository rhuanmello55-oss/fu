#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FutPro.GameplaySandbox
{
    public static class FutProGameplaySandboxBuilder
    {
        const string ScenePath = "Assets/FutProGameplay/Scenes/FutPro_GameplayFoundation.unity";
        [MenuItem("FUT PRO/Gameplay Sandbox/Build Foundation Scene")]
        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); scene.name = "FutPro_GameplayFoundation";
            var root = new GameObject("FutPro Gameplay Foundation");
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule); player.name = "Temporary Player Representation (no locomotion clip)"; player.transform.position = new Vector3(0, 1, 0); player.transform.localScale = new Vector3(.55f, 1f, .55f); player.AddComponent<PlayerInputProvider>(); player.AddComponent<PlayerAttributes>(); player.AddComponent<VerticeAssistRuntime>(); var movement = player.AddComponent<PlayerMovementController>();
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere); ball.name = "Independent Ball Physics"; ball.transform.position = new Vector3(0, .22f, 1.3f); ball.transform.localScale = Vector3.one * .44f; var body = ball.AddComponent<Rigidbody>(); body.mass = .43f; body.linearDamping = .08f; body.angularDamping = .35f; var ballPhysics = ball.AddComponent<BallPhysicsController>();
            var possession = player.AddComponent<BallPossessionController>(); possession.ball = ballPhysics;
            var hud = root.AddComponent<GameplayTestHud>(); hud.player = movement; hud.possession = possession; hud.assist = player.GetComponent<VerticeAssistRuntime>(); hud.attributes = player.GetComponent<PlayerAttributes>();
            var ui = root.AddComponent<GameplaySandboxUi>(); ui.input = player.GetComponent<PlayerInputProvider>(); ui.assist = player.GetComponent<VerticeAssistRuntime>();
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.name = "Simple Grass Test Field"; floor.transform.localScale = new Vector3(5, 1, 5);
            var camera = new GameObject("Gameplay Follow Camera"); camera.tag = "MainCamera"; camera.transform.position = new Vector3(0, 6, -8); camera.transform.LookAt(new Vector3(0, 0, 1)); camera.AddComponent<Camera>(); var follow = camera.AddComponent<GameplayFollowCamera>(); follow.target = player.transform;
            var light = new GameObject("Gameplay Test Light"); var lamp = light.AddComponent<Light>(); lamp.type = LightType.Directional; lamp.intensity = 1.2f; light.transform.rotation = Quaternion.Euler(45, -30, 0);
            if (!AssetDatabase.IsValidFolder("Assets/FutProGameplay/Scenes")) AssetDatabase.CreateFolder("Assets/FutProGameplay", "Scenes"); EditorSceneManager.SaveScene(scene, ScenePath); Debug.Log("FutPro Gameplay Foundation scene built: " + ScenePath);
        }
    }
}
#endif
