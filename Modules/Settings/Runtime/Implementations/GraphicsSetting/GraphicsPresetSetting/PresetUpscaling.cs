namespace AbstractPixel.Settings
{
    /// <summary>
    /// The Upscaler and Upscaler Quality part of a Graphics Preset. Not a per-tier mapping, because the right
    /// upscaler depends on the player's graphics card, not on the preset.
    /// </summary>
    internal static class PresetUpscaling
    {
        internal static void Apply(int presetLevel, int presetCount)
        {
            UpscalerSetting upscaler = SettingsActions.Get<UpscalerSetting>();
            if (upscaler == null)
            {
                return;
            }

            upscaler.UseBestForCard();
            if (SettingsActions.Get<UpscalerQualitySetting>() != null)
            {
                SettingsActions.Set<UpscalerQualitySetting>(UpscalerQualityModes.ForPresetLevel(presetLevel, presetCount));
            }
        }

        /// <summary>False when the player changed the Upscaler or its Quality away from what this preset sets.</summary>
        internal static bool Matches(int presetLevel, int presetCount)
        {
            UpscalerSetting upscaler = SettingsActions.Get<UpscalerSetting>();
            if (upscaler == null)
            {
                return true;
            }
            if (upscaler.IsBestForCard() == false)
            {
                return false;
            }

            UpscalerQualitySetting quality = SettingsActions.Get<UpscalerQualitySetting>();
            if (quality == null || upscaler.IsUpscaling == false)
            {
                return true;
            }
            return quality.CurrentValue == UpscalerQualityModes.ForPresetLevel(presetLevel, presetCount);
        }
    }
}
