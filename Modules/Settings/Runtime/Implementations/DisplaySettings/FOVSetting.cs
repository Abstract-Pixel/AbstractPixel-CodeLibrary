using System;

namespace AbstractPixel.Settings
{
    /// <summary>The camera's field of view in degrees. Each camera it changes needs a FOV Setting Applier.</summary>
    [Serializable]
    [NeedsApplier(typeof(Gameplay.FOVSettingApplier), "each Camera or Cinemachine Camera whose field of view the player sets", OnMainCamera = true)]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public class FOVSetting : FloatSliderSetting
#pragma warning restore UAC1002
    {
        private const float DEFAULT_FOV_ON_RESET = 60.0f;

        public FOVSetting()
        {
            MinValue = 40.0f;
            MaxValue = 120.0f;
            DisplayMinValue = 30.0f;
            DisplayMaxValue = 120.0f;
            DefaultValue = DEFAULT_FOV_ON_RESET;
        }
    }
}
