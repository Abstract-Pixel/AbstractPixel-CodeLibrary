using UnityEditor;
using UnityEngine;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// One import rule for every module's "Documentation/Images" folder: pictures stay sharp. No compression, no
    /// mipmaps (they blur a picture drawn smaller than its file), the Editor GUI texture type, and colours stored as
    /// they are in the file so nothing looks washed out.
    /// </summary>
    public class DocsImageImporter : AssetPostprocessor
    {
        private const string FolderMarker = "/Documentation/Images/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.Contains(FolderMarker) || assetPath.Contains("/Icons/"))
            {
                return;
            }
            TextureImporter importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.GUI;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.sRGBTexture = true;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 4096;
        }
    }
}
