using UnityEngine;
using UnityEngine.Rendering;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The second header line of a Preset table column: which Unity quality level the tier switches to, or which
    /// part of the link is missing (no quality level with that number, or a level without a Render Pipeline Asset).
    /// </summary>
    internal static class QualityHeader
    {
        internal static string Text(int qualityIndex)
        {
            if (HasLevel(qualityIndex) == false)
            {
                return "Unity: no quality level";
            }
            if (QualitySettings.GetRenderPipelineAssetAt(qualityIndex) == null && GraphicsSettings.defaultRenderPipeline == null)
            {
                return "Unity: no pipeline asset";
            }
            return "Unity: " + QualitySettings.names[qualityIndex];
        }

        internal static string Tooltip(int qualityIndex)
        {
            if (HasLevel(qualityIndex) == false)
            {
                return "This project has no Unity quality level number " + qualityIndex + ", so choosing this tier changes only the values in this column. Add a level in Project Settings > Quality, then set it as this tier's Unity quality level.";
            }
            if (QualitySettings.GetRenderPipelineAssetAt(qualityIndex) == null && GraphicsSettings.defaultRenderPipeline == null)
            {
                return "Quality level \"" + QualitySettings.names[qualityIndex] + "\" has no Render Pipeline Asset. Open Project Settings > Quality, pick the level and drag a Render Pipeline Asset (for example a URP asset) into its Render Pipeline Asset field.";
            }
            return "Choosing this tier sets Unity's quality level \"" + QualitySettings.names[qualityIndex] + "\", then the values in this column.";
        }

        private static bool HasLevel(int qualityIndex)
        {
            return qualityIndex >= 0 && qualityIndex < QualitySettings.names.Length;
        }
    }
}
