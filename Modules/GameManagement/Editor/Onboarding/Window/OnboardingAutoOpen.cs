using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;

namespace AbstractPixel.GameManagement.Editor
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Opens the setup window by itself, once per Editor session, while the project has no settings of its own (a sample's inside a
    /// package does not count). The rule and "Don't show again" (per project) live in <see cref="OnboardingOpenOnce"/>.
    /// </summary>
    [InitializeOnLoad]
    internal static class OnboardingAutoOpen
    {
        // Same keys as before the shared framework, so a project's "Don't show again" is kept.
        private static readonly OnboardingOpenOnce openOnce = new OnboardingOpenOnce("AbstractPixel.GameManagement.Onboarding");

        static OnboardingAutoOpen()
        {
            openOnce.OpenWhenIdle(() => GameManagementSettingsAssets.FindProjectSettings() != null, OnboardingWindow.Open);
        }

        internal static bool IsTurnedOff
        {
            get { return openOnce.IsTurnedOff; }
            set { openOnce.IsTurnedOff = value; }
        }

        /// <summary>The open rule, kept under this name for the Game Management tests.</summary>
        internal static bool ShouldOpen(bool _isBatchMode, bool _isPlaying, bool _testsAreRunning, bool _shownThisSession, bool _turnedOff, bool _projectHasSettings)
        {
            return OnboardingOpenOnce.ShouldOpen(_isBatchMode, _isPlaying, _testsAreRunning, _shownThisSession, _turnedOff, _projectHasSettings);
        }

        /// <summary>Raised when the value changes, so the welcome page and the Preferences page stay in step while both are open.</summary>
        internal static event System.Action TurnedOffChanged
        {
            add { openOnce.TurnedOffChanged += value; }
            remove { openOnce.TurnedOffChanged -= value; }
        }
    }
}
