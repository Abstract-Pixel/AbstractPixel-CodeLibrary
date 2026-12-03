using System;
using UnityEngine;

namespace AbstractPixel.Settings
{
    [Serializable]
    public class FrameRateLimitSetting : OptionsSetting<int>
    {
        private const int DEFAULT_FRAMERATE_INDEX = 3; // Index 3 = 60 FPS

        public FrameRateLimitSetting()
        {
            GenerateFrameRateOptions();
        }

        private void GenerateFrameRateOptions()
        {
            OptionValues = new int[] { 20, 30, 40, 60, 90, 120, 240, -1 };
            OptionDisplayNames = new string[]
            {
                "20 FPS", "30 FPS", "40 FPS", "60 FPS", "90 FPS", "120 FPS", "240 FPS", "Unlimited"
            };

            DefaultValue = DEFAULT_FRAMERATE_INDEX;
        }

        protected override void Apply()
        {
            if (OptionValues != null && CurrentValue >= 0 && CurrentValue < OptionValues.Length)
            {
                Application.targetFrameRate = OptionValues[CurrentValue];
            }
        }

    }
}