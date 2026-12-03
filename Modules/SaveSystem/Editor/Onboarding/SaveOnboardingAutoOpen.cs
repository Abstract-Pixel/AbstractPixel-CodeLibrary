using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;

namespace AbstractPixel.SaveSystem.Editor
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Opens the save setup window by itself, once per Editor session, while the project has no save system config. The rule and
    /// "Don't show again" (per project) live in <see cref="OnboardingOpenOnce"/>.
    /// </summary>
    [InitializeOnLoad]
    internal static class SaveOnboardingAutoOpen
    {
        internal static readonly OnboardingOpenOnce OpenOnce = new OnboardingOpenOnce("AbstractPixel.SaveSystem.Onboarding");

        static SaveOnboardingAutoOpen()
        {
            OpenOnce.OpenWhenIdle(() => SaveSystemConfigFinder.FindInProject() != null, SaveOnboardingWindow.Open);
        }
    }
}
