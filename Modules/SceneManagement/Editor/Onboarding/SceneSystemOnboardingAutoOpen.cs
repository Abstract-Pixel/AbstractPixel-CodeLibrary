using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;

namespace AbstractPixel.SceneManagement.Editor
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Opens the scene system setup window by itself, once per Editor session, while the project has no scene system settings
    /// asset. The rule and "Don't show again" (per project) live in <see cref="OnboardingOpenOnce"/>. The key prefix keeps the
    /// flags of the older window, so a project that turned it off stays off.
    /// </summary>
    [InitializeOnLoad]
    public static class SceneSystemOnboardingAutoOpen
    {
        /// <summary>The "open by itself" switch. The Preferences page and the settings page can turn it back on.</summary>
        public static readonly OnboardingOpenOnce OpenOnce = new OnboardingOpenOnce("AbstractPixel.SceneSystem.Onboarding");

        static SceneSystemOnboardingAutoOpen()
        {
            OpenOnce.OpenWhenIdle(() => SceneSystemSettingsAssets.Find() != null, SceneSystemOnboardingWindow.Open);
        }
    }
}
