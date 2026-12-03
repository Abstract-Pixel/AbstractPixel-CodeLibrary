using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The window resolution. The list comes from this monitor at runtime, so the save holds "width x height"
    /// rather than a list position, which would point at a different size on another monitor.
    /// </summary>
    [Serializable]
    public class ResolutionSetting : OptionsSetting<Resolution>
    {
        private const int PreferredDefaultWidth = 1920;
        private const int PreferredDefaultHeight = 1080;

        // The default is 1920x1080, which would downscale a larger monitor on first launch.
        public override bool AppliesDefaultWithoutSave
        {
            get
            {
                return false;
            }
        }

        protected override void OnInitialize()
        {
            BuildOptions(Screen.resolutions);
        }

        /// <summary>Lists each width and height once, largest first, and picks 1920 x 1080 as the Default when present.</summary>
        internal void BuildOptions(Resolution[] hardwareResolutions)
        {
            List<Resolution> uniqueResolutions = new List<Resolution>();
            List<string> resolutionLabels = new List<string>();
            int defaultIndex = 0;

            for (int i = hardwareResolutions.Length - 1; i >= 0; i--)
            {
                Resolution hardwareResolution = hardwareResolutions[i];
                string label = ToLabel(hardwareResolution.width, hardwareResolution.height);
                if (resolutionLabels.Contains(label))
                {
                    continue;
                }

                if (hardwareResolution.width == PreferredDefaultWidth && hardwareResolution.height == PreferredDefaultHeight)
                {
                    defaultIndex = uniqueResolutions.Count;
                }

                uniqueResolutions.Add(hardwareResolution);
                resolutionLabels.Add(label);
            }

            SetOptions(uniqueResolutions.ToArray(), resolutionLabels.ToArray());
            DefaultValue = defaultIndex;
        }

        protected override object ValueForSave()
        {
            if (HasSelectedOption == false)
            {
                return string.Empty;
            }

            return OptionDisplayNames[CurrentValue];
        }

        protected override bool TryReadSavedValue(object savedValue, out int loadedValue)
        {
            loadedValue = -1;

            if (savedValue is string savedLabel)
            {
                loadedValue = Array.IndexOf(OptionDisplayNames, savedLabel);
            }
            else if (savedValue is int oldListPosition)
            {
                // Saves before "width x height" held a position in this monitor's list. Read it once; the next save writes the text.
                loadedValue = oldListPosition;
            }

            return loadedValue >= 0 && loadedValue < OptionDisplayNames.Length;
        }

        protected override void Apply()
        {
            if (HasSelectedOption == false)
            {
                return;
            }

            Resolution targetResolution = SelectedOption;

            // Setting the same size again would flicker the window for nothing.
            if (Screen.width == targetResolution.width && Screen.height == targetResolution.height)
            {
                return;
            }

            Screen.SetResolution(targetResolution.width, targetResolution.height, Screen.fullScreenMode);
        }

        private static string ToLabel(int width, int height)
        {
            return $"{width} x {height}";
        }
    }
}
