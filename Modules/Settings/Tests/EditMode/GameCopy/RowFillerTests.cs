using System.Collections.Generic;
using AbstractPixel.Settings.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Tests
{
    internal class RowFillerTests
    {
        private readonly List<Object> made = new List<Object>();
        private SettingsRegistry registry;
        private SettingsMenuRows rows;
        private TabPanel displayPanel;

        [SetUp]
        public void SetUp()
        {
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            made.Add(registry);
            SettingsCategoryGroup display = new SettingsCategoryGroup();
            display.Category = SettingCategory.Display;
            display.Settings.Add(new FOVSetting());
            display.Settings.Add(new TestToggleSetting());
            display.Settings.Add(new VSyncSetting());
            registry.AllSettingsList.Add(display);
            SettingsCategoryGroup audio = new SettingsCategoryGroup();
            audio.Category = SettingCategory.Audio;
            audio.Settings.Add(new MasterVolumeSetting());
            registry.AllSettingsList.Add(audio);

            GameObject menu = Make("Menu");
            rows = menu.AddComponent<SettingsMenuRows>();
            SerializedObject slots = new SerializedObject(rows);
            slots.FindProperty("floatSliderRow").objectReferenceValue = Make("Float Row").AddComponent<FloatSettingUISlider>();
            slots.FindProperty("toggleRow").objectReferenceValue = Make("Toggle Row").AddComponent<BoolSettingUI>();
            slots.FindProperty("dropdownRow").objectReferenceValue = Make("Dropdown Row").AddComponent<DropdownSettingUI>();
            slots.ApplyModifiedPropertiesWithoutUndo();

            GameObject panelObject = Make("Display Panel");
            panelObject.transform.SetParent(menu.transform);
            displayPanel = panelObject.AddComponent<TabPanel>();
            SerializedObject panelData = new SerializedObject(displayPanel);
            panelData.FindProperty("category").enumValueIndex = (int)SettingCategory.Display;
            panelData.ApplyModifiedPropertiesWithoutUndo();
            GameObject reset = Make("Reset To Defaults");
            reset.AddComponent<ResetCategoryButton>();
            reset.transform.SetParent(panelObject.transform);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object thing in made)
            {
                if (thing != null)
                {
                    Object.DestroyImmediate(thing);
                }
            }
            made.Clear();
        }

        [Test]
        public void OneRowPerSettingInOrder()
        {
            RowFiller.Fill(displayPanel, registry, rows);

            List<string> names = ChildNames();
            Assert.AreEqual(new List<string> { "[FOVSetting]", "[TestToggleSetting]", "[VSyncSetting]", "Reset To Defaults" }, names);
        }

        [Test]
        public void RunAgainAddsOnlyMissing()
        {
            RowFiller.Fill(displayPanel, registry, rows);
            Object.DestroyImmediate(displayPanel.transform.Find("[TestToggleSetting]").gameObject);
            GameObject own = new GameObject("My Own Row");
            own.transform.SetParent(displayPanel.transform);

            int added = RowFiller.Fill(displayPanel, registry, rows);

            Assert.AreEqual(1, added);
            List<string> names = ChildNames();
            Assert.AreEqual(1, names.FindAll(name => name == "[FOVSetting]").Count);
            Assert.Contains("[TestToggleSetting]", names);
            Assert.Contains("My Own Row", names);
        }

        [Test]
        public void SkipsDisabledSetting()
        {
            SerializedObject registryData = new SerializedObject(registry);
            registryData.FindProperty("AllSettingsList.Array.data[0].Settings.List.Array.data[1].<IsEnabled>k__BackingField").boolValue = false;
            registryData.ApplyModifiedPropertiesWithoutUndo();

            RowFiller.Fill(displayPanel, registry, rows);

            Assert.IsFalse(ChildNames().Contains("[TestToggleSetting]"));
        }

        [Test]
        public void PicksRowTypePerSetting()
        {
            Assert.AreEqual(rows.FloatSliderRow, RowFiller.RowFor(new FOVSetting(), rows));
            Assert.AreEqual(rows.ToggleRow, RowFiller.RowFor(new TestToggleSetting(), rows));
            Assert.AreEqual(rows.DropdownRow, RowFiller.RowFor(new VSyncSetting(), rows));
        }

        // The menu's tab panels sit inside a scroll view; Rows must still land in the panel, which is the scrolled content.
        [Test]
        public void FillsInsideScrollView()
        {
            GameObject viewport = Make("All Setting Pannels");
            viewport.AddComponent<RectTransform>();
            UnityEngine.UI.ScrollRect scrollRect = viewport.AddComponent<UnityEngine.UI.ScrollRect>();
            viewport.transform.SetParent(rows.transform);
            displayPanel.transform.SetParent(viewport.transform);
            scrollRect.content = displayPanel.gameObject.AddComponent<RectTransform>();

            RowFiller.Fill(displayPanel, registry, rows);

            Assert.AreEqual(new List<string> { "[FOVSetting]", "[TestToggleSetting]", "[VSyncSetting]", "Reset To Defaults" }, ChildNames());
            Assert.AreEqual(1, viewport.transform.childCount);
        }

        // Card 5 of the Settings Page fills every tab of the menu at once; a tab with no Category is left alone.
        [Test]
        public void FillsEveryTab()
        {
            GameObject audioObject = Make("Audio Panel");
            audioObject.transform.SetParent(rows.transform);
            TabPanel audioPanel = audioObject.AddComponent<TabPanel>();
            SerializedObject audioData = new SerializedObject(audioPanel);
            audioData.FindProperty("category").enumValueIndex = (int)SettingCategory.Audio;
            audioData.ApplyModifiedPropertiesWithoutUndo();
            GameObject emptyObject = Make("No Category Panel");
            emptyObject.transform.SetParent(rows.transform);
            emptyObject.AddComponent<TabPanel>();

            int added = RowFiller.FillEveryTab(rows, registry);

            Assert.AreEqual(4, added);
            Assert.AreEqual(4, ChildNames().Count);
            Assert.AreEqual("[MasterVolumeSetting]", audioObject.transform.GetChild(0).name);
            Assert.AreEqual(0, emptyObject.transform.childCount);
        }

        // The Controls tab is for the game's own rebinding UI, so Fill Rows leaves it empty even when Controls has Settings.
        [Test]
        public void ControlsTabStaysEmpty()
        {
            SettingsCategoryGroup controls = new SettingsCategoryGroup();
            controls.Category = SettingCategory.Controls;
            controls.Settings.Add(new TestToggleSetting());
            registry.AllSettingsList.Add(controls);
            GameObject controlsObject = Make("Controls Panel");
            controlsObject.transform.SetParent(rows.transform);
            TabPanel controlsPanel = controlsObject.AddComponent<TabPanel>();
            SerializedObject controlsData = new SerializedObject(controlsPanel);
            controlsData.FindProperty("category").enumValueIndex = (int)SettingCategory.Controls;
            controlsData.ApplyModifiedPropertiesWithoutUndo();

            int added = RowFiller.Fill(controlsPanel, registry, rows);

            Assert.AreEqual(0, added);
            Assert.AreEqual(0, controlsObject.transform.childCount);
        }

        private List<string> ChildNames()
        {
            List<string> names = new List<string>();
            foreach (Transform child in displayPanel.transform)
            {
                names.Add(child.name);
            }
            return names;
        }

        private GameObject Make(string name)
        {
            GameObject thing = new GameObject(name);
            made.Add(thing);
            return thing;
        }
    }
}
