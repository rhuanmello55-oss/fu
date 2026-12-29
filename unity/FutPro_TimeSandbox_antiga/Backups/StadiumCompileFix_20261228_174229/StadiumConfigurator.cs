#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace FutPro.StadiumTools
{
    /// <summary>
    /// StadiumConfigurator - Monta o prefab completo do estádio Meridiano FC.
    /// Usa os modelos FBX importados do sandbox (não cubos primitivos).
    /// Corrigido: escala 1:1 (1 unidade = 1 metro), materiais PBR corretos,
    /// modelos reais para todos os componentes.
    /// </summary>
    public class StadiumConfigurator : EditorWindow
    {
        // Caminhos dos modelos importados (mesmos usados pelo StadiumImportLab)
        const string ModelsRoot = "Assets/ExternalAnimationTests/Stadium/Models/";
        const string TexturesRoot = "Assets/ExternalAnimationTests/Stadium/Textures/";
        const string PrefabsRoot = "Assets/ExternalAnimationTests/Stadium/Prefabs/";
        const string ScenesRoot = "Assets/ExternalAnimationTests/Stadium/Scenes/";

        const string StadiumFieldPath = ModelsRoot + "stadium_field.fbx";
        const string StadiumStandsPath = ModelsRoot + "stadium_stands.fbx";
        const string StadiumRoofPath = ModelsRoot + "stadium_roof.fbx";
        const string StadiumLightsPath = ModelsRoot + "stadium_lights.fbx";
        const string StadiumGoalsPath = ModelsRoot + "stadium_goals.fbx";
        const string StadiumAdsPath = ModelsRoot + "stadium_ads.fbx";

        const string OutputPrefabPath = PrefabsRoot + "FutPro_Stadium_Preview.prefab";
        const string OutputScenePath = ScenesRoot + "StadiumPreview.unity";

        [MenuItem("FutPro/Build Stadium/Reconstruir Estádio Meridiano FC (Preview)", priority = 100)]
        public static void CreateStadiumPrefab()
        {
            // Validar que os modelos existem
            if (!ValidateModels())
                return;

            // Configurar importação de todos os modelos (escala 1:1)
            ConfigureModelImport(StadiumFieldPath);
            ConfigureModelImport(StadiumStandsPath);
            ConfigureModelImport(StadiumRoofPath);
            ConfigureModelImport(StadiumLightsPath);
            ConfigureModelImport(StadiumGoalsPath);
            ConfigureModelImport(StadiumAdsPath);

            AssetDatabase.Refresh();

            // Carregar modelos como prefabs temporários para instanciar
            var fieldModel = AssetDatabase.LoadAssetAtPath<GameObject>(StadiumFieldPath);
            var standsModel = AssetDatabase.LoadAssetAtPath<GameObject>(StadiumStandsPath);
            var roofModel = AssetDatabase.LoadAssetAtPath<GameObject>(StadiumRoofPath);
            var lightsModel = AssetDatabase.LoadAssetAtPath<GameObject>(StadiumLightsPath);
            var goalsModel = AssetDatabase.LoadAssetAtPath<GameObject>(StadiumGoalsPath);
            var adsModel = AssetDatabase.LoadAssetAtPath<GameObject>(StadiumAdsPath);

            if (fieldModel == null || standsModel == null || roofModel == null ||
                lightsModel == null || goalsModel == null || adsModel == null)
            {
                EditorUtility.DisplayDialog("Erro", "Falha ao carregar um ou mais modelos FBX. Verifique a importação.", "OK");
                return;
            }

            // Criar objeto raiz do estádio
            var stadiumRoot = new GameObject("Stadium_MeridianoFC_Preview");
            stadiumRoot.transform.position = Vector3.zero;
            stadiumRoot.transform.rotation = Quaternion.identity;
            stadiumRoot.transform.localScale = Vector3.one;

            // Instanciar cada modelo na posição correta (centro do campo = 0,0,0)
            // O campo já está centralizado nos modelos do sandbox
            InstantiateModel(stadiumModel: fieldModel, parent: stadiumRoot.transform, name: "Campo",
                pos: Vector3.zero, rot: Quaternion.identity, scale: Vector3.one);
            InstantiateModel(stadiumModel: standsModel, parent: stadiumRoot.transform, name: "Arquibancadas",
                pos: Vector3.zero, rot: Quaternion.identity, scale: Vector3.one);
            InstantiateModel(stadiumModel: roofModel, parent: stadiumRoot.transform, name: "Cobertura",
                pos: Vector3.zero, rot: Quaternion.identity, scale: Vector3.one);
            InstantiateModel(stadiumModel: lightsModel, parent: stadiumRoot.transform, name: "Refletores",
                pos: Vector3.zero, rot: Quaternion.identity, scale: Vector3.one);
            InstantiateModel(stadiumModel: goalsModel, parent: stadiumRoot.transform, name: "Gols",
                pos: Vector3.zero, rot: Quaternion.identity, scale: Vector3.one);
            InstantiateModel(stadiumModel: adsModel, parent: stadiumRoot.transform, name: "Publicidade",
                pos: Vector3.zero, rot: Quaternion.identity, scale: Vector3.one);

            // Configurar iluminação do estádio
            SetupStadiumLighting(stadiumRoot.transform);

            // Salvar prefab
            var prefab = PrefabUtility.SaveAsPrefabAsset(stadiumRoot, OutputPrefabPath);
            GameObject.DestroyImmediate(stadiumRoot);

            // Criar/atualizar cena de preview com 5 câmeras
            CreatePreviewScene();

            EditorUtility.DisplayDialog("Sucesso",
                "Estádio Meridiano FC reconstruído com sucesso!\n" +
                "Prefab: " + OutputPrefabPath + "\n" +
                "Cena: " + OutputScenePath,
                "OK");

            Debug.Log("[StadiumConfigurator] Estádio reconstruído: " + OutputPrefabPath);
        }

        static bool ValidateModels()
        {
            var missing = new List<string>();
            foreach (var path in new[] { StadiumFieldPath, StadiumStandsPath, StadiumRoofPath,
                                         StadiumLightsPath, StadiumGoalsPath, StadiumAdsPath })
            {
                if (!System.IO.File.Exists(path))
                    missing.Add(path);
            }

            if (missing.Count > 0)
            {
                var msg = "Modelos não encontrados:\n" + string.Join("\n", missing) +
                          "\n\nExecute primeiro: Tools > FutPro > Stadium > Importar Estádio (Preview)";
                EditorUtility.DisplayDialog("Modelos ausentes", msg, "OK");
                return false;
            }
            return true;
        }

        static void ConfigureModelImport(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) return;

            importer.globalScale = 1f;          // 1 unidade = 1 metro (não 0.01!)
            importer.fileScale = 1f;
            importer.importAnimation = false;
            importer.importMaterials = true;    // Importar materiais do FBX
            importer.importCameras = false;
            importer.importLights = false;
            importer.normalImportMode = ModelImporterNormals.Import;
            importer.normalSmoothingAngle = 60f;
            importer.importTangents = ModelImporterTangents.ComputeMikkT;
            importer.importVisibility = false;
            importer.SaveAndReimport();
        }

        static void InstantiateModel(GameObject stadiumModel, Transform parent, string name,
            Vector3 pos, Quaternion rot, Vector3 scale)
        {
            var instance = GameObject.Instantiate(stadiumModel, parent);
            instance.name = name;
            instance.transform.localPosition = pos;
            instance.transform.localRotation = rot;
            instance.transform.localScale = scale;

            // Garantir que MeshRenderers usem sombras corretamente
            foreach (var renderer in instance.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                renderer.receiveShadows = true;
            }

            // Adicionar MeshCollider em objetos estáticos (sem collider existente)
            foreach (var filter in instance.GetComponentsInChildren<MeshFilter>(true))
            {
                var go = filter.gameObject;
                if (go.GetComponent<Collider>() == null)
                {
                    var mc = go.AddComponent<MeshCollider>();
                    mc.convex = false;
                }
            }
        }

        static void SetupStadiumLighting(Transform root)
        {
            // Luz direcional (sol) - iluminação principal
            var sunGo = new GameObject("Sun");
            sunGo.transform.SetParent(root, false);
            sunGo.transform.position = new Vector3(50f, 80f, 30f);
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var sunLight = sunGo.AddComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.color = Color.white;
            sunLight.intensity = 1.2f;
            sunLight.shadows = LightShadows.Soft;
            sunLight.shadowStrength = 0.7f;

            // Luz preenchimento (fill) - suave, de baixo
            var fillGo = new GameObject("FillLight");
            fillGo.transform.SetParent(root, false);
            fillGo.transform.position = new Vector3(0f, 20f, -50f);
            var fillLight = fillGo.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.color = new Color(0.9f, 0.95f, 1f);
            fillLight.intensity = 0.4f;
            fillLight.range = 120f;

            // Configurações de render
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientLight = new Color(0.4f, 0.4f, 0.4f);
            RenderSettings.fog = false;
        }

        static void CreatePreviewScene()
        {
            // Criar nova cena vazia
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Instanciar o prefab na cena
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(OutputPrefabPath);
            if (prefab == null)
            {
                Debug.LogError("[StadiumConfigurator] Prefab não encontrado para cena de preview.");
                return;
            }

            var instance = GameObject.Instantiate(prefab);
            instance.name = "Stadium_MeridianoFC_Preview";

            // Criar 5 câmeras de preview
            CreateCamera("Cam_Wide", new Vector3(0, -90, 45), new Vector3(65, 0, 0));
            CreateCamera("Cam_Side", new Vector3(-110, -30, 35), new Vector3(70, 10, -20));
            CreateCamera("Cam_Field", new Vector3(0, -85, 25), new Vector3(55, 0, 0));
            CreateCamera("Cam_Grass", new Vector3(0, 0.8f, 20), new Vector3(10, 0, 0));
            CreateCamera("Cam_Stands", new Vector3(0, 20, -55), new Vector3(15, 0, 0));

            // Salvar cena
            EditorSceneManager.SaveScene(scene, OutputScenePath);
            Debug.Log("[StadiumConfigurator] Cena de preview salva: " + OutputScenePath);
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
            cam.backgroundColor = new Color(0.2f, 0.3f, 0.4f);
            cam.tag = "MainCamera";
        }
    }
}
#endif
