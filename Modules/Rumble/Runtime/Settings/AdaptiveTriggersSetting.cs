// The settings module needs URP, Cinemachine and BroAudio; without them these two settings are left out.
#if ABSTRACTPIXEL_URP && ABSTRACTPIXEL_CINEMACHINE && ABSTRACTPIXEL_BROAUDIO
using System;
using AbstractPixel.Settings;

namespace AbstractPixel.Rumble
{
    /// <summary>"Adaptive Triggers" on/off. Off: the DualSense triggers stay loose (no resistance, shudder or buzz). Rumble is not affected.</summary>
    [Serializable]
    public class AdaptiveTriggersSetting : BoolSetting
    {
        public AdaptiveTriggersSetting()
        {
            DefaultValue = true;
        }

        protected override void Apply()
        {
            RumbleService.AreTriggersEnabled = CurrentValue;
        }
    }
}
#endif
