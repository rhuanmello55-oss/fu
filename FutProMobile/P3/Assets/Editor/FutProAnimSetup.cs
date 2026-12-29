using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace FutPro.Editor
{
    public static class FutProAnimSetup
    {
        static readonly (string file, bool loop)[] Clips =
        {
            ("Soccer Idle.fbx", true),
            ("Offensive Idle.fbx", true),
            ("Strike Foward Jog.fbx", true),
            ("Dribble.fbx", true),
            ("Kick Soccerball.fbx", false),
            ("Soccer Pass.fbx", false),
            ("Soccer Tackle.fbx", false),
            ("Receive Soccerball.fbx", false),
            ("Header Soccerball.fbx", false),
            ("Goalkeeper Idle.fbx", true),
            ("Goalkeeper Catch.fbx", false),
            ("Goalkeeper Diving Save.fbx", false),
            ("Goalkeeper Sidestep.fbx", true),
            ("Goalkeeper Body Block.fbx", false),
            ("Goalie Throw.fbx", false),
            ("Standing Up.fbx", false)
        };

        [MenuItem("FUT PRO/Preparar animações")]
        public static void Prepare()
        {
            Directory.CreateDirectory("Assets/Resources");
            foreach (var item in Clips) Configure("Assets/Game/Animations/Players/" + item.file, item.loop);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var player = BuildController("Assets/Resources/Player.controller", new[]
            {
                ("Idle", "Soccer Idle.fbx"),
                ("Run", "Strike Foward Jog.fbx"),
                ("Dribble", "Dribble.fbx"),
                ("Kick", "Kick Soccerball.fbx"),
                ("Pass", "Soccer Pass.fbx"),
                ("Tackle", "Soccer Tackle.fbx"),
                ("Receive", "Receive Soccerball.fbx"),
                ("Header", "Header Soccerball.fbx")
            });
            var keeper = BuildController("Assets/Resources/Goalkeeper.controller", new[]
            {
                ("Idle", "Goalkeeper Idle.fbx"),
                ("Sidestep", "Goalkeeper Sidestep.fbx"),
                ("Catch", "Goalkeeper Catch.fbx"),
                ("Dive", "Goalkeeper Diving Save.fbx"),
                ("Block", "Goalkeeper Body Block.fbx"),
                ("Throw", "Goalie Throw.fbx")
            });
            BuildPrefab("Assets/Game/Animations/Players/Soccer Idle.fbx", "Assets/Resources/Player.prefab", player, false);
            BuildPrefab("Assets/Game/Animations/Players/Goalkeeper Idle.fbx", "Assets/Resources/Goalkeeper.prefab", keeper, true);
            AssetDatabase.SaveAssets();
            Debug.Log("FUT PRO animações preparadas.");
        }

        public static void PrepareBatch() => Prepare();

        static void Configure(string path, bool loop)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new FileNotFoundException(path);
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;
            var clips = importer.defaultClipAnimations;
            if (clips == null || clips.Length == 0) clips = importer.clipAnimations;
            for (var i = 0; i < clips.Length; i++)
            {
                clips[i].loopTime = loop;
                clips[i].lockRootRotation = true;
                clips[i].lockRootHeightY = true;
                clips[i].lockRootPositionXZ = true;
            }
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }

        static AnimatorController BuildController(string path, (string state, string file)[] states)
        {
            if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            var machine = controller.layers[0].stateMachine;
            AnimatorState first = null;
            foreach (var item in states)
            {
                var clip = LoadClip("Assets/Game/Animations/Players/" + item.file);
                if (clip == null) throw new FileNotFoundException("Clip ausente: " + item.file);
                var state = machine.AddState(item.state);
                state.motion = clip;
                if (first == null) first = state;
            }
            machine.defaultState = first;
            EditorUtility.SetDirty(controller);
            return controller;
        }

        static AnimationClip LoadClip(string path)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(clip => !clip.name.StartsWith("__preview"));
        }

        static void BuildPrefab(string modelPath, string prefabPath, RuntimeAnimatorController controller, bool goalkeeper)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null) throw new FileNotFoundException(modelPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
            instance.name = goalkeeper ? "Goalkeeper" : "Player";
            var animator = instance.GetComponent<Animator>() ?? instance.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            var actor = instance.GetComponent<FutProActor>() ?? instance.AddComponent<FutProActor>();
            actor.goalkeeper = goalkeeper;
            if (File.Exists(prefabPath)) AssetDatabase.DeleteAsset(prefabPath);
            PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            Object.DestroyImmediate(instance);
        }
    }
}
