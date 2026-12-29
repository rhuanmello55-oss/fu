#if UNITY_EDITOR
using System; using System.IO; using System.Linq; using System.Text; using UnityEditor; using UnityEngine;
namespace FutPro.AnimationChapter1
{
    public static class Chapter1AnimationInventory
    {
        const string Folder = "Assets/Game/Animations/Players";
        [MenuItem("FUT PRO/Chapter 1/Generate Animation Inventory")]
        public static void Generate()
        {
            AssetDatabase.Refresh(); var sb = new StringBuilder("# FutPro Chapter 1 — FBX inventory\n\n"); sb.AppendLine("Generated from imported Unity metadata. Visual quality remains pending Editor review.\n"); sb.AppendLine("| FBX | Clip | Duration | FPS | Loop | Rig | Avatar | Root Motion |\n|---|---|---:|---:|---|---|---|---|");
            foreach (var path in Directory.GetFiles(Path.Combine(Application.dataPath, "Game/Animations/Players"), "*.fbx").OrderBy(x => x)) { var asset = "Assets" + path.Substring(Application.dataPath.Length).Replace('\\','/'); var imp = AssetImporter.GetAtPath(asset) as ModelImporter; var avatar = AssetDatabase.LoadAllAssetsAtPath(asset).OfType<Avatar>().FirstOrDefault(); var clips = AssetDatabase.LoadAllAssetsAtPath(asset).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")); foreach (var c in clips) sb.AppendLine($"| {Path.GetFileName(path)} | {c.name} | {c.length:0.000} | {c.frameRate:0.###} | {c.isLooping} | {imp?.animationType} | {avatar?.name} valid={avatar?.isValid} human={avatar?.isHuman} | disabled by controller |"); }
            var report = Path.Combine(Application.dataPath, "Chapter1AnimationSystem/AnimationInventory.md"); Directory.CreateDirectory(Path.GetDirectoryName(report)); File.WriteAllText(report, sb.ToString()); AssetDatabase.Refresh(); Debug.Log("Chapter 1 inventory written: " + report);
        }
    }
}
#endif
