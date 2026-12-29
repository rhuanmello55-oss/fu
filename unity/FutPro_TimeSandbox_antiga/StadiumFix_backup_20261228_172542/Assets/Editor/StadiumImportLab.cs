#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace FutPro.StadiumImportLab
{
    /// <summary>
    /// Ferramenta de importação do estádio FutPro Mobile.
    /// Executa dentro do Unity Editor: importa FBXs, cria materiais URP,
    /// monta o prefab FutPro_Stadium_Preview e a cena StadiumPreview.unity.
    ///
    /// Não modifica: FutPro.Stadium.cs, FutPro.Match.cs, FutPro.Actor.cs,
    /// Animator Controllers, câmeras de produção ou prefabs de produção.
    /// </summary>
    public static class StadiumImportLab
    {
        const string ModelsDir   = "Assets/ExternalAnimationTests/Stadium/Models";
        const string TexturesDir = "Assets/ExternalAnimationTests/Stadium/Textures";
        const string MatsDir     = "Assets/ExternalAnimationTests/Stadium/Materials";
        const string PrefabsDir  = "Assets/ExternalAnimationTests/Stadium/Prefabs";
        const string ScenesDir   = "Assets/ExternalAnimationTests/Stadium/Scenes";

        const string PrefabName  = "FutPro_Stadium_Preview";
        const string SceneName   = "StadiumPreview.unity";

        [MenuItem("Tools/FutPro/Stadium/Importar Estádio (Preview)", priority = 200)]
        public static void ImportStadium()
        {
            EnsureFolders();
            var textures = ImportTextures();
            var materials = CreateMaterials(textures);
            var models = ImportModels();
            var prefab = BuildPrefab(models, materials);
            BuildScene(prefab);
            AssetDatabase.Refresh();
            Debug.Log($"[StadiumImportLab] Concluído. Prefab: {PrefabName}, Cena: {SceneName}");
        }

        static void EnsureFolders()
        {
            foreach (var d in new[] { ModelsDir, TexturesDir, MatsDir, PrefabsDir, ScenesDir })
                if (!AssetDatabase.IsValidFolder(d))
                    AssetDatabase.CreateFolder(Path.GetDirectoryName(d), Path.GetFileName(d));
        }

        // =====================================================================
        // 1. TEXTURAS
        // =====================================================================
        static Dictionary<string, Texture2D> ImportTextures()
        {
            var result = new Dictionary<string, Texture2D>();
            if (!Directory.Exists(TexturesDir)) return result;

            foreach (var file in Directory.GetFiles(TexturesDir, "*.png"))
            {
                var name = Path.GetFileNameWithoutExtension(file);
                var ti = AssetImporter.GetAtPath(file) as TextureImporter;
                if (ti == null) continue;

                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = name.EndsWith("_albedo");
                ti.alphaIsTransparency = false;
                ti.npotScale = TextureImporterNPOTScale.ToNearest;
                ti.wrapMode = TextureWrapMode.Repeat;
                ti.filterMode = FilterMode.Bilinear;
                ti.mipmapEnabled = true;
                ti.anisoLevel = 4;
                ti.maxTextureSize = 1024;
                ti.compressionQuality = 100;
                ti.SaveAndReimport();

                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(file);
                if (tex != null) result[name] = tex;
            }
            return result;
        }

        // =====================================================================
        // 2. MATERIAIS URP
        // =====================================================================
        static Dictionary<string, Material> CreateMaterials(Dictionary<string, Texture2D> textures)
        {
            var result = new Dictionary<string, Material>();
            var urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogError("[StadiumImportLab] Shader URP/Lit não encontrado.");
                return result;
            }

            void Create(string matName, Color baseColor, float metallic, float smoothness,
                        string albedoKey = null, string normalKey = null, string roughnessKey = null,
                        float emission = 0f, Color emissionColor = default(Color))
            {
                var path = $"{MatsDir}/{matName}.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null)
                {
                    mat = new Material(urpLit);
                    AssetDatabase.CreateAsset(mat, path);
                }

                mat.name = matName;
                mat.SetColor("_BaseColor", baseColor);
                mat.SetFloat("_Metallic", metallic);
                mat.SetFloat("_Smoothness", smoothness);

                if (!string.IsNullOrEmpty(albedoKey) && textures.TryGetValue(albedoKey, out var aTex))
                    mat.SetTexture("_BaseMap", aTex);
                if (!string.IsNullOrEmpty(normalKey) && textures.TryGetValue(normalKey, out var nTex))
                {
                    mat.SetTexture("_BumpMap", nTex);
                    mat.EnableKeyword("_NORMALMAP");
                }
                if (!string.IsNullOrEmpty(roughnessKey) && textures.TryGetValue(roughnessKey, out var rTex))
                {
                    // URP usa _Smoothness (1 - roughness). Aplicar roughness como 1-smoothness.
                    mat.SetFloat("_Smoothness", 1f - smoothness);
                    // Nota: URP Lit não usa _OcclusionMap diretamente; roughness via _Smoothness.
                }
                if (emission > 0f)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", emissionColor == default(Color) ? Color.white : emissionColor);
                    mat.SetFloat("_EmissionStrength", emission);
                }

                AssetDatabase.SaveAssets();
                result[matName] = mat;
            }

            // Grama
            Create("Mat_Grass", new Color(0.18f, 0.45f, 0.12f), 0f, 0.1f,
                "grass_albedo", "grass_normal", "grass_roughness");
            // Linha branca
            Create("Mat_WhiteLine", new Color(0.95f, 0.95f, 0.95f), 0f, 0.4f);
            // Concreto
            Create("Mat_Concrete", new Color(0.62f, 0.60f, 0.58f), 0f, 0.15f,
                "concrete_albedo", "concrete_normal", "concrete_roughness");
            // Aço
            Create("Mat_Steel", new Color(0.55f, 0.55f, 0.57f), 0.9f, 0.7f,
                "steel_albedo", null, "steel_roughness");
            // Assentos vermelho
            Create("Mat_SeatRed", new Color(0.55f, 0.12f, 0.12f), 0f, 0.2f);
            // Assentos azul
            Create("Mat_SeatBlue", new Color(0.12f, 0.30f, 0.60f), 0f, 0.2f);
            // Luz refletor (emissivo)
            Create("Mat_Light", new Color(1f, 0.95f, 0.8f), 0f, 0.1f,
                emission: 3f, emissionColor: new Color(1f, 0.95f, 0.8f));

            return result;
        }

        // =====================================================================
        // 3. MODELOS FBX
        // =====================================================================
        static Dictionary<string, GameObject> ImportModels()
        {
            var result = new Dictionary<string, GameObject>();
            if (!Directory.Exists(ModelsDir)) return result;

            foreach (var file in Directory.GetFiles(ModelsDir, "*.fbx"))
            {
                var name = Path.GetFileNameWithoutExtension(file);
                var ai = AssetImporter.GetAtPath(file) as ModelImporter;
                if (ai == null) continue;

                ai.globalScale = 1f;
                ai.importAnimation = false;
                ai.materialImportMode = ModelImporterMaterialImportMode.None;
                ai.importCameras = false;
                ai.importLights = false;
                ai.importNormals = ModelImporterNormals.Import;
                ai.normalSmoothingAngle = 60f;
                ai.importTangents = ModelImporterTangents.CalculateMikk;
                ai.importVisibility = false;
                ai.SaveAndReimport();

                var go = AssetDatabase.LoadAssetAtPath<GameObject>(file);
                if (go != null)
                {
                    // Marcar como não instanciável diretamente; usado como referência
                    result[name] = go;
                    Debug.Log($"[StadiumImportLab] Modelo importado: {name}");
                }
            }
            return result;
        }

        // =====================================================================
        // 4. PREFAB
        // =====================================================================
        static GameObject BuildPrefab(Dictionary<string, GameObject> models, Dictionary<string, Material> materials)
        {
            var root = new GameObject(PrefabName);
            root.transform.position = Vector3.zero;
            root.transform.rotation = Quaternion.identity;
            root.transform.localScale = Vector3.one;

            void AssignMaterials(GameObject obj, string modelKey, Dictionary<string, Material> mats)
            {
                var renderers = obj.GetComponentsInChildren<Renderer>();
                foreach (var r in renderers)
                {
                    var matName = r.sharedMaterial?.name;
                    var target = string.IsNullOrEmpty(matName) ? null : ResolveMaterial(matName, mats);
                    if (target == null)
                    {
                        var lowerKey = modelKey.ToLowerInvariant();
                        if (lowerKey.Contains("field")) target = GetMat(mats, "Mat_Grass");
                        else if (lowerKey.Contains("stand") || lowerKey.Contains("ads")) target = GetMat(mats, "Mat_Concrete");
                        else if (lowerKey.Contains("goal") || lowerKey.Contains("roof") || lowerKey.Contains("light")) target = GetMat(mats, "Mat_Steel");
                    }
                    if (target != null)
                        r.sharedMaterial = target;
                }
            }

            void InstantiateModel(string key, Vector3 pos, Quaternion rot, Vector3 scale, string parentName = null)
            {
                if (!models.TryGetValue(key, out var prefab)) return;
                var instance = GameObject.Instantiate(prefab, root.transform);
                instance.name = key;
                instance.transform.localPosition = pos;
                instance.transform.localRotation = rot;
                instance.transform.localScale = scale;
                AssignMaterials(instance, key, materials);

                // Colisores simples para estática
                foreach (var c in instance.GetComponentsInChildren<MeshRenderer>())
                {
                    var go = c.gameObject;
                    if (go.GetComponent<MeshCollider>() == null)
                    {
                        var mc = go.AddComponent<MeshCollider>();
                        mc.convex = false;
                    }
                }
            }

            // Montagem do estádio (posições aproximadas em metros, centro do campo = 0,0,0)
            InstantiateModel("stadium_field", Vector3.zero, Quaternion.identity, Vector3.one);
            InstantiateModel("stadium_stands", Vector3.zero, Quaternion.identity, Vector3.one);
            InstantiateModel("stadium_roof", Vector3.zero, Quaternion.identity, Vector3.one);
            InstantiateModel("stadium_lights", Vector3.zero, Quaternion.identity, Vector3.one);
            InstantiateModel("stadium_goals", Vector3.zero, Quaternion.identity, Vector3.one);
            InstantiateModel("stadium_ads", Vector3.zero, Quaternion.identity, Vector3.one);

            // Criar prefab
            EnsureFolders();
            var prefabPath = $"{PrefabsDir}/{PrefabName}.prefab";
            if (File.Exists(prefabPath)) AssetDatabase.DeleteAsset(prefabPath);
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            GameObject.DestroyImmediate(root);

            return prefab;
        }

        static Material ResolveMaterial(string blenderMatName, Dictionary<string, Material> mats)
        {
            if (mats.TryGetValue(blenderMatName, out var m)) return m;
            // Fallbacks por contenção de nome
            var lower = blenderMatName.ToLowerInvariant();
            if (lower.Contains("grass")) return GetMat(mats, "Mat_Grass");
            if (lower.Contains("concrete")) return GetMat(mats, "Mat_Concrete");
            if (lower.Contains("steel")) return GetMat(mats, "Mat_Steel");
            if (lower.Contains("seat_red")) return GetMat(mats, "Mat_SeatRed");
            if (lower.Contains("seat_blue")) return GetMat(mats, "Mat_SeatBlue");
            if (lower.Contains("white")) return GetMat(mats, "Mat_WhiteLine");
            if (lower.Contains("light")) return GetMat(mats, "Mat_Light");
            return GetMat(mats, "Mat_Concrete");
        }

        static Material GetMat(Dictionary<string, Material> mats, string name)
        {
            return mats.TryGetValue(name, out var m) ? m : null;
        }

        // =====================================================================
        // 5. CENA
        // =====================================================================
        static void BuildScene(GameObject prefab)
        {
            EnsureFolders();
            var scenePath = $"{ScenesDir}/{SceneName}";

            // Criar nova cena
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Instanciar prefab na cena
            var instance = GameObject.Instantiate(prefab);
            instance.name = PrefabName;

            // Câmeras de preview (5 ângulos)
            CreateCamera("Cam_Wide", new Vector3(0, -90, 45), new Vector3(65, 0, 0));
            CreateCamera("Cam_Side", new Vector3(-110, -30, 35), new Vector3(70, 10, -20));
            CreateCamera("Cam_Field", new Vector3(0, -85, 25), new Vector3(55, 0, 0));
            CreateCamera("Cam_Grass", new Vector3(0, 0.6f, 20), new Vector3(10, 0, 0));
            CreateCamera("Cam_Stands", new Vector3(0, 20, -55), new Vector3(15, 0, 0));

            var sun = new GameObject("PreviewSun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);

            // Luz ambiente suave
            RenderSettings.ambientLight = new Color(0.5f, 0.5f, 0.5f);
            RenderSettings.ambientMode = AmbientMode.Skybox;

            // Salvar cena
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[StadiumImportLab] Cena salva: {scenePath}");
        }

        static void CreateCamera(string name, Vector3 pos, Vector3 euler)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(euler);
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 45f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 500f;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(0.4f, 0.6f, 0.8f);
            cam.tag = "MainCamera";
            cam.enabled = name == "Cam_Wide";
        }
    }
}
#endif
