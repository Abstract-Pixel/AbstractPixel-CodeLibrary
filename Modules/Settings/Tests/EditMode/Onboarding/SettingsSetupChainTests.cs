using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    internal class SettingsSetupChainTests
    {
        [TestCase(false, false, false, RequiredSetup.SaveSystem)]
        [TestCase(true, false, false, RequiredSetup.SaveSystem)]
        [TestCase(true, true, false, RequiredSetup.GameManagement)]
        [TestCase(false, true, false, RequiredSetup.None)]
        [TestCase(true, true, true, RequiredSetup.None)]
        public void NextMissingInOrder(bool _wants, bool _save, bool _gm, RequiredSetup _expected)
        {
            Assert.AreEqual(_expected, SettingsSetupChain.NextMissing(_wants, _save, _gm));
        }

        [Test]
        public void ThreeLinksWithGm()
        {
            List<OnboardingChainLink> links = SettingsSetupChain.Links(true, true, false, false);
            Assert.AreEqual(3, links.Count);
            Assert.AreEqual("Save System", links[1].Name);
            Assert.IsTrue(links[1].IsDone);
            Assert.IsFalse(links[2].IsDone);
        }

        [Test]
        public void TwoLinksWithoutGm()
        {
            Assert.AreEqual(2, SettingsSetupChain.Links(false, false, false, false).Count);
        }

        [TestCase("Assets/ProjectServices/Settings", "Settings Registry.asset", "Assets/ProjectServices/Settings/Settings Registry.asset")]
        [TestCase("Assets/ProjectServices/Settings/", "Settings Registry.asset", "Assets/ProjectServices/Settings/Settings Registry.asset")]
        [TestCase("Assets\\Settings\\", "A.asset", "Assets/Settings/A.asset")]
        public void JoinPath_AlwaysOneSlash(string _folder, string _name, string _expected)
        {
            Assert.AreEqual(_expected, SettingsSetupChain.JoinPath(_folder, _name));
        }

        [Test]
        public void ResumeChoices_KeepTheCountOfSettingsThatAreOn()
        {
            SettingsOnboardingContext before = new SettingsOnboardingContext();
            before.EnabledCount = 32;
            before.Menu.GameManagementOpensMenu = true;
            string text = SettingsResumeChoices.Write(before);

            SettingsOnboardingContext after = new SettingsOnboardingContext();
            SettingsResumeChoices.Read(text, after, () => null);

            Assert.AreEqual(32, after.EnabledCount);
            Assert.IsTrue(after.Menu.GameManagementOpensMenu);
        }
    }
}
