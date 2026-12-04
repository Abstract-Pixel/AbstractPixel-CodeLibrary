using System;
using System.Collections.Generic;

namespace AbstractPixel.Settings
{
    /// <summary>The Ultra tier of a Graphics Preset: whether it is there, and adding it just before Custom.</summary>
    internal static class GraphicsPresetUltra
    {
        internal static bool Has(GraphicsPresetSetting preset)
        {
            return Array.Exists(preset.OptionValues, _tier => _tier != null && _tier.TierName == UltraTier.NAME);
        }

        /// <summary>
        /// Adds Ultra, built from the highest tier, just before Custom. Returns false when Ultra is already there or
        /// there is no tier to build it from.
        /// </summary>
        internal static bool Add(GraphicsPresetSetting preset, int unityQualityIndex)
        {
            int highestIndex = preset.PresetCount - 1;
            if (preset.OptionValues == null || highestIndex < 0 || Has(preset))
            {
                return false;
            }
            List<QualityPresetTier> tiers = new List<QualityPresetTier>(preset.OptionValues);
            tiers.Insert(highestIndex + 1, UltraTier.From(tiers[highestIndex], unityQualityIndex));
            bool hasCustom = preset.CustomTierIndex >= 0;
            preset.ReplaceTiers(tiers.ToArray(), hasCustom ? highestIndex + 2 : -1);
            preset.MarkUltraAddedAt(highestIndex + 1);
            return true;
        }
    }
}
