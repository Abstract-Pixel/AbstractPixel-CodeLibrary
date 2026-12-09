using System;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Which Settings need which optional package, whether it is installed, and the words the picker shows about it.</summary>
    internal static class SettingsPackages
    {
        internal const string CINEMACHINE_ID = "com.unity.cinemachine";
        internal const string BROAUDIO_ID = "com.ami.broaudio";

        /// <summary>The package a Setting class needs, or None.</summary>
        internal static SettingsPackage NeededBy(Type settingType)
        {
            if (typeof(AudioVolumeSetting).IsAssignableFrom(settingType))
            {
                return SettingsPackage.BroAudio;
            }
            bool isCameraSetting = typeof(BaseCameraSensitivitySetting).IsAssignableFrom(settingType)
                || typeof(BaseCameraInversionSetting).IsAssignableFrom(settingType)
                || typeof(CameraShakeSetting).IsAssignableFrom(settingType);
            return isCameraSetting ? SettingsPackage.Cinemachine : SettingsPackage.None;
        }

        /// <summary>True when the package is in the project. The asmdef version defines see it, including BroAudio copied into Assets.</summary>
        internal static bool IsInstalled(SettingsPackage package)
        {
            switch (package)
            {
                case SettingsPackage.Cinemachine:
#if ABSTRACTPIXEL_CINEMACHINE
                    return true;
#else
                    return false;
#endif
                case SettingsPackage.BroAudio:
#if ABSTRACTPIXEL_BROAUDIO
                    return true;
#else
                    return false;
#endif
                default:
                    return true;
            }
        }

        internal static string PackageId(SettingsPackage package)
        {
            switch (package)
            {
                case SettingsPackage.Cinemachine:
                    return CINEMACHINE_ID;
                case SettingsPackage.BroAudio:
                    return BROAUDIO_ID;
                default:
                    return string.Empty;
            }
        }

        internal static string Name(SettingsPackage package)
        {
            switch (package)
            {
                case SettingsPackage.Cinemachine:
                    return "Cinemachine 3 (" + CINEMACHINE_ID + ")";
                case SettingsPackage.BroAudio:
                    return "BroAudio (" + BROAUDIO_ID + ")";
                default:
                    return string.Empty;
            }
        }

        /// <summary>The package's plain name, for table cells.</summary>
        internal static string ShortName(SettingsPackage package)
        {
            switch (package)
            {
                case SettingsPackage.Cinemachine:
                    return "Cinemachine";
                case SettingsPackage.BroAudio:
                    return "BroAudio";
                default:
                    return string.Empty;
            }
        }

        /// <summary>The hover text for a Setting whose package is missing. Says what still works.</summary>
        internal static string Warning(SettingsPackage package)
        {
            switch (package)
            {
                case SettingsPackage.Cinemachine:
                    return "Needs " + Name(package) + ": keeps its value but changes nothing until it is installed.";
                case SettingsPackage.BroAudio:
                    return "BroAudio is not installed: volume Settings will only use Unity's Audio Mixer.";
                default:
                    return string.Empty;
            }
        }

        /// <summary>The heading over a package warning on the last page.</summary>
        internal static string Heading(SettingsPackage package)
        {
            return package == SettingsPackage.BroAudio ? "Optional package" : "These Settings need a package";
        }
    }
}
