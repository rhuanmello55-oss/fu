#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class TemporaryFbxGallerySetup
{
    private const string AnimationFolder = "Assets/Game/Animations/Players";
    private const string PlayerPrefabPath = "Assets/Resources/Player.prefab";
    private const string KeeperPrefabPath = "Assets/Resources/Goalkeeper.prefab";
    private const string GalleryScenePath = "Assets/__TemporaryAnimationFBXGallery.unity";
    private static readonly string[] KeeperNames = { "Goalie Throw", "Goalkeeper Body Block", "Goalkeeper Catch", "Goalkeeper Diving Save", "Goalkeeper Idle", "Goalkeeper Sidestep" };
    private static readonly string[] PreferredOrder = { "Soccer Idle", "Offensive Idle", "Strike Foward Jog", "Dribble", "Soccer Pass", "Receive Soccerball", "Kick Soccerball", "Header Soccerball", "Soccer Tackle", "Standing Up", "Goalkeeper Idle", "Goalkeeper Sidestep", "Goalkeeper Catch", "Goalkeeper Diving Save", "Goalkeeper Body Block", "Goalie Throw" };

    [MenuItem("Tools/FutPro/Build Temporary FBX Gallery")]
    [MenuItem("FUT PRO/Build Temporary FBX Gallery")]
    public static void BuildGallery()
    {
        AssetDatabase.Refresh();
        var player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        var keeper = AssetDatabase.LoadAssetAtPath<GameObject>(KeeperPrefabPath);
        if (player == null || keeper == null) throw new InvalidOperationException("Player/Goalkeeper prefab not found at expected Resources paths.");
        var clips = AssetDatabase.FindAssets("t:AnimationClip", new[] { AnimationFolder })
            .Select(g => AssetDatabase.LoadAssetAtPath<AnimationClip>(AssetDatabase.GUIDToAssetPath(g)))
            .Where(c => c != null)
            .GroupBy(c => Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(c)))
            .ToDictionary(g => g.Key, g => g.First());
        var ordered = PreferredOrder.Where(clips.ContainsKey).Select(n => new { Name = n, Clip = clips[n] }).ToList();
        foreach (var name in clips.Keys.Where(n => !PreferredOrder.Contains(n)).OrderBy(n => n)) ordered.Add(new { Name = name, Clip = clips[name] });
        if (ordered.Count != 16) Debug.LogWarning("FBX gallery found " + ordered.Count + " clips; expected 16.");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Temporary FBX Animation Gallery");
        var driver = root.AddComponent<TemporaryFbxGalleryDriver>();
        driver.entries.Clear();
        var positions = new Vector3[] {
            new Vector3(-6,0,-6), new Vector3(-2,0,-6), new Vector3(2,0,-6), new Vector3(6,0,-6),
            new Vector3(-6,0,-2), new Vector3(-2,0,-2), new Vector3(2,0,-2), new Vector3(6,0,-2),
            new Vector3(-6,0,2), new Vector3(-2,0,2), new Vector3(2,0,2), new Vector3(6,0,2),
            new Vector3(-6,0,6), new Vector3(-2,0,6), new Vector3(2,0,6), new Vector3(6,0,6)
        };
        for (int i = 0; i < ordered.Count; i++)
        {
            var item = ordered[i];
            bool isKeeper = KeeperNames.Contains(item.Name);
            var prefab = isKeeper ? keeper : player;
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.name = "Preview_" + i.ToString("00");
            instance.transform.position = positions[i];
            instance.transform.rotation = Quaternion.Euler(0, 180, 0);
            var animator = instance.GetComponentInChildren<Animator>(true);
            if (animator != null) animator.applyRootMotion = false;
            var label = new GameObject("Label_" + i.ToString("00"));
            label.transform.SetParent(instance.transform, false);
            label.transform.localPosition = new Vector3(0, 2.35f, 0);
            var text = label.AddComponent<TextMesh>();
            text.text = (i + 1).ToString("00") + "  " + item.Name + "\n" + (isKeeper ? "GOALKEEPER" : "PLAYER");
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.fontSize = 64;
            text.characterSize = 0.035f;
            text.color = Color.white;
            driver.entries.Add(new TemporaryFbxGalleryEntry { label = item.Name, category = isKeeper ? "Goalkeeper" : "Player", prefab = prefab, clip = item.Clip });
        }

        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Preview Floor";
        floor.transform.position = new Vector3(0, -0.05f, 0);
        floor.transform.localScale = new Vector3(2, 1, 2);


        var cameraObject = new GameObject("Gallery Camera");
        var camera = cameraObject.AddComponent<Camera>();
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 15, 24);
        cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0, 0.6f, 0) - cameraObject.transform.position, Vector3.up);
        camera.fieldOfView = 48;
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 100;
        var lightObject = new GameObject("Gallery Key Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        lightObject.transform.rotation = Quaternion.Euler(45, -25, 0);
        scene.name = "__TemporaryAnimationFBXGallery";
        EditorSceneManager.SaveScene(scene, GalleryScenePath);
        EditorSceneManager.OpenScene(GalleryScenePath, OpenSceneMode.Single);
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(GalleryScenePath);
        Debug.Log("Temporary FBX gallery built with " + ordered.Count + " exact clips on " + ordered.Count + " prefab instances. Scene: " + GalleryScenePath);
        GenerateAuditReport(ordered.Select(x => x.Name).ToList());
    }


    [InitializeOnLoadMethod]
    private static void RunRequestedBuild()
    {
        var request = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "__RUN_TEMPORARY_FBX_GALLERY.flag");
        if (!File.Exists(request)) return;
        File.Delete(request);
        EditorApplication.delayCall += BuildGallery;
    }
    [MenuItem("Tools/FutPro/Generate FBX Audit Report")]
    public static void GenerateAuditReport() { GenerateAuditReport(null); }

    private static void GenerateAuditReport(List<string> order)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Fase 4 — auditoria dos FBXs de animação");
        sb.AppendLine();
        sb.AppendLine("Gerado pelo Unity Editor a partir dos assets importados. A galeria é temporária e não está incluída em Build Settings.");
        sb.AppendLine();
        sb.AppendLine("| FBX | Clip Unity | Duração (s) | FPS | Frames | Loop | Rig | Avatar do FBX | Player/Goalkeeper | Eventos |");
        sb.AppendLine("|---|---|---:|---:|---:|---|---|---|---|---|");
        var files = Directory.GetFiles(Path.Combine(Application.dataPath, "Game/Animations/Players"), "*.fbx").OrderBy(p => Path.GetFileName(p)).ToArray();
        foreach (var full in files)
        {
            var path = "Assets" + full.Substring(Application.dataPath.Length).Replace('\\', '/');
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            var all = AssetDatabase.LoadAllAssetsAtPath(path);
            var clips = all.OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase)).ToArray();
            var avatar = all.OfType<Avatar>().FirstOrDefault();
            var rig = importer == null ? "?" : importer.animationType.ToString();
            var avatarText = avatar == null ? "nenhum subasset" : avatar.name + " (valid=" + avatar.isValid + ", human=" + avatar.isHuman + ")";
            bool isKeeper = KeeperNames.Contains(Path.GetFileNameWithoutExtension(path));
            var targetPath = isKeeper ? "Assets/Resources/Goalkeeper.prefab" : "Assets/Resources/Player.prefab";
            var targetPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(targetPath);
            var targetAnimator = targetPrefab == null ? null : targetPrefab.GetComponentInChildren<Animator>(true);
            var target = Path.GetFileName(targetPath) + (targetAnimator == null ? " (sem Animator)" : " (Avatar=" + (targetAnimator.avatar == null ? "null" : targetAnimator.avatar.name + ", valid=" + targetAnimator.avatar.isValid + ", human=" + targetAnimator.avatar.isHuman) + "; Controller=" + (targetAnimator.runtimeAnimatorController == null ? "null" : targetAnimator.runtimeAnimatorController.name) + ")");
            if (clips.Length == 0) sb.AppendLine("| " + Path.GetFileName(path) + " | — | — | — | — | — | " + rig + " | " + avatarText + " | " + target + " | — |");
            foreach (var clip in clips)
            {
                var events = AnimationUtility.GetAnimationEvents(clip);
                string ev = events.Length == 0 ? "nenhum" : string.Join("; ", events.Select(e => e.functionName + " @ " + e.time.ToString("0.000")));
                string loop = clip.isLooping ? "sim" : "não";
                var duration = clip.length.ToString("0.000", CultureInfo.InvariantCulture);
                var fps = clip.frameRate.ToString("0.###", CultureInfo.InvariantCulture);
                var frameCount = Math.Round(clip.length * clip.frameRate).ToString("0", CultureInfo.InvariantCulture);
                sb.AppendLine("| " + Path.GetFileName(path) + " | " + clip.name + " | " + duration + " | " + fps + " | " + frameCount + " | " + loop + " | " + rig + " | " + avatarText + " | " + target + " | " + ev + " |");
            }
            if (importer != null)
            {
                sb.AppendLine();
                sb.AppendLine("- **" + Path.GetFileName(path) + " importer:** `animationType=" + importer.animationType + "`, `avatarSetup=" + importer.avatarSetup + "`, `sourceAvatar=" + (importer.sourceAvatar == null ? "null (Create From This Model)" : importer.sourceAvatar.name) + "`, `resampleCurves=" + importer.resampleCurves + ".`");
                foreach (var cfg in importer.clipAnimations)
                    sb.AppendLine("  - Clip settings `" + cfg.name + "`: frames " + cfg.firstFrame.ToString("0.###") + "–" + cfg.lastFrame.ToString("0.###") + "; loopTime=" + cfg.loopTime + "; loopPose=" + cfg.loopPose + "; lockRootRotation=" + cfg.lockRootRotation + "; lockRootHeightY=" + cfg.lockRootHeightY + "; lockRootPositionXZ=" + cfg.lockRootPositionXZ + "; keepOriginalPositionY=" + cfg.keepOriginalPositionY + "; keepOriginalPositionXZ=" + cfg.keepOriginalPositionXZ + ".");
            }
        }
        sb.AppendLine();
        sb.AppendLine("## Controladores e limitações observadas");
        foreach (var controllerPath in new[] { "Assets/Resources/Player.controller", "Assets/Resources/Goalkeeper.controller" })
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
            if (controller == null) { sb.AppendLine("- Não carregado: " + controllerPath); continue; }
            sb.AppendLine("### " + Path.GetFileName(controllerPath));
            foreach (var layer in controller.layers) Walk(layer.stateMachine, layer.name, sb);
        }
        sb.AppendLine();
        sb.AppendLine("O código de FutProActor chama `CrossFadeInFixedTime(stateHash, 0.12f, 0)`, força `applyRootMotion=false` e altera `Animator.speed` individualmente. Os controller states observados têm `m_Transitions: []` e sem parâmetros; o fluxo é por crossfade via código.");
        sb.AppendLine("A tabela reporta configuração e metadados. A compatibilidade visual só é aprovada depois de abrir a galeria no Unity e conferir cada clip em movimento; o fato de ser Humanoid válido não prova contato correto com a bola.");
        var reportPath = Path.Combine(Application.dataPath, "__TemporaryAnimationFBXGallery-Audit.md");
        File.WriteAllText(reportPath, sb.ToString(), Encoding.UTF8);
        AssetDatabase.Refresh();
        Debug.Log("FBX audit report written: " + reportPath);
    }

    private static void Walk(AnimatorStateMachine machine, string prefix, StringBuilder sb)
    {
        foreach (var child in machine.states)
        {
            var state = child.state;
            var clip = state.motion as AnimationClip;
            var asset = clip == null ? "(non-clip motion)" : AssetDatabase.GetAssetPath(clip);
            sb.AppendLine("- `" + prefix + "." + state.name + "` → `" + (clip == null ? "no direct clip" : clip.name) + "` (" + asset + "); transitions=" + state.transitions.Length + ".");
        }
        foreach (var child in machine.stateMachines) Walk(child.stateMachine, prefix + "." + child.stateMachine.name, sb);
    }
}
#endif









