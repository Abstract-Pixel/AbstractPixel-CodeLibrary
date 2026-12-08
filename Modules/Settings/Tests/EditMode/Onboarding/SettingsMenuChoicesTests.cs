using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>The setup's menu choices (who opens the menu, which inputs work) land on the menu's Settings Menu Opener.</summary>
    internal class SettingsMenuChoicesTests
    {
        private const string MENU = "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Prefabs/BaseSettingsMenu.prefab";

        private GameObject menu;

        [SetUp]
        public void SetUp()
        {
            menu = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(MENU));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(menu);
        }

        [Test]
        public void OwnButtonKeepsOpenerOn()
        {
            Assert.IsTrue(SettingsMenuChoices.Apply(menu, new MenuInputChoice()));

            Assert.IsTrue(menu.GetComponentInChildren<SettingsMenuOpener>(true).enabled);
        }

        [Test]
        public void GmTurnsOpenerOff()
        {
            SettingsMenuChoices.Apply(menu, new MenuInputChoice { GameManagementOpensMenu = true });

            Assert.IsFalse(menu.GetComponentInChildren<SettingsMenuOpener>(true).enabled);
        }

        [Test]
        public void InputChoicesAreStored()
        {
            SettingsMenuChoices.Apply(menu, new MenuInputChoice { Keyboard = false, Mouse = false });

            SerializedObject opener = new SerializedObject(menu.GetComponentInChildren<SettingsMenuOpener>(true));
            Assert.IsFalse(opener.FindProperty("cancelWithKeyboard").boolValue);
            Assert.IsTrue(opener.FindProperty("cancelWithGamepad").boolValue);
            Assert.IsFalse(opener.FindProperty("mouseWorks").boolValue);
        }

        [Test]
        public void NoOpenerIsReported()
        {
            GameObject plain = new GameObject("Plain");

            Assert.IsFalse(SettingsMenuChoices.Apply(plain, new MenuInputChoice()));

            Object.DestroyImmediate(plain);
        }
    }
}
