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
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule); player.name = "Temporary Player Representation (no locomotion clip)"; player.transform.position = new Vector3(0, 1, 0); player.transform.localScale = new Vector3(.55f, 1f, .55f); player.GetComponent<Renderer>().enabled = false; player.AddComponent<PlayerInputProvider>(); player.AddComponent<PlayerAttributes>(); player.AddComponent<VerticeAssistRuntime>(); var movement = player.AddComponent<PlayerMovementController>(); BuildTemporaryPlayerVisual(player.transform);
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere); ball.name = "Independent Ball Physics"; ball.transform.position = new Vector3(0, .22f, 1.3f); ball.transform.localScale = Vector3.one * .44f; ball.GetComponent<Renderer>().sharedMaterial = Material("Ball", new Color(.95f, .95f, .95f)); var body = ball.AddComponent<Rigidbody>(); body.mass = .43f; body.linearDamping = .08f; body.angularDamping = .35f; var ballPhysics = ball.AddComponent<BallPhysicsController>();
            var possession = player.AddComponent<BallPossessionController>(); possession.ball = ballPhysics;
            var hud = root.AddComponent<GameplayTestHud>(); hud.player = movement; hud.possession = possession; hud.assist = player.GetComponent<VerticeAssistRuntime>(); hud.attributes = player.GetComponent<PlayerAttributes>();
            var ui = root.AddComponent<GameplaySandboxUi>(); ui.input = player.GetComponent<PlayerInputProvider>();
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.name = "Simple Grass Test Field"; floor.transform.localScale = new Vector3(5, 1, 5); floor.GetComponent<Renderer>().sharedMaterial = Material("Grass", new Color(.08f, .32f, .10f));
            RenderSettings.ambientLight = new Color(.42f, .46f, .5f); RenderSettings.ambientIntensity = .8f;
            var camera = new GameObject("Gameplay Follow Camera"); camera.tag = "MainCamera"; camera.transform.position = new Vector3(0, 5.2f, -7.5f); camera.transform.LookAt(new Vector3(0, 1f, 1)); var cameraComponent = camera.AddComponent<Camera>(); cameraComponent.fieldOfView = 48f; var follow = camera.AddComponent<GameplayFollowCamera>(); follow.target = player.transform; follow.offset = new Vector3(0, 5.2f, -7.5f);
            var light = new GameObject("Gameplay Test Light"); var lamp = light.AddComponent<Light>(); lamp.type = LightType.Directional; lamp.intensity = 1.6f; lamp.color = new Color(1f, .96f, .88f); light.transform.rotation = Quaternion.Euler(45, -30, 0);
            if (!AssetDatabase.IsValidFolder("Assets/FutProGameplay/Scenes")) AssetDatabase.CreateFolder("Assets/FutProGameplay", "Scenes"); EditorSceneManager.SaveScene(scene, ScenePath); Debug.Log("FutPro Gameplay Foundation scene built: " + ScenePath);
        }
        static Material Material(string name, Color color) { var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"); var material = new Material(shader) { name = name, color = color }; return material; }
        static void BuildTemporaryPlayerVisual(Transform parent) { var jersey = Material("Temporary Player Jersey", new Color(.05f, .22f, .75f)); var skin = Material("Temporary Player Skin", new Color(.72f, .38f, .2f)); var shorts = Material("Temporary Player Shorts", new Color(.04f, .05f, .08f)); var head = Part(PrimitiveType.Sphere, "Temporary Head", parent, new Vector3(0, 1.02f, 0), new Vector3(.34f, .34f, .34f), skin); var torso = Part(PrimitiveType.Capsule, "Temporary Torso", parent, new Vector3(0, .42f, 0), new Vector3(.42f, .58f, .28f), jersey); Part(PrimitiveType.Cube, "Temporary Shorts", parent, new Vector3(0, -.08f, 0), new Vector3(.55f, .22f, .32f), shorts); Part(PrimitiveType.Capsule, "Temporary Left Leg", parent, new Vector3(-.17f, -.43f, 0), new Vector3(.14f, .52f, .14f), skin); Part(PrimitiveType.Capsule, "Temporary Right Leg", parent, new Vector3(.17f, -.43f, 0), new Vector3(.14f, .52f, .14f), skin); var leftArm = Part(PrimitiveType.Capsule, "Temporary Left Arm", parent, new Vector3(-.32f, .38f, 0), new Vector3(.12f, .48f, .12f), jersey); leftArm.transform.localRotation = Quaternion.Euler(0, 0, 18); var rightArm = Part(PrimitiveType.Capsule, "Temporary Right Arm", parent, new Vector3(.32f, .38f, 0), new Vector3(.12f, .48f, .12f), jersey); rightArm.transform.localRotation = Quaternion.Euler(0, 0, -18); }
        static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material) { var part = GameObject.CreatePrimitive(type); part.name = name; part.transform.SetParent(parent, false); part.transform.localPosition = position; part.transform.localScale = scale; part.GetComponent<Renderer>().sharedMaterial = material; Object.DestroyImmediate(part.GetComponent<Collider>()); return part; }
    }
}
#endif
