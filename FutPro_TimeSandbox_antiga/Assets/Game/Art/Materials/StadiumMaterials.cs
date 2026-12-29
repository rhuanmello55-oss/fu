#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

namespace FutPro.StadiumTools
{
    /// <summary>
    /// StadiumMaterials - Criação de materiais PBR para o estádio Meridiano FC.
    /// Utiliza a paleta oficial: Marinho #0E2240, Marfim #F3EEE4, Cobre #C9842A.
    /// Grama com tom natural de estádio profissional.
    /// </summary>
    public class StadiumMaterials
    {
        // Campos da paleta Meridiano FC
        private static readonly Color MARINHO = new Color32(14, 34, 64, 255);   // #0E2240
        public static readonly Color MARFIM = new Color32(243, 238, 228, 255);  // #F3EEE4
        private static readonly Color COBRE = new Color32(201, 132, 42, 255);   // #C9842A

        // Tom natural de grama de estádio (musgo #2F5A3A)
        private static readonly Color GRAMA_NATURAL = new Color32(47, 90, 58, 255); // #2F5A3A

        // --- Material 1: Grama Natural ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Grama Natural")]
        public static Material CreateGramaNaturalMaterial()
        {
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/Game/Art/Materials/Stadium/GramaNatural.mat");
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));

            // Configuração PBR para grama - TOM VERDE NATURAL, não marinho/marfim
            material.SetColor("_BaseColor", GRAMA_NATURAL);
            material.SetFloat("_Metallic", 0.0f);
            material.SetFloat("_Smoothness", 0.3f);
            material.SetVector("_EmissionColor", Color.black);

            // Padrão de grama - listras sutis para realismo
            Texture2D grassPattern = CreateGrassPattern();
            material.mainTexture = grassPattern;
            material.mainTexture.wrapMode = TextureWrapMode.Repeat;

            // Normal map sutil para textura de grama
            material.SetFloat("_BumpScale", 0.5f);

            AssetDatabase.CreateAsset(material, path);
            AssetDatabase.ImportAsset(path);
            AssetDatabase.SaveAssets();

            EditorUtility.DisplayDialog("Material criado", "Material Grama Natural criado em: " + path, "OK");
            return material;
        }

        private static Texture2D CreateGrassPattern()
        {
            int width = 512;
            int height = 512;
            Color[] pixels = new Color[width * height];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Tom base de grama natural
                    Color baseColor = GRAMA_NATURAL;

                    // Variação natural sutil (musgo e luz)
                    float noise = Mathf.PerlinNoise(x * 0.02f, y * 0.02f);
                    float variation = 0.15f * noise;

                    // Listras sutis de corte a cada 32 pixels (linhas de corte da grama)
                    bool stripe = (x / 32) % 2 == 0;
                    if (stripe)
                        variation -= 0.08f;

                    pixels[y * width + x] = baseColor + new Color(variation, variation * 0.8f, variation * 0.5f, 0f);
                }
            }
            Texture2D texture = new Texture2D(width, height);
            texture.SetPixels(pixels);
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;
            texture.Apply();
            return texture;
        }

        // --- Material 2: Concreto (Arquibancadas, suportes) ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Concreto")]
        public static Material CreateConcretoMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", MARFIM);
            material.SetFloat("_Metallic", 0.05f);
            material.SetFloat("_Smoothness", 0.4f);
            return material;
        }

        // --- Material 3: Metal (Estruturas de cobertura, refletores, traves) ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Metal")]
        public static Material CreateMetalMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", COBRE);
            material.SetFloat("_Metallic", 0.85f);
            material.SetFloat("_Smoothness", 0.5f);
            material.SetColor("_EmissionColor", Color.black);
            return material;
        }

        // --- Material 4: Vidro/Iluminação (Painéis publicitários) ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Vidro")]
        public static Material CreateVidroMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            material.SetColor("_Color", Color.white);
            material.SetFloat("_Mode", 3); // Transparent
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.SetInt("_ZTest", (int)CompareFunction.LessEqual);
            material.renderQueue = 3000;
            return material;
        }

        // --- Material 5: Linhas brancas do campo ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Linha Branca")]
        public static Material CreateWhiteLineMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", new Color32(245, 245, 245, 255));
            material.SetFloat("_Metallic", 0.0f);
            material.SetFloat("_Smoothness", 0.3f);
            return material;
        }

        // --- Material 6: Assentos (Vermelho e Azul da identidade Meridiano FC) ---
        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Assento Vermelho")]
        public static Material CreateSeatRedMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", new Color32(160, 30, 30, 255));
            material.SetFloat("_Metallic", 0.0f);
            material.SetFloat("_Smoothness", 0.5f);
            return material;
        }

        [UnityEditor.MenuItem("FutPro/Create Stadium/Material - Assento Azul")]
        public static Material CreateSeatBlueMaterial()
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", new Color32(30, 60, 120, 255));
            material.SetFloat("_Metallic", 0.0f);
            material.SetFloat("_Smoothness", 0.5f);
            return material;
        }
    }
}
#endif
