using AbstractPixel.Settings.Editor;
using System;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    // The Saving foldout: what it says about the Save Key and what happens when a developer changes it.
    [Serializable]
    public class SavingTextTests
    {
        [Test]
        public void SaveKeyIsTheClassName()
        {
            Assert.AreEqual("TestToggleSetting", SavingText.SaveKey(new TestToggleSetting()));
        }

        [Test]
        public void SameKeyGivesNoWarning()
        {
            Assert.IsNull(SavingText.ChangeWarning("TestToggleSetting", "TestToggleSetting"));
        }

        [Test]
        public void ChangedKeyWarnsOfLoss()
        {
            string warning = SavingText.ChangeWarning("TestToggleSetting", "BrightToggle");

            StringAssert.Contains("lose", warning);
            StringAssert.Contains("[SettingSaveKey(\"TestToggleSetting\")]", warning);
        }

        [Test]
        public void EmptyKeyWarnsToo()
        {
            Assert.IsNotNull(SavingText.ChangeWarning("TestToggleSetting", "  "));
        }

        [Test]
        public void OldKeysFromAttributes()
        {
            Assert.AreEqual("OldToggleSetting", SavingText.OldKeys(new RenamedToggleSetting()));
            Assert.AreEqual("", SavingText.OldKeys(new TestToggleSetting()));
        }
    }
}
