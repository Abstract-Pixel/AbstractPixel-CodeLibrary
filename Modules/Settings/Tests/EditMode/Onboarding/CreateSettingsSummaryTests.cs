using AbstractPixel.Settings.Editor;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>The Settings Page button and the Settings setup window say the same thing about what was made.</summary>
    internal class CreateSettingsSummaryTests
    {
        [Test]
        public void NewCopyNamesFolder()
        {
            CreateSettingsResult result = NewResult(false, false, "Added the Ultra quality level.");

            string summary = CreateSettings.Summary(result);

            StringAssert.Contains("Assets/Game/Settings", summary);
            StringAssert.Contains("Added the Ultra quality level.", summary);
            StringAssert.Contains("Fill Rows", summary);
        }

        [Test]
        public void GameManagementCopySaysWho()
        {
            CreateSettingsResult result = NewResult(true, true, null);

            string summary = CreateSettings.Summary(result);

            StringAssert.Contains("by game management onboarding", summary);
            StringAssert.Contains("Nothing new was copied", summary);
            StringAssert.Contains("Ultra was already a quality level.", summary);
        }

        [Test]
        public void SetupCopySaysWho()
        {
            string summary = CreateSettings.Summary(NewResult(true, false, null));

            StringAssert.Contains("by Settings setup", summary);
        }

        private static CreateSettingsResult NewResult(bool wasThere, bool byGameManagement, string ultra)
        {
            GameCopy copy = new GameCopy();
            copy.MenuPath = "Assets/Game/Settings/Settings Menu.prefab";
            copy.RegistryPath = "Assets/Game/Settings/Settings Registry.asset";
            copy.WasAlreadyThere = wasThere;
            copy.MadeByGameManagement = byGameManagement;
            return new CreateSettingsResult(copy, ultra);
        }
    }
}
