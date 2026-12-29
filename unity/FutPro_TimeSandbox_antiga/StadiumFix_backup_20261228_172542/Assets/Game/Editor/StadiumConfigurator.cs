using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.Rendering;
using FutPro.StadiumTools;

namespace FutPro.StadiumTools
{
    /// <summary>
    /// StadiumConfigurator - Monta o prefab completo do estádio Meridiano FC.
    /// Inclui campo, arquibancadas, cobertura, luzes, gols e propaganda.
    /// </summary>
    public class StadiumConfigurator : EditorWindow
    {
        [MenuItem("FutPro/Build Stadium/Prefab do Estádio Meridiano FC")]
        public static void CreateStadiumPrefab()
        {
            // Caminhos dos modelos importados
            string stadiumFieldPath = "Assets/Game/Art/Environment/Stadium/stadium_field.fbx";
            string stadiumStandsPath = "Assets/Game/Art/Environment/Stadium/stadium_stands.fbx";
            string stadiumRoofPath = "Assets/Game/Art/Environment/Stadium/stadium_roof.fbx";
            string stadiumLightsPath = "Assets/Game/Art/Environment/Stadium/stadium_lights.fbx";
            string stadiumGoalsPath = "Assets/Game/Art/Environment/Stadium/stadium_goals.fbx";
            string stadiumAdsPath = "Assets/Game/Art/Environment/Stadium/stadium_ads.fbx";

            // Verificar se os arquivos existem
            if (!AssetDatabase.IsValidFolder("Assets/Game/Art/Environment/Stadium"))
            {
                EditorUtility.DisplayDialog("Erro", "Pasta de estádio não encontrada.", "OK");
                return;
            }

            // Criar objeto raiz do estádio
            GameObject stadiumRoot = new GameObject("Stadium_MeridianoFC");
            stadiumRoot.hideFlags = HideFlags.HideAndDontSave;
            stadiumRoot.transform.position = Vector3.zero;
            stadiumRoot.transform.localScale = Vector3.one;

            // Adicionar MeshFilter e MeshRenderer para o campo
            MeshFilter fieldMeshFilter = stadiumRoot.AddComponent<MeshFilter>();
            MeshRenderer fieldMeshRenderer = stadiumRoot.AddComponent<MeshRenderer>();

            // Carregar o modelo do campo
            ModelImporter fieldImporter = AssetImporter.GetAtPath("Assets/Game/Art/Environment/Stadium/stadium_field.fbx") as ModelImporter;
            if (fieldImporter != null)
            {
                fieldImporter.globalScale = 0.01f;
                fieldImporter.optimizeMeshPolygons = true;
                fieldImporter.optimizeMeshVertices = true;
                fieldImporter.addCollider = false;
                fieldImporter.SaveAndReimport();
            }

            ConfigureStadiumTextureCompression("Assets/Game/Art/Environment/Stadium");

            // Persistir uma cópia editável da malha importada, sem alterar o FBX.
            AssetDatabase.Refresh();
            Mesh fieldMesh = SaveFieldMeshAsset(
                stadiumFieldPath,
                "Assets/Game/Art/Environment/Stadium/stadium_field.asset");
            if (fieldMesh != null)
            {
                fieldMeshFilter.sharedMesh = fieldMesh;
                fieldMeshRenderer.sharedMaterial = MaterialFinder.GetMaterial("Grama Natural");
            }

            // --- ADICIONAR ARQUIBANCADAS ---
            GameObject stands = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stands.name = "Arquibancadas";
            stands.transform.parent = stadiumRoot.transform;
            stands.transform.localPosition = new Vector3(0f, -1.5f, 0f); // Abaixo do campo
            stands.transform.localScale = new Vector3(100f, 20f, 80f);
            stands.transform.localRotation = Quaternion.Euler(0, 180f, 0);

            MeshCollider standsCollider = stands.AddComponent<MeshCollider>();
            standsCollider.convex = true;

            // Aplicar material de concreto às arquibancadas
            MeshRenderer standsRenderer = stands.AddComponent<MeshRenderer>();
            standsRenderer.material = MaterialFinder.GetMaterial("Concreto");

            // --- ADICIONAR COBERTURA ---
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Cobertura";
            roof.transform.parent = stadiumRoot.transform;
            roof.transform.localPosition = new Vector3(0f, 8f, 0f);
            roof.transform.localScale = new Vector3(100f, 5f, 80f);
            roof.transform.localRotation = Quaternion.Euler(0, 180f, 0);

            MeshCollider roofCollider = roof.AddComponent<MeshCollider>();
            roofCollider.convex = true;

            MeshRenderer roofRenderer = roof.AddComponent<MeshRenderer>();
            roofRenderer.material = MaterialFinder.GetMaterial("Metal");

            // --- ADICIONAR LIGHTS (Refletores) ---
            GameObject lights = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lights.name = "Refletores";
            lights.transform.parent = stadiumRoot.transform;
            lights.transform.localPosition = new Vector3(0f, 15f, 25f);
            lights.transform.localScale = new Vector3(2f, 20f, 2f);
            lights.transform.localRotation = Quaternion.Euler(90f, 0, 0);

            MeshRenderer lightsRenderer = lights.AddComponent<MeshRenderer>();
            lightsRenderer.material = MaterialFinder.GetMaterial("Metal");

            // --- ADICIONAR GOLS ---
            GameObject goals = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            goals.name = "Gols";
            goals.transform.parent = stadiumRoot.transform;
            goals.transform.localPosition = new Vector3(0f, 2.2f, -38f);
            goals.transform.localScale = new Vector3(8f, 2.4f, 0.2f);
            goals.transform.localRotation = Quaternion.Euler(0, 90f, 0);

            MeshRenderer goalsRenderer = goals.AddComponent<MeshRenderer>();
            goalsRenderer.material = MaterialFinder.GetMaterial("Metal");

            // --- ADICIONAR PUBLICIDADE ---
            GameObject ads = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ads.name = "Publicidade";
            ads.transform.parent = stadiumRoot.transform;
            ads.transform.localPosition = new Vector3(0f, 4f, 0f);
            ads.transform.localScale = new Vector3(50f, 0.5f, 20f);
            ads.transform.localRotation = Quaternion.Euler(0, 0, 0);

            MeshRenderer adsRenderer = ads.AddComponent<MeshRenderer>();
            adsRenderer.material = MaterialFinder.GetMaterial("Vidro");

            // --- ILUMINAÇÃO AMBIENTE ---
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = StadiumMaterials.MARFIM * 0.2f;

            // --- ILUMINAÇÃO DIRECIONAL (Sol) ---
            GameObject directionalLight = new GameObject("Sun");
            directionalLight.transform.parent = stadiumRoot.transform;
            directionalLight.transform.localPosition = new Vector3(0f, 50f, 0f);
            directionalLight.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            Light directionalLightComponent = directionalLight.AddComponent<Light>();
            directionalLightComponent.type = LightType.Directional;
            directionalLightComponent.color = Color.white;
            directionalLightComponent.intensity = 1.0f;

            // Salvar prefab
            string prefabPath = "Assets/Game/Prefabs/Stadium/MeridianoFC_Stadium.prefab";
            PrefabUtility.SaveAsPrefabAsset(stadiumRoot, prefabPath);
            PrefabUtility.UnpackPrefabInstance(
                stadiumRoot,
                PrefabUnpackMode.Completely,
                InteractionMode.AutomatedAction);

            EditorUtility.DisplayDialog("Sucesso", "Prefab do estádio Meridiano FC criado em: " + prefabPath, "OK");
            Debug.Log("[StadiumConfigurator] Prefab criado com sucesso!");
        }

