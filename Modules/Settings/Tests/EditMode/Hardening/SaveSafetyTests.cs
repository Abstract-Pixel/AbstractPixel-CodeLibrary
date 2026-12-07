using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.Settings.Tests
{
    // Ticket 21: a save from another game version, or a damaged one, never breaks the player's Settings.
    [Serializable]
    public class SaveSafetyTests
    {
        private SettingsRegistry registry;

        [TearDown]
        public void TearDown()
        {
            SettingsStartup.Stop();
            if (registry != null)
            {
                UnityEngine.Object.DestroyImmediate(registry);
            }
        }

        private SettingsManager StartManager(params ISettingBackend[] _settings)
        {
            SettingsStartup.Stop();
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Category = SettingCategory.Gameplay;
            foreach (ISettingBackend setting in _settings)
            {
                group.Settings.Add(setting);
            }
            registry.AllSettingsList.Add(group);
            SettingsManager manager = new SettingsManager(registry, () => { });
            SettingsStartup.StartWith(manager);
            return manager;
        }

        [Test]
        public void MissingSectionWarnsOnce()
        {
            TestToggleSetting toggle = new TestToggleSetting();
            SettingsManager manager = StartManager(toggle);
            SettingsDTO damaged = new SettingsDTO();
            damaged.FloatSettings = null;
            damaged.IntegerSettings = null;
            damaged.BooleanSettings["TestToggleSetting"] = true;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("missing parts"));
            manager.RestoreData(damaged);

            LogAssert.NoUnexpectedReceived();
            Assert.IsTrue(toggle.CurrentValue, "The part that was there still loads.");
            Assert.IsTrue(manager.HasLoaded);
        }

        [Test]
        public void RemovedSettingKeepsValue()
        {
            SettingsManager manager = StartManager(new TestToggleSetting());
            SettingsDTO olderSave = new SettingsDTO();
            olderSave.FloatSettings["SettingRemovedInAnUpdate"] = 0.25f;

            manager.RestoreData(olderSave);
            SettingsDTO nextSave = manager.CaptureData();

            Assert.AreEqual(0.25f, nextSave.FloatSettings["SettingRemovedInAnUpdate"]);
        }

        [Test]
        public void AddedSettingUsesDefault()
        {
            TestToggleSetting newSetting = new TestToggleSetting();
            bool defaultValue = newSetting.CurrentValue;
            SettingsManager manager = StartManager(newSetting);

            manager.RestoreData(new SettingsDTO());

            Assert.AreEqual(defaultValue, newSetting.CurrentValue);
        }
    }
}
