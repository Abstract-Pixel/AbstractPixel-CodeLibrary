using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Builds the Ultra Graphics Preset tier from the High tier: every Setting High drives gets a value at or above
    /// High's, so no Setting falls back to its default on Ultra.
    /// </summary>
    internal static class UltraTier
    {
        internal const string NAME = "Ultra";

        // Option index of each graphics list at its best (Shadow, Lighting, Terrain: UltraOptions). Texture Quality counts down (0 = Full).
        private const int FULL_TEXTURES = 0;
        private const int MSAA_4X = 2;

        // SMAA High, not TAA: TAA smears the menu over the moving game (ghosting); SMAA does not.
        internal const int SMAA_HIGH = 4;

        private const float NATIVE_RENDER_SCALE = 1.0f;

        internal static QualityPresetTier From(QualityPresetTier high, int unityQualityIndex)
        {
            QualityPresetTier ultra = new QualityPresetTier
            {
                TierName = NAME,
                UnityQualityIndex = unityQualityIndex,
                Mappings = new List<SettingOverrideMapping>()
            };
            foreach (SettingOverrideMapping highMapping in high.Mappings)
            {
                ultra.Mappings.Add(Raised(highMapping));
            }
            return ultra;
        }

        internal static bool HasUltraOption(SettingOverrideMapping mapping)
        {
            Type target = mapping.TargetSettingType != null ? mapping.TargetSettingType.TBaseType : null;
            return target == typeof(ShadowQualitySetting) || target == typeof(LightingQualitySetting) || target == typeof(TerrainQualitySetting);
        }

        private static SettingOverrideMapping Raised(SettingOverrideMapping highMapping)
        {
            SettingOverrideMapping ultraMapping = highMapping;
            Type target = highMapping.TargetSettingType != null ? highMapping.TargetSettingType.TBaseType : null;
            if (HasUltraOption(highMapping))
            {
                ultraMapping.IntValue = Mathf.Max(highMapping.IntValue, UltraOptions.ULTRA_OPTION);
            }
            else if (target == typeof(TextureQualitySetting))
            {
                ultraMapping.IntValue = FULL_TEXTURES;
            }
            else if (target == typeof(HardwareAntiAliasingSetting))
            {
                ultraMapping.IntValue = Mathf.Max(highMapping.IntValue, MSAA_4X);
            }
            else if (target == typeof(SoftwareAntiAliasingSetting))
            {
                ultraMapping.IntValue = SMAA_HIGH;
            }
            else if (target == typeof(RenderScaleSetting))
            {
                ultraMapping.FloatValue = Mathf.Max(highMapping.FloatValue, NATIVE_RENDER_SCALE);
            }
            // Any other Setting (Motion Blur, a game's own) keeps High's value: "at or above High" with no guess.
            return ultraMapping;
        }
    }
}
