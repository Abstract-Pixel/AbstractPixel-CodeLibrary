using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace AbstractPixel.Settings.Tests
{
    // Ticket 11 found these bugs; ticket 13 fixed them. Each test names the finding it guards (C02 and so on).
    [Serializable]
    public class CodeReadFixTests
    {
        [Serializable]
        private sealed class ThrowingToggleSetting : BoolSetting
        {
            protected override void Apply()
            {
                throw new InvalidOperationException("A game's own Setting failing on purpose.");
            }
        }

        [Serializable]
        private sealed class ZeroToOneSliderSetting : FloatSliderSetting
        {
        }

        [Serializable]
        private sealed class ThreeOptionsSetting : OptionsSetting<int>
        {
            public ThreeOptionsSetting()
            {
                SetOptions(new[] { 0, 1, 2 }, new[] { "A", "B", "C" });
            }
        }

        private SettingsRegistry registry;
        private int saveRequestCount;

        [TearDown]
        public void TearDown()
        {
            SettingsStartup.Stop();
            if (registry != null)
            {
                UnityEngine.Object.DestroyImmediate(registry);
            }
        }

        private SettingsManager StartManager(params ISettingBackend[] settings)
        {
            SettingsStartup.Stop();
            saveRequestCount = 0;
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            group.Category = SettingCategory.Gameplay;
            foreach (ISettingBackend setting in settings)
            {
                group.Settings.Add(setting);
            }
            registry.AllSettingsList.Add(group);
            SettingsManager manager = new SettingsManager(registry, () => saveRequestCount++);
            SettingsStartup.StartWith(manager);
            return manager;
        }

        // C02: one Setting throws while loading, so the later Settings never load and the manager never says Loaded.
        [Test]
        public void C02_ThrowDoesNotStopLoad()
        {
            TestToggleSetting laterSetting = new TestToggleSetting();
            SettingsManager manager = StartManager(new ThrowingToggleSetting(), laterSetting);
            SettingsDTO savedData = new SettingsDTO();
            savedData.BooleanSettings["TestToggleSetting"] = true;
            savedData.BooleanSettings["ThrowingToggleSetting"] = true;

            LogAssert.ignoreFailingMessages = true;
            Assert.DoesNotThrow(() => manager.RestoreData(savedData));
            LogAssert.ignoreFailingMessages = false;

            Assert.IsTrue(manager.HasLoaded, "The load should still finish.");
            Assert.IsTrue(laterSetting.CurrentValue, "The later Setting should keep the player's saved true.");
        }

        // C03: a saved slider value outside Min..Max is used as is.
        [Test]
        public void C03_SliderAboveMaxClamps()
        {
            ZeroToOneSliderSetting slider = new ZeroToOneSliderSetting();
            SettingsManager manager = StartManager(slider);
            SettingsDTO savedData = new SettingsDTO();
            savedData.FloatSettings["ZeroToOneSliderSetting"] = 50.0f;

            manager.RestoreData(savedData);

            Assert.LessOrEqual(slider.CurrentValue, slider.MaxValue);
        }

        // C03: a saved option index past the list is kept, so HasSelectedOption is false after load.
        [Test]
        public void C03_BadIndexUsesDefault()
        {
            ThreeOptionsSetting options = new ThreeOptionsSetting();
            SettingsManager manager = StartManager(options);
            SettingsDTO savedData = new SettingsDTO();
            savedData.IntegerSettings["ThreeOptionsSetting"] = 99;

            manager.RestoreData(savedData);

            Assert.IsTrue(options.HasSelectedOption, "Index 99 should be refused; the Default stays.");
        }

        // C04: UI Scale is switched off in the Registry, but a scene load still scales every canvas to the saved 130%.
        [Test]
        public void C04_OffScaleLeavesUi()
        {
            GameObject canvasObject = new GameObject("C04 Canvas", typeof(Canvas), typeof(CanvasScaler));
            try
            {
                canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);

                UIScaleSetting uiScale = new UIScaleSetting();
                typeof(UIScaleSetting).BaseType.BaseType
                    .GetField("<IsEnabled>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)
                    .SetValue(uiScale, false);
                SettingsDTO savedData = new SettingsDTO();
                savedData.FloatSettings["UIScaleSetting"] = 1.3f;
                uiScale.LoadFromSaveData(savedData);

                MethodInfo sceneLoadedHandler = typeof(UIScaleSetting).GetMethod("HandleSceneLoaded", BindingFlags.Instance | BindingFlags.NonPublic);
                sceneLoadedHandler.Invoke(uiScale, new object[] { default(Scene), LoadSceneMode.Single });

                Assert.AreEqual(1920.0f, scaler.referenceResolution.x, 0.01f, "A switched-off Setting must not change canvases.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(canvasObject);
            }
        }

        // C08: asking for a Setting with a null type (an empty Row) throws instead of returning null.
        [Test]
        public void C08_NullTypeFindsNothing()
        {
            StartManager(new TestToggleSetting());

            ISettingBackend found = null;
            Assert.DoesNotThrow(() => found = SettingsActions.Get(null));
            Assert.IsNull(found);
        }

        // C09: Reset to Defaults saves once per Setting (and re-checks every rule each time).
        [Test]
        public void C09_ResetSavesOnce()
        {
            SettingsManager manager = StartManager(new TestToggleSetting(), new TestOtherToggleSetting(), new TestNamedToggleSetting("Named", "Named toggle"));
            manager.FinishLoadingWithDefaults();
            SettingsActions.Set<TestToggleSetting>(true);
            SettingsActions.Set<TestOtherToggleSetting>(true);
            SettingsActions.Set<TestNamedToggleSetting>(true);
            saveRequestCount = 0;

            manager.ResetToDefaults(null);

            Assert.AreEqual(1, saveRequestCount, "Three resets should ask for one save.");
        }

        // C07: a local Volume that is switched off when the scene loads still gets its twin.
        [Test]
        public void C07_OffVolumeGetsTwin()
        {
            GameObject volumeObject = new GameObject("C07 Tunnel Volume");
            volumeObject.SetActive(false);
            try
            {
                Volume localVolume = volumeObject.AddComponent<Volume>();
                localVolume.isGlobal = false;
                VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
                ColorAdjustments exposure = profile.Add<ColorAdjustments>();
                exposure.postExposure.overrideState = true;
                exposure.postExposure.value = 1.0f;
                localVolume.sharedProfile = profile;

                LocalVolumeOffsets.Rebuild(new List<Volume> { localVolume }, 0.0f);

                Assert.AreEqual(2, volumeObject.GetComponents<Volume>().Length, "The Volume and its brightness twin.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(volumeObject);
                // RemoveAll uses Destroy, which Edit mode refuses for objects already gone; only its list cleanup matters here.
                LogAssert.ignoreFailingMessages = true;
                LocalVolumeOffsets.RemoveAll();
                LogAssert.ignoreFailingMessages = false;
            }
        }
    }
}
