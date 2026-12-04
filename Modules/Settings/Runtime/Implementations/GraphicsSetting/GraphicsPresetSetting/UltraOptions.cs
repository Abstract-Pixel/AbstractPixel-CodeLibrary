using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The "Ultra" option of Shadow Quality, Lighting Quality and Terrain Quality. Registries made before Ultra have
    /// three options; Add Ultra appends the fourth at the end, so option numbers saved by older games keep their meaning.
    /// </summary>
    internal static class UltraOptions
    {
        internal const int ULTRA_OPTION = 3;

        /// <summary>Appends Ultra to a three-option Shadow, Lighting or Terrain Setting. False when nothing was added.</summary>
        internal static bool AddTo(ISettingBackend setting)
        {
            switch (setting)
            {
                case ShadowQualitySetting shadows:
                    return Append(shadows, new ShadowQualitySetting());
                case LightingQualitySetting lighting:
                    return Append(lighting, new LightingQualitySetting());
                case TerrainQualitySetting terrain:
                    return Append(terrain, new TerrainQualitySetting());
                default:
                    return false;
            }
        }

        // The fresh Setting's own Ultra option is the one source of the Ultra values.
        private static bool Append<TOption>(OptionsSetting<TOption> setting, OptionsSetting<TOption> freshSetting)
        {
            if (Array.IndexOf(setting.OptionDisplayNames, UltraTier.NAME) >= 0 || setting.OptionValues.Length != ULTRA_OPTION)
            {
                return false;
            }
            setting.AppendOption(freshSetting.OptionValues[ULTRA_OPTION], UltraTier.NAME);
            return true;
        }
    }
}
