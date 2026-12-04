using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Game management's setup adds Ultra too, so a new project gets the same four presets as the Settings Page.</summary>
    internal static class UltraOnboardingStep
    {
        [InitializeOnLoadMethod]
        private static void Register()
        {
            OnboardingFinishSteps.Add(AddUltra);
        }

        private static string AddUltra()
        {
            return UltraQualityLevel.AddWhereMissing(SettingsRegistryLookup.Find());
        }
    }
}
