using UnityEditor;
using UnityEngine;

namespace FutPro.Editor
{
    public class FutProHomeImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (assetPath.IndexOf("/Resources/Menu/Home/") < 0) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
        }

        void OnPreprocessAsset()
        {
            if (assetPath.IndexOf("/Resources/Fonts/") < 0) return;
            var importer = assetImporter as TrueTypeFontImporter;
            if (importer == null) return;
            importer.includeFontData = true;
            importer.fontRenderingMode = FontRenderingMode.Smooth;
        }
    }
}
