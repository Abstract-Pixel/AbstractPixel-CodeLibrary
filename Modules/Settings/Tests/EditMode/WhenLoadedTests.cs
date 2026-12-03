using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.Settings.Tests
{
    public class WhenLoadedTests
    {
        SettingsRegistry registry;
        int callCount;

        [SetUp]
        public void SetUp()
        {
            // With domain reload off, Settings from the last Play mode run is still running here.
            SettingsStartup.Stop();
            callCount = 0;
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Settings.Add(new TestToggleSetting());
            registry.AllSettingsList.Add(group);
            SettingsStartup.StartWith(new SettingsManager(registry, () => { }));
        }

        [TearDown]
        public void TearDown()
        {
            SettingsStartup.Stop();
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void BeforeLoadedTheCallbackWaitsAndRunsOnceOnLoad()
        {
            SettingsActions.WhenLoaded(CountCall);
            Assert.AreEqual(0, callCount);

            SettingsStartup.Current.FinishLoadingWithDefaults();
            Assert.AreEqual(1, callCount);

            // A second load (for example the debug toolbar reloading the file) must not run it again.
            SettingsStartup.Current.RestoreData(new SettingsDTO());
            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void AfterLoadedTheCallbackRunsAtOnce()
        {
            SettingsStartup.Current.FinishLoadingWithDefaults();

            SettingsActions.WhenLoaded(CountCall);

            Assert.AreEqual(1, callCount);
        }

        [Test]
        public void ANewPlayForgetsWaitingCallbacksAndLoadedState()
        {
            SettingsActions.WhenLoaded(CountCall);
            SettingsStartup.ResetWhenPlayModeStarts();
            SettingsStartup.StartWith(new SettingsManager(registry, () => { }));

            SettingsStartup.Current.FinishLoadingWithDefaults();

            Assert.AreEqual(0, callCount, "A callback from the last Play must not run in the next one.");
        }

        [Test]
        public void WithNoRegistryEveryCallIsSafe()
        {
            SettingsStartup.Stop();
            LogAssert.Expect(LogType.Error, new Regex("Preloaded Assets"));

            SettingsStartup.StartWith(null);

            Assert.IsNull(SettingsActions.Get<TestToggleSetting>());
            SettingsActions.Set<TestToggleSetting>(true);
            SettingsActions.ResetToDefaults();
            SettingsActions.WhenLoaded(CountCall);
            Assert.AreEqual(0, callCount);
        }

        void CountCall()
        {
            callCount++;
        }
    }
}
