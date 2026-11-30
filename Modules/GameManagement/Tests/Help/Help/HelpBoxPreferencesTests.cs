using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The closable help boxes: closing one hides it for good, and "Show help" brings every box back.</summary>
    public class HelpBoxPreferencesTests
    {
        private bool savedShow;
        private string savedClosed;

        [SetUp]
        public void SetUp()
        {
            savedShow = EditorPrefs.GetBool(HelpBoxPreferences.ShowKey, true);
            savedClosed = EditorPrefs.GetString(HelpBoxPreferences.ClosedKey, string.Empty);
            EditorPrefs.DeleteKey(HelpBoxPreferences.ShowKey);
            EditorPrefs.DeleteKey(HelpBoxPreferences.ClosedKey);
        }

        [TearDown]
        public void TearDown()
        {
            EditorPrefs.SetBool(HelpBoxPreferences.ShowKey, savedShow);
            EditorPrefs.SetString(HelpBoxPreferences.ClosedKey, savedClosed);
        }

        [Test]
        public void HelpIsOnByDefaultAndABoxIsVisible()
        {
            Assert.IsTrue(HelpBoxPreferences.ShowHelp);
            Assert.IsTrue(HelpBoxPreferences.IsVisible("gm-help-test-a"));
        }

        [Test]
        public void ClosingABoxHidesOnlyThatBoxAndItStaysHiddenForANewBoxWithTheSameKey()
        {
            HelpBoxPreferences.Close("gm-help-test-a");

            Assert.IsFalse(HelpBoxPreferences.IsVisible("gm-help-test-a"));
            Assert.IsTrue(HelpBoxPreferences.IsVisible("gm-help-test-b"));
            ClosableHelpBox again = new ClosableHelpBox("gm-help-test-a", "text");
            Assert.IsFalse(again.IsShowing);
        }

        [Test]
        public void ClosingTheSameBoxTwiceKeepsOneEntryAndAKeyThatIsAPrefixOfAnotherIsNotConfused()
        {
            HelpBoxPreferences.Close("gm-help-test");
            HelpBoxPreferences.Close("gm-help-test");
            Assert.IsTrue(HelpBoxPreferences.IsVisible("gm-help-test-long"));
            Assert.AreEqual("gm-help-test", EditorPrefs.GetString(HelpBoxPreferences.ClosedKey));
        }

        [Test]
        public void TurningShowHelpOffHidesEveryBoxAndOnShowsThemAgainEvenClosedOnes()
        {
            HelpBoxPreferences.Close("gm-help-test-a");

            HelpBoxPreferences.ShowHelp = false;
            Assert.IsFalse(HelpBoxPreferences.IsVisible("gm-help-test-b"));

            HelpBoxPreferences.ShowHelp = true;
            Assert.IsTrue(HelpBoxPreferences.IsVisible("gm-help-test-a"), "turning help on shows closed boxes again");
            Assert.IsTrue(HelpBoxPreferences.IsVisible("gm-help-test-b"));
        }

        [Test]
        public void TheCloseButtonHidesTheBoxAndTellsEveryOtherBoxAndSwitch()
        {
            ClosableHelpBox box = new ClosableHelpBox("gm-help-test-a", "text");
            ClosableHelpBox sameKey = new ClosableHelpBox("gm-help-test-a", "text");
            Assert.IsTrue(box.IsShowing);

            box.Close();

            Assert.IsFalse(box.IsShowing);
            Assert.IsFalse(sameKey.IsShowing, "a second box with the same key follows at once");
            Assert.IsFalse(HelpBoxPreferences.IsVisible("gm-help-test-a"));
        }

        [Test]
        public void TheShowHelpSwitchFollowsThePreference()
        {
            ShowHelpToggle toggle = new ShowHelpToggle();
            Assert.IsTrue(toggle.value);

            HelpBoxPreferences.ShowHelp = false;

            Assert.IsFalse(toggle.value);
        }

        [Test]
        public void ThePreferencesPageHasTheSwitchAndAButtonThatBringsClosedBoxesBack()
        {
            VisualElement page = GameManagementPreferencesProvider.BuildPage();
            Toggle toggle = page.Q<Toggle>(GameManagementPreferencesProvider.HelpToggleName);
            Button again = page.Q<Button>(GameManagementPreferencesProvider.HelpResetName);
            Assert.IsNotNull(toggle, "the switch is on the Preferences page");
            Assert.IsNotNull(again);
            HelpBoxPreferences.Close("gm-help-test-a");
            HelpBoxPreferences.ShowHelp = false;

            HelpBoxPreferences.ShowAgain();
            Assert.IsTrue(HelpBoxPreferences.IsVisible("gm-help-test-a"));
            Assert.IsTrue(toggle.value);
        }
    }
}
