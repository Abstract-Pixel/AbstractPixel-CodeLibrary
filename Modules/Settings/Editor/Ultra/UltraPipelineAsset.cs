using System.IO;
using UnityEditor;
using UnityEngine.Rendering;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Ultra quality level's own URP asset: a copy of the highest level's, saved next to it with " Ultra" added,
    /// with shadows, MSAA and render scale raised. Fields are found by name, so the Settings module needs no URP reference.
    /// </summary>
    internal static class UltraPipelineAsset
    {
        private const int SHADOWMAP_4096 = 4096;
        private const int MSAA_4X = 4;
        // Same as Shadow Quality's Ultra option, which rewrites these when the player picks Ultra.
        private const float ULTRA_SHADOW_DISTANCE = 250f;

        internal static RenderPipelineAsset CopyOf(RenderPipelineAsset source)
        {
            string sourcePath = AssetDatabase.GetAssetPath(source);
            string copyPath = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(Path.GetDirectoryName(sourcePath), Path.GetFileNameWithoutExtension(sourcePath) + " Ultra.asset").Replace('\\', '/'));
            if (!AssetDatabase.CopyAsset(sourcePath, copyPath))
            {
                UnityEngine.Debug.LogError("[Settings] Could not copy " + sourcePath + " for the Ultra quality level. Ultra keeps using it; copy it by hand and raise its shadows.");
                return source;
            }
            RenderPipelineAsset copy = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(copyPath);
            SerializedObject asset = new SerializedObject(copy);
            UltraQualityLevel.SetIntAtLeast(asset.FindProperty("m_MainLightShadowmapResolution"), SHADOWMAP_4096);
            UltraQualityLevel.SetIntAtLeast(asset.FindProperty("m_AdditionalLightsShadowmapResolution"), SHADOWMAP_4096);
            UltraQualityLevel.SetIntAtLeast(asset.FindProperty("m_MSAA"), MSAA_4X);
            UltraQualityLevel.SetFloatAtLeast(asset.FindProperty("m_ShadowDistance"), ULTRA_SHADOW_DISTANCE);
            UltraQualityLevel.SetFloatAtLeast(asset.FindProperty("m_RenderScale"), 1f);
            asset.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return copy;
        }
    }
}
