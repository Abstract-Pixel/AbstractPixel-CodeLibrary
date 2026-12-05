using System.IO;
using AbstractPixel.Core;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>The library menu ships an empty Controls tab, ready for a game's rebinding UI.</summary>
    internal class ControlsTabTests
    {
        private const string MENU_PATH = "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Prefabs/BaseSettingsMenu.prefab";
        private const string RUNTIME_ASMDEF = "Packages/com.abstractpixel.library/Modules/Settings/Runtime/AbstractPixel.Settings.asmdef";
        internal const string CONTROLS_CONTENT = "Controls Content - put your rebinding UI here";
        private const string EDITOR_ASMDEF = "Packages/com.abstractpixel.library/Modules/Settings/Editor/AbstractPixel.Settings.Editor.asmdef";

        [Test]
        public void ControlsTabAfterGameplay()
        {
            GameObject menu = AssetDatabase.LoadAssetAtPath<GameObject>(MENU_PATH);
            TabController tabs = menu.GetComponentInChildren<TabController>(true);
            SerializedProperty list = new SerializedObject(tabs).FindProperty("allTabsList");

            int last = list.arraySize - 1;
            TabPanel lastPanel = (TabPanel)list.GetArrayElementAtIndex(last).FindPropertyRelative("TabPanel").objectReferenceValue;
            TabPanel beforeLast = (TabPanel)list.GetArrayElementAtIndex(last - 1).FindPropertyRelative("TabPanel").objectReferenceValue;
            Assert.AreEqual(SettingCategory.Controls, lastPanel.Category);
            Assert.AreEqual(SettingCategory.Gameplay, beforeLast.Category);
            Assert.IsNotNull(list.GetArrayElementAtIndex(last).FindPropertyRelative("TabButton").objectReferenceValue);
        }

        [Test]
        public void PanelEmptyInScrollView()
        {
            TabPanel panel = ControlsPanel(AssetDatabase.LoadAssetAtPath<GameObject>(MENU_PATH));

            Assert.IsNotNull(panel.GetComponentInParent<ScrollRect>(true));
            Assert.IsNotNull(panel.GetComponent<LayoutGroup>());
            Assert.IsNotNull(panel.transform.Find(CONTROLS_CONTENT));
            Assert.AreEqual(0, panel.GetComponentsInChildren<ISettingUIBinding>(true).Length);
        }

        // Every panel clears the selection when it turns on, then selects its first option for a controller. The empty
        // Controls panel has no option, so it must hand the selection back to its own tab button instead of to nothing.
        [Test]
        public void PadSelectionStaysOnTab()
        {
            GameObject menu = AssetDatabase.LoadAssetAtPath<GameObject>(MENU_PATH);
            TabPanel panel = ControlsPanel(menu);
            AutoSelectUIOnEnable autoSelect = panel.GetComponent<AutoSelectUIOnEnable>();
            Object selected = new SerializedObject(autoSelect).FindProperty("selectableToSelect").objectReferenceValue;

            Assert.IsNotNull(selected, "The Controls panel selects nothing for a controller, so the selection is lost.");
            Assert.AreEqual("ControlsTabButton", selected.name);
        }

        [Test]
        public void NoInputRebindingReference()
        {
            StringAssert.DoesNotContain("InputRebinding", File.ReadAllText(Path.GetFullPath(RUNTIME_ASMDEF)));
            StringAssert.DoesNotContain("InputRebinding", File.ReadAllText(Path.GetFullPath(EDITOR_ASMDEF)));
        }

        internal static TabPanel ControlsPanel(GameObject menu)
        {
            foreach (TabPanel panel in menu.GetComponentsInChildren<TabPanel>(true))
            {
                if (panel.Category == SettingCategory.Controls)
                {
                    return panel;
                }
            }
            Assert.Fail("The menu has no Controls tab panel.");
            return null;
        }
    }
}
