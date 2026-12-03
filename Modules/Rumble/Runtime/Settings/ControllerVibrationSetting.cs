// The settings module needs URP, Cinemachine and BroAudio; without them these two settings are left out.
#if ABSTRACTPIXEL_URP && ABSTRACTPIXEL_CINEMACHINE && ABSTRACTPIXEL_BROAUDIO
using System;
using AbstractPixel.Settings;

namespace AbstractPixel.Rumble
{
    /// <summary>"Controller Vibration" slider: 0..1, shown 0..100 %. 0 turns rumble and PlayStation trigger effects off.</summary>
    [Serializable]
    public class ControllerVibrationSetting : FloatSliderSetting
    {
        public ControllerVibrationSetting()
        {
            MinValue = 0f;
            MaxValue = 1f;
            DisplayMinValue = 0f;
            DisplayMaxValue = 100f;
            DefaultValue = 1f;
        }

        protected override void Apply()
        {
            RumbleService.PlayerIntensity = CurrentValue;
        }
    }
}
#endif
