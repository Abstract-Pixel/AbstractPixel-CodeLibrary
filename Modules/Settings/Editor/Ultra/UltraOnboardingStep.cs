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
            string line = UltraQualityLevel.AddWhereMissing(SettingsRegistryLookup.Find());
            // Setup saved its own assets before this step, so this step saves what it changed.
            AssetDatabase.SaveAssets();
            return line;
        }
    }
}
