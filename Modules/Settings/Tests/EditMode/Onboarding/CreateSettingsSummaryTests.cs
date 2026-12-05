using AbstractPixel.Settings.Editor;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>The setup window's last page says what was made and only the next steps that are still left.</summary>
    internal class CreateSettingsSummaryTests
    {
        [Test]
        public void NewCopyNamesFolder()
        {
            CreateSettingsResult result = NewResult(false, false, "Added the Ultra quality level.");

            string summary = CreateSettings.Summary(result, false);

            StringAssert.Contains("Assets/Game/Settings", summary);
            StringAssert.Contains("Added the Ultra quality level.", summary);
            StringAssert.Contains("Fill Rows", summary);
        }

        [Test]
        public void GameManagementCopySaysWho()
        {
            CreateSettingsResult result = NewResult(true, true, null);

            string summary = CreateSettings.Summary(result, false);

            StringAssert.Contains("by game management onboarding", summary);
            StringAssert.Contains("Nothing new was copied", summary);
            StringAssert.Contains("Ultra was already a quality level.", summary);
        }

        [Test]
        public void SetupCopySaysWho()
        {
            string summary = CreateSettings.Summary(NewResult(true, false, null), false);

            StringAssert.Contains("by Settings setup", summary);
        }

        [Test]
        public void FilledRowsNotAskedAgain()
        {
            string summary = CreateSettings.Summary(NewResult(false, false, null), true);

            StringAssert.DoesNotContain("Fill Rows", summary);
            StringAssert.Contains("Canvas", summary);
        }

        [Test]
        public void ScreenCopyNeedsNoCanvas()
        {
            string summary = CreateSettings.Summary(NewResult(true, true, null), true);

            StringAssert.DoesNotContain("Canvas", summary);
            StringAssert.DoesNotContain("can use this menu", summary);
            StringAssert.Contains("Game management already uses this menu as its Settings screen", summary);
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
