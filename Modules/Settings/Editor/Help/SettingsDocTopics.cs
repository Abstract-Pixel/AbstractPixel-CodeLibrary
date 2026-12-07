using System;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The topic ids of the Settings documentation: a page path without ".md", then "#" and a heading id. Settings
    /// Editor code passes these to <see cref="SettingsDocs.Open"/>. A test checks that every id still points at a real
    /// page and heading.
    /// </summary>
    public static class SettingsDocTopics
    {
        public const string HOME = "home";
        public const string START_HERE = "guide/start-here";
        public const string SETTINGS_SETUP = "guide/settings-page#settings-setup";
        public const string SETTINGS_PAGE = "guide/settings-page#the-settings-page";
        public const string SCENES = "guide/settings-page#scenes-what-the-settings-need";
        public const string NAVIGATION = "guide/settings-page#keyboard-and-controller-navigation";
        public const string MAKE_A_COPY = "guide/make-a-copy";
        public const string GRAPHICS_PRESET = "guide/picture-settings#graphics-preset";
        public const string BRIGHTNESS = "guide/picture-settings#brightness";
        public const string UPSCALER = "guide/upscaler";
        public const string SOUND = "guide/troubleshooting#sound";
        public const string APPLIERS = "guide/appliers";
        public const string CATALOG = "catalog/catalog";
        public const string MAKE_YOUR_OWN_SETTING = "guide/make-your-own-setting";

        /// <summary>The page that explains this kind of Setting, or null when no page is about it.</summary>
        public static string ForSetting(Type _settingType)
        {
            if (_settingType == null)
            {
                return null;
            }
            if (typeof(GraphicsPresetSetting).IsAssignableFrom(_settingType))
            {
                return GRAPHICS_PRESET;
            }
            if (typeof(BrightnessSetting).IsAssignableFrom(_settingType))
            {
                return BRIGHTNESS;
            }
            if (typeof(UpscalerSetting).IsAssignableFrom(_settingType) || typeof(UpscalerQualitySetting).IsAssignableFrom(_settingType))
            {
                return UPSCALER;
            }
            if (typeof(AudioVolumeSetting).IsAssignableFrom(_settingType))
            {
                return SOUND;
            }
            if (typeof(FOVSetting).IsAssignableFrom(_settingType))
            {
                return APPLIERS;
            }
            return null;
        }

        /// <summary>Every topic id above, for the test that checks they all resolve.</summary>
        public static string[] AllTopics()
        {
            return new[]
            {
                HOME, START_HERE, SETTINGS_SETUP, SETTINGS_PAGE, SCENES, NAVIGATION, MAKE_A_COPY,
                GRAPHICS_PRESET, BRIGHTNESS, UPSCALER, SOUND, APPLIERS
            };
        }
    }
}
