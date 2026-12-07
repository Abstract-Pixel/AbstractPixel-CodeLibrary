using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    [Serializable]
    public class ScreenModeSetting : OptionsSetting<FullScreenMode>
    {
        // The default would flash a fullscreen mode switch on first launch.
        public override bool AppliesDefaultWithoutSave
        {
            get
            {
                return false;
            }
        }

        public ScreenModeSetting()
        {
            GenerateOptions();
        }

        private void GenerateOptions()
        {
            OptionValues = new FullScreenMode[]
            {
                FullScreenMode.ExclusiveFullScreen,
                FullScreenMode.FullScreenWindow,
                FullScreenMode.Windowed
            };

            OptionDisplayNames = new string[]
            {
                "Exclusive Fullscreen",
                "Borderless Window",
                "Windowed"
            };

            // Borderless Window: Exclusive Fullscreen fails on some Windows setups ("Failed to change display to
            // ExclusiveFullscreen") and Unity falls back with an error in the log.
            DefaultValue = 1;
        }

        protected override void Apply()
        {
            if (OptionValues != null && CurrentValue >= 0 && CurrentValue < OptionValues.Length)
            {
                FullScreenMode targetMode = OptionValues[CurrentValue];
                if (Screen.fullScreenMode == targetMode)
                {
                    return;
                }

                Screen.fullScreenMode = targetMode;
            }
        }

    }
}