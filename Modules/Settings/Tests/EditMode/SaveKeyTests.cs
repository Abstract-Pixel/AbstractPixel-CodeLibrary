using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    public class SaveKeyTests
    {
        [Test]
        public void SaveKeyIsTheClassName()
        {
            TestToggleSetting setting = new TestToggleSetting();

            Assert.AreEqual("TestToggleSetting", setting.SaveKey);
        }

        [Test]
        public void RenamedSettingReadsItsOldSaveKey()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.BooleanSettings["OldToggleSetting"] = true;
            RenamedToggleSetting setting = new RenamedToggleSetting();

            setting.LoadFromDataTransferObject(savedData);

            Assert.AreEqual(true, setting.CurrentValue);
        }

        [Test]
        public void RenamedSettingSavesUnderItsNewName()
        {
            RenamedToggleSetting setting = new RenamedToggleSetting();
            setting.SetValue(true);
            SettingsDTO savedData = new SettingsDTO();

            setting.SaveToDataTransferObject(savedData);

            Assert.IsTrue(savedData.BooleanSettings.ContainsKey("RenamedToggleSetting"));
        }

        [Test]
        public void SettingMissingFromTheSaveKeepsItsDefault()
        {
            TestToggleSetting setting = new TestToggleSetting();
            setting.Initialize();

            setting.LoadFromDataTransferObject(new SettingsDTO());

            Assert.AreEqual(false, setting.CurrentValue);
        }
    }
}
