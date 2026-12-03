using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Makes a Setting unavailable while a temporal upscaler (STP, FSR 2 to 4, DLSS) runs. Put it on MSAA: URP needs
    /// MSAA off for these upscalers.
    /// </summary>
    [Serializable]
    public class DependencyRule_NoTemporalUpscaler : ISettingDependencyRule
    {
        public bool Evaluate()
        {
            UpscalerSetting upscaler = SettingsActions.Get(typeof(UpscalerSetting)) as UpscalerSetting;
            if (upscaler == null)
            {
                return true;
            }
            return upscaler.IsTemporalSelected == false;
        }
    }
}
