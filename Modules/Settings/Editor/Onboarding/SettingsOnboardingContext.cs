using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>What every page of the Settings setup window shares. Public only because the public window names it.</summary>
    public class SettingsOnboardingContext : OnboardingContextBase
    {
        internal string Folder;
        /// <summary>Set once Create Settings ran (first page) or found the Game Copy already there (a run again).</summary>
        internal CreateSettingsResult Result;
        /// <summary>The picker's lines. Built when the picker page is first shown, kept while the developer goes Back and Next.</summary>
        internal List<SettingChoice> Choices;
        /// <summary>How many Settings the picker left on. Used by the last page.</summary>
        internal int EnabledCount;
        /// <summary>Who opens the menu and which inputs it supports.</summary>
        internal readonly MenuInputChoice Menu = new MenuInputChoice();
        /// <summary>The "set up scenes on save" rule picked on the scene step.</summary>
        internal bool SetUpScenesOnSave;
    }
}
