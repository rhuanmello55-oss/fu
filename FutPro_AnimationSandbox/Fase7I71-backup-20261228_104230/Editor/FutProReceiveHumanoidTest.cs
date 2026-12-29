using UnityEditor;
using UnityEngine;
using System.IO;
using System.Collections.Generic;

public static class FutProReceiveHumanoidTest
{
    const string Source = "Assets/ExternalAnimationTests/Receive.fbx";
    const string CreatePath = "Assets/ExternalAnimationTests/Receive_Humanoid_CreateAvatar.fbx";
    const string CopyPath = "Assets/ExternalAnimationTests/Receive_Humanoid_CopyPlayerAvatar.fbx";
    const string PlayerPath = "Assets/ExternalAnimationTests/Player_Sandbox.prefab";

    [MenuItem("Tools/FutPro/Generate Fase7H6 Reports")]
    public static void GenerateFase7H6Reports()
    {
        const string folder = "Assets/ExternalAnimationTests";
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "ExternalAnimationTests/Reports"));
        var lines = new List<string>();
        lines.Add("# Fase 7H.6 - Relatorio de laboratorio");
        lines.Add("");
        lines.Add("Avaliacao visual: PENDENTE quando nao houve reproducao humana verificavel.");
        lines.Add("");
        lines.Add("| Original | Copia Humanoid | Avatar valido | Clip | Status visual |");
        lines.Add("|---|---|---:|---|---|");
        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[]{folder}))
        {
            var source = AssetDatabase.GUIDToAssetPath(guid);
            if (!source.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase)) continue;
            var importer = AssetImporter.GetAtPath(source) as ModelImporter;
            if (importer == null || importer.animationType != ModelImporterAnimationType.Generic) continue;
            var baseName = Path.GetFileNameWithoutExtension(source);
            var copy = folder + "/" + baseName + "_Humanoid_Test.fbx";
            var avatar = AssetDatabase.LoadAssetAtPath<Avatar>(copy);
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(copy);
            var valid = avatar != null && avatar.isValid && avatar.isHuman;
            var clipName = clip ? clip.name : "clip incorporado (nao confirmado nesta leitura)";
            var json = "{\"original\":\"" + JsonEscape(source) + "\",\"humanoidCopy\":\"" + JsonEscape(copy) + "\",\"originalType\":\"Generic\",\"humanoidAvatarValid\":" + (valid ? "true" : "false") + ",\"avatarIsHuman\":" + (avatar != null && avatar.isHuman ? "true" : "false") + ",\"clip\":\"" + JsonEscape(clipName) + "\",\"visualStatus\":\"PENDENTE\"}";
            File.WriteAllText(Path.Combine(Application.dataPath, "ExternalAnimationTests/Reports/" + baseName + ".json"), json);
            lines.Add("| " + baseName + " | " + Path.GetFileName(copy) + " | " + (valid ? "sim" : "nao") + " | " + clipName + " | PENDENTE |");
        }
        File.WriteAllLines(Path.Combine(Application.dataPath, "ExternalAnimationTests/Reports/Fase7H6_Report.md"), lines);
        AssetDatabase.Refresh();
        Debug.Log("[Fase7H6] Reports generated");
    }

    static string JsonEscape(string value) { return value.Replace("\\", "\\\\").Replace("\"", "\\\""); }

    [MenuItem("Tools/FutPro/Run Receive Humanoid Tests")]
    public static void Run()
    {
        CopyAndConfigure(CreatePath, ModelImporterAvatarSetup.CreateFromThisModel, null);
        var player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath);
        var animator = player ? player.GetComponentInChildren<Animator>(true) : null;
        var avatar = animator ? animator.avatar : null;
        CopyAndConfigure(CopyPath, ModelImporterAvatarSetup.CopyFromOther, avatar);
        AssetDatabase.Refresh();
        Debug.Log("[Receive Humanoid Test] Completed. CreateAvatar=" + Report(CreatePath) + " CopyPlayerAvatar=" + Report(CopyPath));
    }

    [MenuItem("Tools/FutPro/Run Kneeing Stall Humanoid Review")]
    public static void RunKneeingStall()
    {
        Review("Assets/ExternalAnimationTests/Kneeing Soccerball.fbx", "Assets/ExternalAnimationTests/Kneeing_Humanoid_Test.fbx");
        Review("Assets/ExternalAnimationTests/Stall Soccerball.fbx", "Assets/ExternalAnimationTests/Stall_Humanoid_Test.fbx");
        AssetDatabase.Refresh();
    }

    [MenuItem("Tools/FutPro/Prepare All External Generic Humanoid Tests")]
    public static void PrepareAllExternalGeneric()
    {
        var guids = AssetDatabase.FindAssets("t:Model", new[]{"Assets/ExternalAnimationTests"});
        foreach (var guid in guids)
        {
            var source = AssetDatabase.GUIDToAssetPath(guid);
            if (!source.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase)) continue;
            var importer = AssetImporter.GetAtPath(source) as ModelImporter;
            if (importer == null || importer.animationType != ModelImporterAnimationType.Generic) continue;
            var baseName = Path.GetFileNameWithoutExtension(source);
            var copy = "Assets/ExternalAnimationTests/" + baseName + "_Humanoid_Test.fbx";
            if (File.Exists(copy)) { Debug.Log("[Generic Audit] Preserved existing copy: " + copy); continue; }
            if (!AssetDatabase.CopyAsset(source, copy)) { Debug.LogError("[Generic Audit] Copy failed: " + source); continue; }
            var ci = AssetImporter.GetAtPath(copy) as ModelImporter;
            ci.animationType = ModelImporterAnimationType.Human;
            ci.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            ci.SaveAndReimport();
            var avatar = AssetDatabase.LoadAssetAtPath<Avatar>(copy);
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(copy);
            Debug.Log("[Generic Audit] " + source + " => " + copy + " avatarValid=" + (avatar && avatar.isValid) + " avatarHuman=" + (avatar && avatar.isHuman) + " clip=" + (clip ? clip.name : "missing"));
        }
        AssetDatabase.Refresh();
    }

    static void Review(string source, string copy)
    {
        if (File.Exists(copy)) AssetDatabase.DeleteAsset(copy);
        if (!AssetDatabase.CopyAsset(source, copy)) { Debug.LogError("[Kneeing/Stall Review] Copy failed: " + source); return; }
        var importer = AssetImporter.GetAtPath(copy) as ModelImporter;
        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.SaveAndReimport();
        var avatar = AssetDatabase.LoadAssetAtPath<Avatar>(copy);
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(copy);
        Debug.Log("[Kneeing/Stall Review] " + source + " type=" + importer.animationType +
                  " avatarSetup=" + importer.avatarSetup +
                  " sourceAvatar=" + (importer.sourceAvatar ? importer.sourceAvatar.name : "null") +
                  " avatar=" + (avatar ? avatar.name : "missing") +
                  " valid=" + (avatar && avatar.isValid) + " human=" + (avatar && avatar.isHuman) +
                  " clip=" + (clip ? clip.name + " duration=" + clip.length.ToString("F3") : "missing"));
    }

    static void CopyAndConfigure(string path, ModelImporterAvatarSetup setup, Avatar avatar)
    {
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        if (!AssetDatabase.CopyAsset(Source, path)) { Debug.LogError("Copy failed: " + path); return; }
        var importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (!importer) { Debug.LogError("No ModelImporter: " + path); return; }
        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = setup;
        if (setup == ModelImporterAvatarSetup.CopyFromOther) importer.sourceAvatar = avatar;
        importer.SaveAndReimport();
    }

    static string Report(string path)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var avatar = AssetDatabase.LoadAssetAtPath<Avatar>(path);
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        return path + " avatar=" + (avatar ? avatar.name + ":valid=" + avatar.isValid : "missing") + " clip=" + (clip ? clip.length.ToString("F3") : "missing");
    }
}
