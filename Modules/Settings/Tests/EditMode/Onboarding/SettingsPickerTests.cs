using System.Collections.Generic;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>The rules of the setup's "Which Settings do you want?" step: what it offers, the package checks and what it writes.</summary>
    internal class SettingsPickerTests
    {
        private const string TEMPLATE = "Packages/com.abstractpixel.library/Modules/Settings/SettingsRegistryTemplate.asset";

        private SettingsRegistry registry;

        [SetUp]
        public void SetUp()
        {
            SettingsRegistry template = UnityEditor.AssetDatabase.LoadAssetAtPath<SettingsRegistry>(TEMPLATE);
            Assert.IsNotNull(template, "The library's Registry template is missing at " + TEMPLATE);
            registry = Object.Instantiate(template);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void OffersEverySettingTicked()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);

            Assert.Greater(choices.Count, 20);
            Assert.IsTrue(choices.TrueForAll(choice => choice.IsOn));
        }

        [Test]
        public void CountsPerCategoryAddUp()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);
            int total = 0;
            foreach (SettingCategory category in System.Enum.GetValues(typeof(SettingCategory)))
            {
                total += SettingsPicker.CountIn(choices, category);
            }

            Assert.AreEqual(choices.Count, total);
        }

        [Test]
        public void UntickedAreNotCounted()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);
            SettingChoice first = choices.Find(choice => choice.Category == SettingCategory.Display);
            int before = SettingsPicker.TickedIn(choices, SettingCategory.Display);

            first.IsOn = false;

            Assert.AreEqual(before - 1, SettingsPicker.TickedIn(choices, SettingCategory.Display));
        }

        [Test]
        public void VolumeNeedsBroAudio()
        {
            Assert.AreEqual(SettingsPackage.BroAudio, SettingsPackages.NeededBy(typeof(MasterVolumeSetting)));
        }

        [Test]
        public void ShakeNeedsCinemachine()
        {
            Assert.AreEqual(SettingsPackage.Cinemachine, SettingsPackages.NeededBy(typeof(CameraShakeSetting)));
        }

        [Test]
        public void BrightnessNeedsNothing()
        {
            Assert.AreEqual(SettingsPackage.None, SettingsPackages.NeededBy(typeof(BrightnessSetting)));
        }

        [Test]
        public void MissingPackagesListedOnce()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);

            List<SettingsPackage> missing = SettingsPicker.MissingPackages(choices, package => false);

            CollectionAssert.AreEqual(new[] { SettingsPackage.Cinemachine, SettingsPackage.BroAudio }, missing);
        }

        [Test]
        public void InstalledPackagesNotWarned()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);

            Assert.IsEmpty(SettingsPicker.MissingPackages(choices, package => true));
        }

        [Test]
        public void UntickedSettingsNeedNoPackage()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);
            choices.ForEach(choice => choice.IsOn = choice.Package == SettingsPackage.None);

            Assert.IsEmpty(SettingsPicker.MissingPackages(choices, package => false));
        }

        [Test]
        public void UltraOnlyWithGraphicsPreset()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);
            Assert.IsTrue(SettingsPicker.NeedsUltra(choices));

            choices.Find(choice => choice.SettingType == typeof(GraphicsPresetSetting)).IsOn = false;

            Assert.IsFalse(SettingsPicker.NeedsUltra(choices));
        }

        [Test]
        public void ApplySwitchesOffUntickedOnly()
        {
            List<SettingChoice> choices = SettingsPicker.Choices(registry);
            SettingChoice brightness = choices.Find(choice => choice.SettingType == typeof(BrightnessSetting));
            brightness.IsOn = false;

            int enabled = SettingsPicker.Apply(registry, choices);

            Assert.AreEqual(choices.Count - 1, enabled);
            Assert.IsFalse(registry.AllSettingsList[brightness.GroupIndex].Settings[brightness.SettingIndex].IsEnabled);
            List<SettingChoice> again = SettingsPicker.Choices(registry);
            Assert.AreEqual(choices.Count - 1, again.FindAll(choice => choice.IsOn).Count);
        }
    }
}
