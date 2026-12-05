using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>What every page of the Settings setup window shares. Public only because the public window names it.</summary>
    public class SettingsOnboardingContext : OnboardingContextBase
    {
        internal string Folder;
        /// <summary>Set once Create Settings ran (first page) or found the Game Copy already there (a run again).</summary>
        internal CreateSettingsResult Result;
        /// <summary>Set when the Fill Rows step filled the menu's tabs, so the last page does not ask for it again.</summary>
        internal bool RowsFilled;
    }
}
