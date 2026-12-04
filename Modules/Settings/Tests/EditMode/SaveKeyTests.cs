using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    [System.Serializable]
    public class SaveKeyTests
    {
        [Test]
        public void SaveKeyIsTheClassName()
        {
            TestToggleSetting setting = new TestToggleSetting();

            Assert.AreEqual("TestToggleSetting", setting.SaveKey);
        }

        [Test]
        public void RenamedReadsOldSaveKey()
        {
            SettingsDTO savedData = new SettingsDTO();
            savedData.BooleanSettings["OldToggleSetting"] = true;
            RenamedToggleSetting setting = new RenamedToggleSetting();

            setting.LoadFromSaveData(savedData);

            Assert.AreEqual(true, setting.CurrentValue);
        }

        [Test]
        public void RenamedSavesUnderNewName()
        {
            RenamedToggleSetting setting = new RenamedToggleSetting();
            setting.SetValue(true);
            SettingsDTO savedData = new SettingsDTO();

            setting.SaveToSaveData(savedData);

            Assert.IsTrue(savedData.BooleanSettings.ContainsKey("RenamedToggleSetting"));
        }

        [Test]
        public void MissingKeepsDefault()
        {
            TestToggleSetting setting = new TestToggleSetting();
            setting.Initialize();

            setting.LoadFromSaveData(new SettingsDTO());

            Assert.AreEqual(false, setting.CurrentValue);
        }
    }
}
