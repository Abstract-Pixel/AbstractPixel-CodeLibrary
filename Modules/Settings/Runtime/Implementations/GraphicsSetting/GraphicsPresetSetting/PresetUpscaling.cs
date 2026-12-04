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
            UpscalerSetting upscaler = ListedSetting<UpscalerSetting>();
            if (upscaler == null)
            {
                return;
            }

            upscaler.UseBestForCard();
            if (ListedSetting<UpscalerQualitySetting>() != null)
            {
                SettingsActions.Set<UpscalerQualitySetting>(UpscalerQualityModes.ForPresetLevel(presetLevel, presetCount));
            }
        }

        /// <summary>False when the player changed the Upscaler or its Quality away from what this preset sets.</summary>
        internal static bool Matches(int presetLevel, int presetCount)
        {
            UpscalerSetting upscaler = ListedSetting<UpscalerSetting>();
            if (upscaler == null)
            {
                return true;
            }
            if (upscaler.IsBestForCard() == false)
            {
                return false;
            }

            UpscalerQualitySetting quality = ListedSetting<UpscalerQualitySetting>();
            if (quality == null || upscaler.IsUpscaling == false)
            {
                return true;
            }
            return quality.CurrentValue == UpscalerQualityModes.ForPresetLevel(presetLevel, presetCount);
        }

        // The Upscaler rows are optional for a game with a Graphics Preset, and the Preset is optional for a game
        // with an Upscaler, so a Registry without one of them is not an error. SettingsActions.Get would log one.
        internal static TSetting ListedSetting<TSetting>() where TSetting : class, ISettingBackend
        {
            SettingsManager manager = SettingsStartup.Current;
            if (manager == null)
            {
                return null;
            }

            foreach (ISettingBackend setting in manager.All)
            {
                if (setting is TSetting found)
                {
                    return found;
                }
            }
            return null;
        }
    }
}
