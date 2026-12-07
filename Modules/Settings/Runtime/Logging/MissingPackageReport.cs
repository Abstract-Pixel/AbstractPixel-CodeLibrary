using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Warns the developer once per play session that a Setting needs a package the project does not have. The
    /// Setting classes always compile, so a Registry saved with them still loads; only the package part does nothing.
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class MissingPackageReport
    {
        internal const string CINEMACHINE_PACKAGE = "Cinemachine 3 (com.unity.cinemachine)";
        internal const string BROAUDIO_PACKAGE = "BroAudio (com.ami.broaudio)";

        private static readonly HashSet<string> reportedPackages = new HashSet<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetReported()
        {
            reportedPackages.Clear();
        }

        internal static void ReportOnce(string settingName, string packageName, string whatStillWorks)
        {
            bool isFirstReport = reportedPackages.Add(packageName);
            if (isFirstReport == false)
            {
                return;
            }
            // A warning, not an error: the game runs fine, only this one Setting does nothing (stranger round 3, D03).
            SettingsLog.Warning($"[Settings] '{settingName}' needs {packageName}, which is not installed. {whatStillWorks} Install the package with the Package Manager, or disable this Setting on the Settings page.");
        }
    }
}
