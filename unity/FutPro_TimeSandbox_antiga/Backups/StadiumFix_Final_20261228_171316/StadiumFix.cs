using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FutPro.StadiumFix
{
    public static class StadiumFix
    {
        const string Root = "Assets/ExternalAnimationTests/Stadium/";
        const string ScenePath = Root + "Scenes/StadiumPreview.unity";
        const string Materials = Root + "Materials/";
        const string Models = Root + "Models/";
        const string Prefab = Root + "Prefabs/FutPro_Stadium_Preview.prefab";
        const string GrassTexture = Root + "Textures/StadiumFix_GrassGenerated.asset";

        static readonly string[] MaterialPaths =
        {
            Materials + "Mat_Grass.mat", Materials + "Mat_Concrete.mat", Materials + "Mat_Light.mat",
            Materials + "Mat_SeatBlue.mat", Materials + "Mat_SeatRed.mat", Materials + "Mat_Steel.mat",
            Materials + "Mat_WhiteLine.mat"
        };

        static readonly string[] ModelPaths =
        {
            Models + "stadium_ads.fbx", Models + "stadium_field.fbx", Models + "stadium_goals.fbx",
            Models + "stadium_lights.fbx", Models + "stadium_roof.fbx", Models + "stadium_stands.fbx"
        };

        [MenuItem("FutPro/Stadium/Fix Visual Issues")]
        public static void FixStadiumVisuals()
        {
            if (!IsPreviewSceneActive())
            {
                EditorUtility.DisplayDialog("Stadium Fix", "Abra exatamente Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity antes de executar.", "OK");
                return;
            }
            FixGrassMaterial();
            FixStandMaterials();
            FixLighting();
            ReimportPreviewAssets();
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[StadiumFix] Correções aplicadas somente ao StadiumPreview.");
            EditorUtility.DisplayDialog("Stadium Fix", "Correções do preview aplicadas.", "OK");
        }

        static bool IsPreviewSceneActive() => string.Equals(SceneManager.GetActiveScene().path, ScenePath, StringComparison.OrdinalIgnoreCase);

        static Material LoadMaterial(string name) => AssetDatabase.LoadAssetAtPath<Material>(Materials + name);

        static void FixGrassMaterial()
        {
            var mat = LoadMaterial("Mat_Grass.mat");
            if (mat == null) return;
            mat.shader = Shader.Find("Universal Render Pipeline/Lit") ?? mat.shader;
            mat.SetColor("_BaseColor", new Color32(34, 139, 34, 255));
            mat.SetFloat("_Metallic", 0.05f);
            mat.SetFloat("_Smoothness", 0.4f);
            if (mat.mainTexture == null)
            {
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(GrassTexture);
                if (tex == null) { tex = CreateGrassTexture(); AssetDatabase.CreateAsset(tex, GrassTexture); }
                mat.mainTexture = tex;
            }
            EditorUtility.SetDirty(mat);
        }

        static Texture2D CreateGrassTexture()
        {
            const int size = 512;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { name = "StadiumFix_GrassGenerated", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            var pixels = new Color[size * size];
            for (var i = 0; i < pixels.Length; i++)
            {
                var noise = Mathf.PerlinNoise(i % size * 0.01f, i / size * 0.01f);
                pixels[i] = Color.Lerp(new Color(0.2f, 0.5f, 0.1f), new Color(0.3f, 0.6f, 0.2f), noise * 0.5f);
            }
            tex.SetPixels(pixels); tex.Apply(true, false); return tex;
        }

        static void FixStandMaterials()
        {
            foreach (var path in MaterialPaths)
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null) continue;
                mat.shader = Shader.Find("Universal Render Pipeline/Lit") ?? mat.shader;
                if (mat.mainTexture == null) mat.SetColor("_BaseColor", new Color32(243, 238, 228, 255));
                mat.SetFloat("_Metallic", 0.1f); mat.SetFloat("_Smoothness", 0.8f); EditorUtility.SetDirty(mat);
            }
        }

        static void FixLighting()
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var light in root.GetComponentsInChildren<Light>(true))
                {
                    if (light.type == LightType.Directional || light.type == LightType.Point) light.intensity = 1f;
                    light.shadowStrength = 1f; EditorUtility.SetDirty(light);
                }
            RenderSettings.ambientLight = new Color32(50, 50, 50, 255); RenderSettings.fog = false; EditorUtility.SetDirtyRenderSettings();
        }

        static void ReimportPreviewAssets()
        {
            foreach (var path in ModelPaths) if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            foreach (var path in MaterialPaths) if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            if (AssetDatabase.LoadMainAssetAtPath(Prefab) != null) AssetDatabase.ImportAsset(Prefab, ImportAssetOptions.ForceUpdate);
        }
    }
}
