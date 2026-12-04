using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    // Set is the one way to change a Setting: these check what it does and in which order.
    [System.Serializable]
    public class SettingsChangePathTests
    {
        private SettingsRegistry registry;
        private List<string> steps;
        private StepRecordingToggleSetting recordingSetting;
        private TestToggleSetting audioToggle;
        private int saveRequestCount;

        [SetUp]
        public void SetUp()
        {
            // With domain reload off, Settings from the last Play mode run is still running here.
            SettingsStartup.Stop();
            steps = new List<string>();
            saveRequestCount = 0;
            recordingSetting = new StepRecordingToggleSetting();
            audioToggle = new TestToggleSetting();
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            AddGroup(SettingCategory.Gameplay).Settings.Add(recordingSetting);
            AddGroup(SettingCategory.Audio).Settings.Add(audioToggle);
            SettingsStartup.StartWith(new SettingsManager(registry, CountSaveRequest));
        }

        [TearDown]
        public void TearDown()
        {
            SettingsStartup.Stop();
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void GetBeforeLoadGivesDefault()
        {
            Assert.IsFalse(SettingsActions.HasLoaded);

            TestToggleSetting found = SettingsActions.Get<TestToggleSetting>();

            Assert.AreSame(audioToggle, found);
            Assert.AreEqual(found.DefaultValue, found.CurrentValue);
        }

        [Test]
        public void SetRunsTheWholeChangePath()
        {
            SettingsStartup.Current.FinishLoadingWithDefaults();
            recordingSetting.Steps = steps;
            AddRule(recordingSetting, new StepRecordingRule(steps));
            recordingSetting.OnValueChanged += value => steps.Add("changed");
            SettingsActions.AnySettingChanged += RecordAnySettingChanged;
            steps.Clear();
            saveRequestCount = 0;

            SettingsActions.Set<StepRecordingToggleSetting>(true);
            SettingsActions.AnySettingChanged -= RecordAnySettingChanged;

            Assert.IsTrue(recordingSetting.CurrentValue);
            Assert.AreEqual(new[] { "apply", "rules", "changed", "any" }, steps.ToArray());
            Assert.AreEqual(1, saveRequestCount);
        }

        [Test]
        public void WrongTypeChangesNothing()
        {
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error, new System.Text.RegularExpressions.Regex("TestToggleSetting.*Boolean"));

            SettingsActions.Set<TestToggleSetting>("yes");

            Assert.IsFalse(audioToggle.CurrentValue);
            Assert.AreEqual(0, saveRequestCount);
        }

        [Test]
        public void ResetOneCategoryOnly()
        {
            SettingsActions.Set<TestToggleSetting>(true);
            SettingsActions.Set<StepRecordingToggleSetting>(true);

            SettingsActions.ResetToDefaults(SettingCategory.Audio);

            Assert.IsFalse(audioToggle.CurrentValue);
            Assert.IsTrue(recordingSetting.CurrentValue);
        }

        [Test]
        public void ResetResetsEverySetting()
        {
            SettingsActions.Set<TestToggleSetting>(true);
            SettingsActions.Set<StepRecordingToggleSetting>(true);

            SettingsActions.ResetToDefaults();

            Assert.IsFalse(audioToggle.CurrentValue);
            Assert.IsFalse(recordingSetting.CurrentValue);
        }

        [Test]
        public void RestoreDoesNotSaveAgain()
        {
            SettingsDTO saved = new SettingsDTO();
            audioToggle.SaveToSaveData(saved);

            SettingsStartup.Current.RestoreData(saved);

            Assert.AreEqual(0, saveRequestCount);
            Assert.IsTrue(SettingsActions.HasLoaded);
        }

        private void RecordAnySettingChanged(ISettingBackend setting)
        {
            steps.Add("any");
        }

        private void CountSaveRequest()
        {
            saveRequestCount++;
        }

        private SettingsCategoryGroup AddGroup(SettingCategory category)
        {
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Category = category;
            registry.AllSettingsList.Add(group);
            return group;
        }

        private static void AddRule(BoolSetting setting, ISettingDependencyRule rule)
        {
            FieldInfo rulesField = typeof(BaseSetting<bool>).GetField("dependencyRulesList", BindingFlags.Instance | BindingFlags.NonPublic);
            List<ISettingDependencyRule> rules = (List<ISettingDependencyRule>)rulesField.GetValue(setting);
            rules.Add(rule);
        }
    }
}
