using System;

namespace AbstractPixel.Settings
{
    [Serializable]
#pragma warning disable UAC1002 // Left as is on purpose: marking BaseSetting<T> Serializable could change what is stored in settings assets and prefabs
    public class BrightnessSetting : FloatSliderSetting
#pragma warning restore UAC1002
    {
        // The value is a Brightness Offset in EV, added to the exposure each level was designed with.
        public BrightnessSetting()
        {
            MinValue = -2.0f;
            MaxValue = 2.0f;
            DisplayMinValue = -100.0f; // shown as a percent of the range, not as EV
            DisplayMaxValue = 100.0f;
            DefaultValue = 0.0f;
        }

        protected override void Apply()
        {
            SettingsVolume.SetBrightnessOffset(CurrentValue);
        }
    }
}
