using System;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>"Make a new Setting from this one": the script it writes and how the new Setting joins the Registry.</summary>
    [Serializable]
    public class NewSettingTests
    {
        private static SettingsRegistry RegistryWithFov(out FOVSetting fov)
        {
            SettingsRegistry registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            SettingsCategoryGroup group = new SettingsCategoryGroup();
            fov = new FOVSetting();
            group.Settings.Add(fov);
            registry.AllSettingsList.Add(group);
            return registry;
        }

        [Test]
        public void ScriptInheritsOriginal()
        {
            string text = NewSettingCopier.ScriptText(typeof(FOVSetting), "MyFov");

            StringAssert.Contains("public class MyFov : FOVSetting", text);
            StringAssert.Contains("[System.Serializable]", text);
        }

        [Test]
        public void NameMustBeFree()
        {
            Assert.IsFalse(NewSettingCopier.NameProblem("FOVSetting", out string used));
            StringAssert.Contains("already", used);
            Assert.IsFalse(NewSettingCopier.NameProblem("My Fov", out string spaces));
            StringAssert.Contains("letters", spaces);
            Assert.IsTrue(NewSettingCopier.NameProblem("BrandNewFovName", out string none));
            Assert.IsNull(none);
        }

        [Test]
        public void AddCopyJoinsRegistry()
        {
            SettingsRegistry registry = RegistryWithFov(out FOVSetting fov);
            string json = JsonUtility.ToJson(fov);

            ISettingBackend added = NewSettingCopier.AddCopy(registry, "FOVSetting", typeof(NewSettingTestsFov));

            Assert.AreEqual("NewSettingTestsFov", added.SaveKey);
            Assert.AreEqual("FOVSetting", registry.AllSettingsList[0].Settings[0].SaveKey);
            Assert.AreSame(added, registry.AllSettingsList[0].Settings[1]);
            Assert.AreEqual(json, JsonUtility.ToJson(added));
            Assert.IsEmpty(SaveKeyCheck.Duplicates(registry));
        }

        [Test]
        public void AddCopyRefusesUsedKey()
        {
            SettingsRegistry registry = RegistryWithFov(out FOVSetting fov);

            InvalidOperationException problem = Assert.Throws<InvalidOperationException>(
                () => NewSettingCopier.AddCopy(registry, "FOVSetting", typeof(FOVSetting)));

            StringAssert.Contains("Save Key", problem.Message);
            Assert.AreEqual(1, registry.AllSettingsList[0].Settings.Count);
        }
    }
}
