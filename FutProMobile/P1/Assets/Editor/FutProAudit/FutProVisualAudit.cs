#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

public static class FutProVisualAudit
{
    [Serializable] class Report { public string project; public string unityVersion; public string pipeline; public string[] notVerified; public List<Model> models = new List<Model>(); }
    [Serializable] class Model { public string path, guid, height, classification = "NAO_VERIFICADO"; public List<string> hierarchy = new List<string>(); public List<RendererData> renderers = new List<RendererData>(); public List<string> scriptsMissing = new List<string>(); }
    [Serializable] class RendererData { public string type, meshPath, meshName, vertices, triangles, submeshes, bounds, localBounds; public bool enabled; public string[] materials; public string[] textures; public string bones, bindPoses, rootBone, unweighted; }
    const string ScenePath = "Assets/_Audit/AuditoriaVisual.unity";

    [MenuItem("FutPro/Auditoria Visual/Gerar")]
    public static void Run()
    {
        Directory.CreateDirectory(Path.Combine(Application.dataPath, "_Audit"));
        var report = new Report { project = Application.dataPath, unityVersion = Application.unityVersion, pipeline = GraphicsSettings.currentRenderPipeline ? GraphicsSettings.currentRenderPipeline.name : "Built-in", notVerified = new[] { "capturas reais até executar o Unity Editor", "pesos por vértice detalhados não calculados sem BakeMesh", "licença/origem comercial" } };
        var paths = new HashSet<string>();
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab")) { var path = AssetDatabase.GUIDToAssetPath(guid); var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (!prefab || (!prefab.name.Contains("Player") && !prefab.name.Contains("Goalkeeper") && !prefab.GetComponentInChildren<SkinnedMeshRenderer>(true))) continue; paths.Add(path); }
        foreach (var guid in AssetDatabase.FindAssets("t:Model")) { var path = AssetDatabase.GUIDToAssetPath(guid); var model = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (!model) continue; if (model.GetComponentInChildren<SkinnedMeshRenderer>(true) || model.GetComponentInChildren<Animator>(true)) paths.Add(path); }
        foreach (var path in paths.OrderBy(p => p)) report.models.Add(Inspect(path));
        var json = JsonUtility.ToJson(report, true); File.WriteAllText(Path.Combine(Application.dataPath, "_Audit/relatorio.json"), json, Encoding.UTF8); File.WriteAllText(Path.Combine(Application.dataPath, "_Audit/relatorio.md"), ToMarkdown(report), Encoding.UTF8);
        BuildScene(paths); AssetDatabase.Refresh(); Debug.Log("FutPro Visual Audit generated: " + report.models.Count + " models. Captures require manual Unity execution.");
    }
    static Model Inspect(string path)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(path); var item = new Model { path = path, guid = AssetDatabase.AssetPathToGUID(path) }; var all = model.GetComponentsInChildren<Transform>(true); foreach (var t in all) item.hierarchy.Add(t.name + " active=" + t.gameObject.activeSelf + " scale=" + t.localScale);
        foreach (var r in model.GetComponentsInChildren<Renderer>(true)) { var d = new RendererData { type = r.GetType().Name, enabled = r.enabled, bounds = r.bounds.ToString() }; var smr = r as SkinnedMeshRenderer; var mesh = smr ? smr.sharedMesh : (r as MeshRenderer) ? r.GetComponent<MeshFilter>()?.sharedMesh : null; if (mesh) { d.meshPath = AssetDatabase.GetAssetPath(mesh); d.meshName = mesh.name; d.vertices = mesh.vertexCount.ToString(); d.triangles = (mesh.triangles.Length / 3).ToString(); d.submeshes = mesh.subMeshCount.ToString(); d.localBounds = mesh.bounds.ToString(); } d.materials = r.sharedMaterials.Select(m => m ? m.name + " shader=" + (m.shader ? m.shader.name : "NAO_VERIFICADO") : "AUSENTE").ToArray(); d.textures = r.sharedMaterials.SelectMany(m => m ? m.GetTexturePropertyNames().Select(n => { var tex = m.GetTexture(n) as Texture2D; return tex ? tex.name + " " + tex.width + "x" + tex.height : n + " NAO_VERIFICADO"; }) : Array.Empty<string>()).ToArray(); if (smr) { d.bones = smr.bones.Length.ToString(); d.bindPoses = smr.sharedMesh ? smr.sharedMesh.bindposes.Length.ToString() : "NAO_VERIFICADO"; d.rootBone = smr.rootBone ? smr.rootBone.name : "NULL"; d.unweighted = "NAO_VERIFICADO — não calculado nesta inspeção estática"; } item.renderers.Add(d); }
        var animator = model.GetComponentInChildren<Animator>(true); if (animator) item.height = GetHeight(model).ToString("F3") + "m"; return item;
    }
    static float GetHeight(GameObject go) { var rs = go.GetComponentsInChildren<Renderer>(true); if (rs.Length == 0) return 0; var b = rs[0].bounds; foreach (var r in rs.Skip(1)) b.Encapsulate(r.bounds); return b.size.y; }
    static void BuildScene(IEnumerable<string> paths)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var root = new GameObject("FutPro Visual Audit — no gameplay"); var i = 0; foreach (var path in paths) { var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path); if (!prefab) continue; var go = PrefabUtility.InstantiatePrefab(prefab) as GameObject; if (!go) continue; go.name = "AUDIT_" + Path.GetFileNameWithoutExtension(path); go.transform.position = new Vector3((i++ % 5) * 3f, 0, (i / 5) * 3f); go.transform.SetParent(root.transform, true); } var cam = new GameObject("Audit Camera"); cam.tag = "MainCamera"; cam.AddComponent<Camera>(); cam.transform.position = new Vector3(0, 3, -10); cam.transform.LookAt(Vector3.up); var light = new GameObject("Audit Key Light"); var l = light.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.2f; l.transform.rotation = Quaternion.Euler(35, -30, 0); Directory.CreateDirectory(Path.Combine(Application.dataPath, "_Audit")); EditorSceneManager.SaveScene(scene, ScenePath); }
    static string ToMarkdown(Report r) { var sb = new StringBuilder(); sb.AppendLine("# FutPro Visual Audit\n"); sb.AppendLine("Status: ferramenta executada no Editor: " + r.unityVersion + ". Capturas: NAO_VERIFICADO até Play/Render real.\n"); foreach (var m in r.models) { sb.AppendLine("## " + m.path); sb.AppendLine("- GUID: " + m.guid); sb.AppendLine("- Altura: " + m.height); sb.AppendLine("- Classificação: NAO_VERIFICADO"); sb.AppendLine("- Hierarquia: " + m.hierarchy.Count + " objetos"); foreach (var x in m.renderers) sb.AppendLine("- " + x.type + " enabled=" + x.enabled + " mesh=" + x.meshPath + " vertices=" + x.vertices + " triangles=" + x.triangles + " materials=" + string.Join(", ", x.materials)); } sb.AppendLine("\n## Campos não verificados\n" + string.Join("\n", r.notVerified.Select(x => "- " + x))); return sb.ToString(); }
}
#endif