        static void ConfigureStadiumTextureCompression(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder)) return;

            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null || importer.textureCompression == TextureImporterCompression.Compressed)
                    continue;

                importer.textureCompression = TextureImporterCompression.Compressed;
                importer.SaveAndReimport();
            }
        }

        static Mesh SaveFieldMeshAsset(string modelPath, string meshAssetPath)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath);
            if (existing != null) return existing;

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            var filter = model != null ? model.GetComponentInChildren<MeshFilter>(true) : null;
            if (filter == null || filter.sharedMesh == null)
            {
                Debug.LogError($"[StadiumConfigurator] Nenhuma MeshFilter com malha foi encontrada em {modelPath}.");
                return null;
            }

            var meshCopy = Object.Instantiate(filter.sharedMesh);
            meshCopy.name = "stadium_field";
            AssetDatabase.CreateAsset(meshCopy, meshAssetPath);
            AssetDatabase.SaveAssets();
            return AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath);
        }
    }

    /// <summary>
    /// MaterialFinder - Helper para encontrar materiais pelo nome.
    /// </summary>
    public static class MaterialFinder
    {
        private static Dictionary<string, Material> materialCache = new Dictionary<string, Material>();

        public static Material GetMaterial(string materialName)
        {
            // Verificar cache
            if (materialCache.TryGetValue(materialName, out Material mat))
                return mat;

            // Buscar ou criar material
            switch (materialName)
            {
                case "Grama Natural":
                    mat = StadiumMaterials.CreateGramaNaturalMaterial();
                    break;
                case "Concreto":
                    mat = StadiumMaterials.CreateConcretoMaterial();
                    break;
                case "Metal":
                    mat = StadiumMaterials.CreateMetalMaterial();
                    break;
                case "Vidro":
                    mat = StadiumMaterials.CreateVidroMaterial();
                    break;
                default:
                    mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                    mat.SetColor("_BaseColor", Color.gray);
                    break;
            }

            materialCache[materialName] = mat;
            return mat;
        }
    }
}
