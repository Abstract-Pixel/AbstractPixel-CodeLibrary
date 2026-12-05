using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Opens the Settings setup window by itself, once per Editor session, while the project has no Game Copy, like the save
    /// and game management windows. The rule and "Don't show again" (per project) live in <see cref="OnboardingOpenOnce"/>.
    /// </summary>
    [InitializeOnLoad]
    internal static class SettingsOnboardingAutoOpen
    {
        internal static readonly OnboardingOpenOnce OpenOnce = new OnboardingOpenOnce("AbstractPixel.Settings.Onboarding");

        static SettingsOnboardingAutoOpen()
        {
            OpenOnce.OpenWhenIdle(IsSetUp, SettingsOnboardingWindow.Open);
        }

        /// <summary>Set up once a Game Copy exists, whichever onboarding made it.</summary>
        internal static bool IsSetUp()
        {
            return GameCopyMaker.FindAnywhere() != null;
        }
    }
}
