#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

namespace FutPro.StadiumTools
{
    /// <summary>
    /// StadiumMaterials - Criação de materiais PBR para o estádio Meridiano FC.
    /// Utiliza a paleta oficial: Marinho #0E2240, Marfim #F3EEE4, Cobre #C9842A.
    /// </summary>
    public class StadiumMaterials
    {
        // Campos da paleta Meridiano FC
        private static readonly Color MARINHO = new Color32(14, 34, 64, 255); // #0E2240
        public static readonly Color MARFIM = new Color32(243, 238, 228, 255); // #F3EEE4
        private static readonly Color COBRE = new Color32(201, 132, 42, 255); // #C9842A

        // --- Material 1: Grama Natural ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Grama Natural")]
        public static Material CreateGramaNaturalMaterial()
        {
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Game/Art/Materials/Stadium/GramaNatural.mat");
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            
            // Configuração PBR para grama
            material.SetColor("_BaseColor", MARINHO * 0.3f + MARFIM * 0.7f);
            material.SetFloat("_Metallic", 0.05f);
            material.SetFloat("_Smoothness", 0.4f);
            material.SetVector("_EmissionColor", Color.black);
            
            // Padrão de grama - listras sutis
            // Criar padrão de textura listrada
            Texture2D grassPattern = CreateGrassPattern();
            material.mainTexture = grassPattern;
            
            // Configuração de altura para criar efeito de listras
            material.SetTexture("_BumpMap", grassPattern);
            material.SetFloat("_BumpScale", 5.0f);
            
            AssetDatabase.CreateAsset(material, path);
            AssetDatabase.ImportAsset(path);
            AssetDatabase.SaveAssets();
            
            EditorUtility.DisplayDialog("Material criado", "Material Grama Natural criado em: " + path, "OK");
            return material;
        }

        private static Texture2D CreateGrassPattern()
        {
            int width = 256;
            int height = 256;
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Listras sutis verticais a cada 8 pixels
                    if (x % 8 == 0)
                    {
                        pixels[y * width + x] = MARINHO * 0.5f;
                    }
                    else
                    {
                        // Variação natural de marfim com toques de musgo
                        float noise = Mathf.PerlinNoise(x * 0.01f, y * 0.01f);
                        Color baseColor = MARFIM;
                        Color grassColor = new Color(0.1f, 0.25f, 0.1f); // verde escuro
                        pixels[y * width + x] = Color.Lerp(baseColor, grassColor, noise * 0.3f);
                    }
                }
            }
            Texture2D texture = new Texture2D(width, height);
            texture.SetPixels(pixels);
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply();
            return texture;
        }

        // --- Material 2: Concreto/Asfalto ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Concreto")]
        public static Material CreateConcretoMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", MARFIM);
            material.SetFloat("_Metallic", 0.1f);
            material.SetFloat("_Smoothness", 0.8f);
            return material;
        }

        // --- Material 3: Metal (Estruturas) ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Metal")]
        public static Material CreateMetalMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", COBRE);
            material.SetFloat("_Metallic", 0.9f);
            material.SetFloat("_Smoothness", 0.6f);
            material.SetColor("_EmissionColor", COBRE * 0.2f);
            return material;
        }

        // --- Material 4: Vidro/Iluminação ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Vidro")]
        public static Material CreateVidroMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.SetColor("_Color", Color.clear);
            material.SetFloat("_Mode", 3); // Transparent
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.SetInt("_ZTest", (int)CompareFunction.LessEqual);
            material.renderQueue = 3000;
            return material;
        }
    }
}
#endif
