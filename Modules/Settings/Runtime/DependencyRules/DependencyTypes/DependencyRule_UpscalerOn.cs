using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Makes a Setting unavailable while the Upscaler is Off. Put it on Render Scale: without an upscaler a lower
    /// render scale only blurs the picture.
    /// </summary>
    [Serializable]
    public class DependencyRule_UpscalerOn : ISettingDependencyRule
    {
        public bool Evaluate()
        {
            UpscalerSetting upscaler = SettingsActions.Get(typeof(UpscalerSetting)) as UpscalerSetting;
            if (upscaler == null)
            {
                return true;
            }
            return upscaler.IsUpscaling;
        }
    }
}
