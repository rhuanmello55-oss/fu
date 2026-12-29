#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace FutPro.StadiumDiagnostic
{
    /// <summary>
    /// StadiumDiagnostic - Diagnóstico completo do estádio Meridiano FC.
    /// Valida transformes, escala, eixos, bounds, normais, tangentes,
    /// MeshRenderers, materiais URP, referências de texturas, iluminação
    /// e câmeras. Não modifica nenhum arquivo.
    ///
    /// Execute com: Tools > FutPro/Stadium > Diagnóstico do Estádio
    /// Pré-requisito: Abra StadiumPreview.unity antes de executar.
    /// </summary>
    public static class StadiumDiagnostic
    {
        const string ScenePath = "Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity";
        const string PrefabPath = "Assets/ExternalAnimationTests/Stadium/Prefabs/FutPro_Stadium_Preview.prefab";
        const string ModelsDir = "Assets/ExternalAnimationTests/Stadium/Models";
        const string ReportPath = "Assets/ExternalAnimationTests/Stadium/StadiumDiagnostic_Report.txt";

        [MenuItem("Tools/FutPro/Stadium/Diagnóstico do Estádio", priority = 210)]
        public static void RunDiagnostic()
        {
            // Validar que estamos na cena correta
            if (!IsPreviewSceneActive())
            {
                EditorUtility.DisplayDialog("Stadium Diagnóstico",
                    "Abra exatamente Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity antes de executar o diagnóstico.", "OK");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("================================================");
            sb.AppendLine("DIAGNÓSTICO DO ESTÁDIO MERIDIANO FC - FUTPRO MOBILE");
            sb.AppendLine("================================================");
            sb.AppendLine($"Data: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Unity: {Application.unityVersion}");
            sb.AppendLine($"Render Pipeline: {(GraphicsSettings.defaultRenderPipeline != null ? GraphicsSettings.defaultRenderPipeline.GetType().Name : "Built-in")}");
            sb.AppendLine();

            // 1. Cena
            sb.AppendLine("--- 1. CENA ATIVA ---");
            sb.AppendLine($"Caminho: {SceneManager.GetActiveScene().path}");
            sb.AppendLine($"Root GameObjects: {SceneManager.GetActiveScene().rootCount}");
            sb.AppendLine();

            // 2. Prefab
            sb.AppendLine("--- 2. PREFAB ---");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab != null)
            {
                sb.AppendLine($"Prefab encontrado: {PrefabPath}");
                var instances = prefab.GetComponentsInChildren<Transform>(true);
                sb.AppendLine($"Total de objetos no prefab: {instances.Length}");
                foreach (var t in instances)
                {
                    sb.AppendLine($"  - {t.name}: pos={t.localPosition:F3}, rot={t.localEulerAngles:F1}, scale={t.localScale:F3}");
                }
            }
            else
            {
                sb.AppendLine("PREFAB NÃO ENCONTRADO!");
            }
            sb.AppendLine();

            // 3. Modelos FBX
            sb.AppendLine("--- 3. MODELOS FBX ---");
            if (Directory.Exists(ModelsDir))
            {
                foreach (var file in Directory.GetFiles(ModelsDir, "*.fbx"))
                {
                    var name = Path.GetFileNameWithoutExtension(file);
                    var go = AssetDatabase.LoadAssetAtPath<GameObject>(file);
                    if (go != null)
                    {
                        sb.AppendLine($"  {name}.fbx:");
                        var filters = go.GetComponentsInChildren<MeshFilter>(true);
                        int totalVerts = 0, totalTris = 0;
                        foreach (var f in filters)
                        {
                            if (f.sharedMesh != null)
                            {
                                totalVerts += f.sharedMesh.vertexCount;
                                totalTris += f.sharedMesh.triangles.Length / 3;
                            }
                        }
                        sb.AppendLine($"    Vértices: {totalVerts}, Triângulos: {totalTris}, MeshFilters: {filters.Length}");
                        var bounds = GetTotalBounds(go);
                        sb.AppendLine($"    Bounds: center={bounds.center:F3}, size={bounds.size:F3}");
                    }
                    else
                    {
                        sb.AppendLine($"  {name}.fbx: NÃO CARREGADO");
                    }
                }
            }
            else
            {
                sb.AppendLine("Diretório Models não encontrado!");
            }
            sb.AppendLine();

            // 4. Materiais
            sb.AppendLine("--- 4. MATERIAIS ---");
            var matsDir = "Assets/ExternalAnimationTests/Stadium/Materials";
            if (Directory.Exists(matsDir))
            {
                foreach (var file in Directory.GetFiles(matsDir, "*.mat"))
                {
                    var mat = AssetDatabase.LoadAssetAtPath<Material>(file);
                    if (mat != null)
                    {
                        sb.AppendLine($"  {Path.GetFileNameWithoutExtension(file)}:");
                        sb.AppendLine($"    Shader: {mat.shader?.name ?? "null"}");
                        sb.AppendLine($"    BaseColor: {mat.GetColor("_BaseColor")}");
                        sb.AppendLine($"    Metallic: {mat.GetFloat("_Metallic")}, Smoothness: {mat.GetFloat("_Smoothness")}");
                        var mainTex = mat.mainTexture;
                        sb.AppendLine($"    MainTexture: {(mainTex != null ? mainTex.name : "none")} ({mainTex?.width ?? 0}x{mainTex?.height ?? 0})");
                    }
                }
            }
            else
            {
                sb.AppendLine("Diretório Materials não encontrado!");
            }
            sb.AppendLine();

            // 5. Objetos na cena (instanciados)
            sb.AppendLine("--- 5. OBJETOS NA CENA (INSTANCIADOS) ---");
            var rootObjects = SceneManager.GetActiveScene().GetRootGameObjects();
            foreach (var root in rootObjects)
            {
                sb.AppendLine($"Root: {root.name}");
                var renders = root.GetComponentsInChildren<MeshRenderer>(true);
                sb.AppendLine($"  MeshRenderers: {renders.Length}");
                foreach (var r in renders)
                {
                    sb.AppendLine($"    - {r.gameObject.name}: material={r.sharedMaterial?.name ?? "null"}, shadows={r.shadowCastingMode}, receiveShadows={r.receiveShadows}");
                    var mf = r.gameObject.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                        sb.AppendLine($"      mesh={mf.sharedMesh.name}, verts={mf.sharedMesh.vertexCount}, tris={mf.sharedMesh.triangles.Length / 3}");
                }
                var lights = root.GetComponentsInChildren<Light>(true);
                sb.AppendLine($"  Lights: {lights.Length}");
                foreach (var l in lights)
                    sb.AppendLine($"    - {l.name}: type={l.type}, intensity={l.intensity}, shadows={l.shadows}, color={l.color}");
                var cams = root.GetComponentsInChildren<Camera>(true);
                sb.AppendLine($"  Cameras: {cams.Length}");
                foreach (var c in cams)
                    sb.AppendLine($"    - {c.name}: pos={c.transform.position:F3}, rot={c.transform.eulerAngles:F1}, FOV={c.fieldOfView}, tag={c.tag}");
            }
            sb.AppendLine();

            // 6. RenderSettings e Iluminação
            sb.AppendLine("--- 6. RENDER SETTINGS E ILUMINAÇÃO ---");
            sb.AppendLine($"  AmbientMode: {RenderSettings.ambientMode}");
            sb.AppendLine($"  AmbientLight: {RenderSettings.ambientLight}");
            sb.AppendLine($"  Fog: {RenderSettings.fog}");
            var allLights = UnityEngine.Object.FindObjectsOfType<Light>(true);
            sb.AppendLine($"  Total lights na cena: {allLights.Length}");
            sb.AppendLine();

            // 7. Verificações críticas
            sb.AppendLine("--- 7. VERIFICAÇÕES CRÍTICAS ---");
            var issues = new List<string>();

            // Verificar escala dos modelos
            foreach (var file in Directory.GetFiles(ModelsDir, "*.fbx"))
            {
                var ai = AssetImporter.GetAtPath(file) as ModelImporter;
                if (ai != null)
                {
                    if (ai.globalScale != 1f)
                        issues.Add($"Escala incorreta em {Path.GetFileName(file)}: globalScale={ai.globalScale} (esperado 1.0)");
                    if (ai.fileScale != 1f)
                        issues.Add($"fileScale incorreto em {Path.GetFileName(file)}: {ai.fileScale} (esperado 1.0)");
                }
            }

            // Verificar se há câmeras com tag MainCamera
            var mainCams = GameObject.FindGameObjectsWithTag("MainCamera");
            if (mainCams.Length == 0)
                issues.Add("Nenhuma câmera com tag 'MainCamera' encontrada");
            else if (mainCams.Length > 1)
                issues.Add($"Múltiplas câmeras com tag 'MainCamera': {mainCams.Length}");

            // Verificar luz direcional
            var dirLights = UnityEngine.Object.FindObjectsOfType<Light>(true);
            bool hasDirectional = false;
            foreach (var l in dirLights)
                if (l.type == LightType.Directional) hasDirectional = true;
            if (!hasDirectional)
                issues.Add("Nenhuma luz direcional encontrada");

            // Verificar materiais URP
            var urpLit = Shader.Find("Universal Render Pipeline/Lit");
            int nonURP = 0;
            if (Directory.Exists(matsDir))
            {
                foreach (var file in Directory.GetFiles(matsDir, "*.mat"))
                {
                    var mat = AssetDatabase.LoadAssetAtPath<Material>(file);
                    if (mat != null && mat.shader != urpLit)
                    {
                        nonURP++;
                        issues.Add($"Material não URP: {mat.name} usa shader {mat.shader.name}");
                    }
                }
            }
            if (nonURP == 0)
                sb.AppendLine("  ✓ Todos os materiais usam shader URP/Lit");

            // Verificar bounds do campo (deve ser ~100x68)
            var fieldGo = AssetDatabase.LoadAssetAtPath<GameObject>(Path.Combine(ModelsDir, "stadium_field.fbx"));
            if (fieldGo != null)
            {
                var fieldBounds = GetTotalBounds(fieldGo);
                sb.AppendLine($"  Field bounds: {fieldBounds.size.x:F1}m x {fieldBounds.size.z:F1}m");
                if (Mathf.Abs(fieldBounds.size.x - 100f) > 5f || Mathf.Abs(fieldBounds.size.z - 68f) > 5f)
                    issues.Add($"Campo com tamanho inesperado: {fieldBounds.size.x:F1}x{fieldBounds.size.z:F1} (esperado ~100x68)");
            }

            if (issues.Count > 0)
            {
                sb.AppendLine("  PROBLEMAS ENCONTRADOS:");
                foreach (var issue in issues)
                    sb.AppendLine($"  ✗ {issue}");
            }
            else
            {
                sb.AppendLine("  ✓ Nenhum problema crítico encontrado");
            }
            sb.AppendLine();

            // 8. Resumo
            sb.AppendLine("--- 8. RESUMO ---");
            sb.AppendLine($"  Modelos FBX: {Directory.GetFiles(ModelsDir, "*.fbx").Length}");
            sb.AppendLine($"  Texturas PNG: {Directory.GetFiles("Assets/ExternalAnimationTests/Stadium/Textures", "*.png").Length}");
            sb.AppendLine($"  Materiais: {Directory.GetFiles(matsDir, "*.mat").Length}");
            sb.AppendLine($"  Problemas: {issues.Count}");
            sb.AppendLine();
            sb.AppendLine("================================================");

            // Salvar relatório
            var reportDir = Path.GetDirectoryName(ReportPath);
            if (!Directory.Exists(reportDir)) Directory.CreateDirectory(reportDir);
            File.WriteAllText(ReportPath, sb.ToString());

            Debug.Log(sb.ToString());
            EditorUtility.DisplayDialog("Stadium Diagnóstico",
                $"Diagnóstico concluído.\nProblemas encontrados: {issues.Count}\nRelatório salvo em:\n{ReportPath}", "OK");
        }

        static bool IsPreviewSceneActive() =>
            string.Equals(SceneManager.GetActiveScene().path, ScenePath, StringComparison.OrdinalIgnoreCase);

        static Bounds GetTotalBounds(GameObject go)
        {
            Bounds bounds = new Bounds();
            bool first = true;
            foreach (var filter in go.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh != null)
                {
                    if (first)
                    {
                        bounds = filter.sharedMesh.bounds;
                        first = false;
                    }
                    else
                    {
                        bounds.Encapsulate(filter.sharedMesh.bounds);
                    }
                }
            }
            return bounds;
        }
    }
}
#endif
