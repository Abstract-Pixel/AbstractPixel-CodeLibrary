using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The Upscaler Quality modes players know from other games, each a fixed render scale. Custom means the Render
    /// Scale slider was moved by hand to a value no mode uses.
    /// </summary>
    internal static class UpscalerQualityModes
    {
        internal const int NATIVE = 0;
        internal const int QUALITY = 1;
        internal const int BALANCED = 2;
        internal const int PERFORMANCE = 3;
        internal const int ULTRA_PERFORMANCE = 4;
        internal const int CUSTOM = 5;

        internal static readonly string[] DISPLAY_NAMES = { "Native", "Quality", "Balanced", "Performance", "Ultra Performance", "Custom" };

        // The same scales DLSS and FSR use for these names. Custom has none.
        private static readonly float[] RENDER_SCALES = { 1.0f, 0.67f, 0.58f, 0.5f, 0.33f };

        private const float MATCH_TOLERANCE = 0.005f;

        internal static float RenderScaleOf(int mode)
        {
            return RENDER_SCALES[mode];
        }

        /// <summary>The mode that uses this render scale, or Custom.</summary>
        internal static int ModeFor(float renderScale)
        {
            for (int mode = 0; mode < RENDER_SCALES.Length; mode++)
            {
                if (Mathf.Abs(RENDER_SCALES[mode] - renderScale) <= MATCH_TOLERANCE)
                {
                    return mode;
                }
            }
            return CUSTOM;
        }

        /// <summary>
        /// The mode a Graphics Preset picks, by its place among the presets: the lowest gets Performance, the highest
        /// Native, the ones between Balanced then Quality.
        /// </summary>
        internal static int ForPresetLevel(int presetLevel, int presetCount)
        {
            if (presetLevel >= presetCount - 1)
            {
                return NATIVE;
            }
            if (presetLevel <= 0)
            {
                return PERFORMANCE;
            }
            if (presetLevel >= presetCount - 2)
            {
                return QUALITY;
            }
            return BALANCED;
        }
    }
}
