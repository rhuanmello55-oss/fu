using UnityEditor;
using UnityEngine;
using UnityEngine.U2D;

namespace FutPro.StadiumFix
{
    /// <summary>
    /// StadiumFix - Correções visuais para o estádio Meridiano FC.
    /// Resolve problemas de iluminação "escura" e aparência "fragmentada".
    /// </summary>
    public class StadiumFix : EditorWindow
    {
        [MenuItem("FutPro/Stadium/Fix Visual Issues")]
        public static void FixStadiumVisuals()
        {
            FixGrassMaterial();
            FixStandMaterials();
            FixLighting();
            ReimportAllAssets();
            EditorUtility.DisplayDialog("Stadium Fix", "Correções visuais aplicadas com sucesso!", "OK");
        }

        private static void FixGrassMaterial()
        {
            // Encontrar e corrigir o material da grama
            string[] guids = AssetDatabase.FindAssets("t:Material");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("Stadium") && path.Contains("Grama"))
                {
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (mat != null)
                    {
                        // Configurar material PBR para grama
                        mat.shader = Shader.Find("Universal Render Pipeline/Lit");
                        mat.SetColor("_BaseColor", new Color32(34, 139, 34, 255)); // Verde grama natural
                        mat.SetFloat("_Metallic", 0.05f);
                        mat.SetFloat("_Smoothness", 0.4f);
                        
                        // Criar textura de grama procedural se não existir
                        if (mat.mainTexture == null)
                        {
                            Texture2D grassTex = CreateGrassTexture();
                            mat.mainTexture = grassTex;
                        }
                        
                        // Configurar normais
                        mat.SetTexture("_BumpMap", mat.mainTexture);
                        mat.SetFloat("_BumpScale", 5.0f);
                        
                        EditorUtility.SetDirty(mat);
                    }
                }
            }
            AssetDatabase.SaveAssets();
        }

        private static Texture2D CreateGrassTexture()
        {
            int width = 512;
            int height = 512;
            Color[] pixels = new Color[width * height];
            
            for (int i = 0; i < width * height; i++)
            {
                // Base color: verde grama natural
                float noise = Mathf.PerlinNoise(i % 512 * 0.01f, (i / 512) * 0.01f);
                Color baseColor = new Color(0.2f, 0.5f, 0.1f); // verde escuro
                Color lighter = new Color(0.3f, 0.6f, 0.2f); // verde mais claro
                pixels[i] = Color.Lerp(baseColor, lighter, noise * 0.5f);
            }
            
            Texture2D tex = new Texture2D(512, 512);
            tex.SetPixels(pixels);
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            tex.Apply();
            return tex;
        }

        private static void FixStandMaterials()
        {
            // Encontrar e corrigir materiais das arquibancadas
            string[] guids = AssetDatabase.FindAssets("t:Material");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("Stadium"))
                {
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (mat != null)
                    {
                        // Configurar material padrão URP
                        mat.shader = Shader.Find("Universal Render Pipeline/Lit");
                        
                        // Verificar se tem textura albedo
                        if (mat.mainTexture == null)
                        {
                            // Definir cor base baseada na paleta Meridiano FC
                            mat.SetColor("_BaseColor", new Color32(243, 238, 228, 255)); // Marfim
                        }
                        
                        mat.SetFloat("_Metallic", 0.1f);
                        mat.SetFloat("_Smoothness", 0.8f);
                        EditorUtility.SetDirty(mat);
                    }
                }
            }
            AssetDatabase.SaveAssets();
        }

        private static void FixLighting()
        {
            // Verificar e corrigir luzes na cena
            Light[] lights = Object.FindObjectsOfType<Light>();
            foreach (Light light in lights)
            {
                // Garantir que as luzes têm intensidade adequada
                if (light.type == LightType.Directional)
                {
                    light.intensity = 1.0f;
                    light.shadowStrength = 1.0f;
                }
                else if (light.type == LightType.Point)
                {
                    light.intensity = 1.0f;
                }
                else if (light.type == LightType.Ambient)
                {
                    light.intensity = 0.2f;
                }
            }
            
            // Configurar luz ambiente
            RenderSettings.ambientLight = new Color32(50, 50, 50, 255);
            
            // Configurar fog se necessário
            RenderSettings.fog = false;
            
            EditorUtility.SetDirtyRenderSettings();
            AssetDatabase.SaveAssets();
        }

        private static void ReimportAllAssets()
        {
            // Forçar reimportação de todos os assets do estádio
            string[] stadiumGuids = AssetDatabase.FindAssets("t:FBX stadium");
            foreach (string guid in stadiumGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            
            // Reimportar materiais
            string[] matGuids = AssetDatabase.FindAssets("t:Material");
            foreach (string guid in matGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("Stadium"))
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }
            
            // Reimportar prefabs
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("StadiumPreview") || path.Contains("FutPro_Stadium_Preview"))
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }
        }
    }