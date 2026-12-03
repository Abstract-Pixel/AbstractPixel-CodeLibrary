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
            GenerateScreenModeTypesData();
        }

        private void GenerateScreenModeTypesData()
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

            DefaultValue = 0;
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