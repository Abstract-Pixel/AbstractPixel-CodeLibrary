using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    internal class SettingBindingTests
    {
        private SettingsRegistry registry;
        private SettingBinding<TestToggleSetting> applier;
        private int applyCount;
        private bool lastValue;

        [SetUp]
        public void SetUp()
        {
            // With domain reload off, Settings from the last Play mode run is still running here.
            SettingsStartup.Stop();
            SettingsActions.ForgetListeners();
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Settings.Add(new TestToggleSetting());
            registry.AllSettingsList.Add(group);
            SettingsStartup.StartWith(new SettingsManager(registry, () => { }));

            applyCount = 0;
            lastValue = false;
            applier = new SettingBinding<TestToggleSetting>(RecordApply);
        }

        [TearDown]
        public void TearDown()
        {
            SettingsStartup.Stop();
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void WaitsForLoadThenApplies()
        {
            applier.Bind();
            Assert.AreEqual(0, applyCount);

            SettingsStartup.Current.FinishLoadingWithDefaults();

            Assert.AreEqual(1, applyCount);
        }

        [Test]
        public void AppliesAtOnceWhenLoaded()
        {
            SettingsStartup.Current.FinishLoadingWithDefaults();

            applier.Bind();

            Assert.AreEqual(1, applyCount);
        }

        [Test]
        public void AppliesEachChange()
        {
            SettingsStartup.Current.FinishLoadingWithDefaults();
            applier.Bind();

            SettingsActions.Set<TestToggleSetting>(true);

            Assert.AreEqual(2, applyCount);
            Assert.IsTrue(lastValue);
        }

        [Test]
        public void IgnoresChangesWhenUnbound()
        {
            SettingsStartup.Current.FinishLoadingWithDefaults();
            applier.Bind();
            applier.Unbind();

            SettingsActions.Set<TestToggleSetting>(true);

            Assert.AreEqual(1, applyCount);
        }

        [Test]
        public void UnboundEarlyNeverApplies()
        {
            applier.Bind();
            applier.Unbind();

            SettingsStartup.Current.FinishLoadingWithDefaults();
            SettingsActions.Set<TestToggleSetting>(true);

            Assert.AreEqual(0, applyCount);
        }

        [Test]
        public void BoundTwiceAppliesOnce()
        {
            applier.Bind();
            applier.Unbind();
            applier.Bind();

            SettingsStartup.Current.FinishLoadingWithDefaults();

            Assert.AreEqual(1, applyCount);
        }

        private void RecordApply(TestToggleSetting setting)
        {
            applyCount++;
            lastValue = setting.CurrentValue;
        }
    }
}
