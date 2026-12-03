using System;
using System.Collections;
using System.Collections.Generic;
using AbstractPixel.SaveSystem;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace AbstractPixel.Settings.PlayModeTests
{
    // Checks that Settings start in code, save through save system v2 and come back on the next launch.
    public class SettingsSaveTests
    {
        // One storage for the whole test, so a restarted save system reads what the first one wrote.
        MemoryStorageService storage;
        SaveSystemConfigSO config;
        int settingsLoadedCount;
        int settingsFileWriteCount;
        readonly List<Object> createdObjects = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            storage = new MemoryStorageService();
            config = CreateConfig();
            StartSaveSystemOnMemory();
            settingsLoadedCount = 0;
            settingsFileWriteCount = 0;
            SaveEventBus.OnSaveCompleted += CountSettingsFileWrite;
            SettingsActions.OnSettingsLoaded += CountSettingsLoaded;
        }

        [TearDown]
        public void TearDown()
        {
            SaveEventBus.OnSaveCompleted -= CountSettingsFileWrite;
            SettingsActions.OnSettingsLoaded -= CountSettingsLoaded;
            foreach (Object createdObject in createdObjects)
            {
                Object.Destroy(createdObject);
            }
            createdObjects.Clear();
            // Put back the save system and Settings the game itself started, for the tests that run after these.
            SaveStartup.StartFromConfig();
            SettingsStartup.Start(SettingsRegistrySource.Find());
        }

        [Test]
        public void TheGamesOwnSettingsAreLoadedBeforeAnyTestSceneRuns()
        {
            // The test scene's Awake ran after Unity's BeforeSceneLoad start, as a game's first scene does.
            Assert.IsTrue(SettingsActions.HasLoaded, "Settings start in code before the first scene, so they are Loaded in its Awake.");
        }

        [UnityTest]
        public IEnumerator ChangedSetting_IsBackAfterTheGameRestarts_AndSettingsLoadedFiresOnce()
        {
            StartSettings(out TestToggleSetting firstToggle);
            Assert.AreEqual(1, settingsLoadedCount, "A first launch applies the Defaults and fires OnSettingsLoaded once.");
            Assert.IsFalse(firstToggle.CurrentValue);

            SettingsActions.Set<TestToggleSetting>(true);
            yield return new WaitForSecondsRealtime((float)SettingsSaveDelay.DelaySeconds + 0.3f);
            Assert.AreEqual(1, settingsFileWriteCount, "The Settings Manager writes the file about a second after the change.");

            // A new save system on the same storage is what the next launch of the game sees.
            StartSaveSystemOnMemory();
            settingsLoadedCount = 0;
            StartSettings(out TestToggleSetting secondToggle);

            Assert.IsTrue(secondToggle.CurrentValue, "The saved Setting should be back as soon as Settings start.");
            Assert.AreEqual(1, settingsLoadedCount, "OnSettingsLoaded fires once: from the restore, not again from the Defaults.");
        }

        [UnityTest]
        public IEnumerator DraggingASliderForThreeSecondsWritesTheSettingsFileAtMostTwice()
        {
            StartSettings(out TestToggleSetting toggle);
            float dragEnd = Time.realtimeSinceStartup + 3f;
            bool value = false;

            while (Time.realtimeSinceStartup < dragEnd)
            {
                value = !value;
                SettingsActions.Set<TestToggleSetting>(value);
                yield return null;
            }
            yield return new WaitForSecondsRealtime((float)SettingsSaveDelay.DelaySeconds + 0.5f);

            Assert.That(settingsFileWriteCount, Is.InRange(1, 2));
        }

        [UnityTest]
        public IEnumerator WhenTheSaveSystemStartsFirst_SettingsStillReadTheSave()
        {
            StartSettings(out TestToggleSetting _);
            SettingsActions.Set<TestToggleSetting>(true);
            SettingsStartup.SaveIfUnsaved();
            yield return null;

            StartSaveSystemOnMemory();
            StartSettings(out TestToggleSetting restoredToggle);

            Assert.IsTrue(restoredToggle.CurrentValue);
            Assert.IsTrue(SettingsActions.HasLoaded);
        }

        [UnityTest]
        public IEnumerator WhenSettingsStartFirst_TheyStartTheSaveSystemThemselves()
        {
            // As at the start of Play: no save system yet, and its own BeforeSceneLoad start has not run.
            SaveStartup.ResetWhenPlayModeStarts();
            Assert.IsNull(SaveActions.Session);

            StartSettings(out TestToggleSetting _);
            yield return null;

            Assert.IsNotNull(SaveActions.Session, "Settings must start the save system before reading it.");
            Assert.IsTrue(SettingsActions.HasLoaded);
        }

        [UnityTest]
        public IEnumerator WhenLoadedRunsOnceTheSaveWasRead()
        {
            int whenLoadedCount = 0;
            SettingsStartup.Stop();
            SettingsActions.WhenLoaded(() => whenLoadedCount++);

            StartSettings(out TestToggleSetting _);
            yield return null;

            Assert.AreEqual(1, whenLoadedCount);
        }

        void StartSaveSystemOnMemory()
        {
            SaveStartup.Start(config, storage, new UnitySceneInfo(), () => Time.realtimeSinceStartupAsDouble);
        }

        void CountSettingsLoaded()
        {
            settingsLoadedCount++;
        }

        void CountSettingsFileWrite(Type saveFileClass)
        {
            if (saveFileClass == typeof(SaveFiles.Settings))
            {
                settingsFileWriteCount++;
            }
        }

        // Every start gets its own Registry and Setting, so a restored value can't come from memory left over.
        void StartSettings(out TestToggleSetting toggle)
        {
            toggle = new TestToggleSetting();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Settings.List.Add(toggle);
            SettingsRegistry registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            registry.AllSettingsList.Add(group);
            createdObjects.Add(registry);

            // Start stops the Settings that ran before, as a new launch of the game would.
            SettingsStartup.Start(registry);
        }

        // SaveFiles.Settings is a built-in save file, so a config with an empty save file list still has its row.
        SaveSystemConfigSO CreateConfig()
        {
            SaveSystemConfigSO newConfig = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            newConfig.ReplaceSaveFileList(new List<SaveFileDefinition>());
            createdObjects.Add(newConfig);
            return newConfig;
        }
    }

    // A Setting that only stores its value, so the test checks saving and nothing else.
    [Serializable]
    public sealed class TestToggleSetting : BoolSetting
    {
    }
}
