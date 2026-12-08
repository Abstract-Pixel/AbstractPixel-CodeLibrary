// Still reads the retired AutoVerticalNavigation so menus that keep it go on working.
#pragma warning disable CS0618
using System.Collections.Generic;
using AbstractPixel.Core.UI;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Fill Rows: makes one Row per Enabled Setting of a tab's Category, from the menu's Row slots, in Registry order.
    /// Rows already there (by Setting) are kept, so running it again only adds what is missing.
    /// The Controls tab is left empty: it holds the game's own rebinding UI, not Rows.
    /// </summary>
    internal static class RowFiller
    {
        private const string TARGET_TYPE_PATH = "targetSetting.selectedClassAssemblyQualifiedName";
        private const string TARGET_NAME_PATH = "targetSetting.selectedClassName";

        /// <summary>Returns how many Rows were added. A Setting with no matching Row slot is skipped and reported.</summary>
        internal static int Fill(TabPanel panel, SettingsRegistry registry, SettingsMenuRows rows)
        {
            if (panel.Category == SettingCategory.Controls)
            {
                return 0;
            }
            HashSet<string> shownTypes = ShownSettingTypes(panel.transform);
            int added = 0;
            foreach (ISettingBackend setting in SubheadingGroups.InOrder(EnabledSettingsOf(registry, panel.Category)))
            {
                string typeName = setting.GetType().AssemblyQualifiedName;
                if (shownTypes.Contains(typeName))
                {
                    RepairDeviceRow(panel, setting, rows);
                    RefreshShownRow(panel, setting, rows);
                    continue;
                }
                MonoBehaviour row = RowFor(setting, rows);
                if (row == null)
                {
                    Debug.LogWarning($"[Settings] Fill Rows skipped {setting.GetType().Name}: the menu's Row slots have no Row for it. Set the matching slot on the menu's Settings Menu Rows.", rows);
                    continue;
                }
                SubheadingSetup.EnsureAbove(panel.transform, setting, row, InsertIndex(panel.transform));
                AddRow(panel.transform, row, setting);
                shownTypes.Add(typeName);
                added++;
            }
            RebuildNavigation(panel);
            return added;
        }

        /// <summary>Fill Rows on every tab panel under the menu. Panels with no Category are skipped. Returns Rows added.</summary>
        internal static int FillEveryTab(SettingsMenuRows rows, SettingsRegistry registry)
        {
            int added = 0;
            foreach (TabPanel panel in rows.GetComponentsInChildren<TabPanel>(true))
            {
                if (panel.Category == SettingCategory.None)
                {
                    continue;
                }
                added += Fill(panel, registry, rows);
            }
            return added;
        }

        /// <summary>
        /// Fill Rows on every tab of a menu prefab, saved back to the prefab. With _startFromEmptyTabs the Rows, headers and
        /// subheadings already there are removed first, so the menu ends with exactly the enabled Settings (the setup
        /// wizard does this, because the player may go Back and pick fewer Settings). Returns Rows added, or -1 when the prefab has
        /// no Settings Menu Rows (so it is not a Settings Menu).
        /// </summary>
        internal static int FillEveryTabOfPrefab(string menuPath, SettingsRegistry registry, bool _startFromEmptyTabs)
        {
            GameObject contents = PrefabUtility.LoadPrefabContents(menuPath);
            try
            {
                SettingsMenuRows rows = contents.GetComponentInChildren<SettingsMenuRows>(true);
                if (rows == null)
                {
                    return -1;
                }
                if (_startFromEmptyTabs)
                {
                    ClearEveryTab(rows);
                }
                int added = FillEveryTab(rows, registry);
                PrefabUtility.SaveAsPrefabAsset(contents, menuPath);
                return added;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
            }
        }

        // Removes the Rows, device headers and subheadings that Fill made. The Controls tab holds the game's own UI, so it stays.
        private static void ClearEveryTab(SettingsMenuRows rows)
        {
            foreach (TabPanel panel in rows.GetComponentsInChildren<TabPanel>(true))
            {
                if (panel.Category == SettingCategory.None || panel.Category == SettingCategory.Controls)
                {
                    continue;
                }
                List<GameObject> toRemove = new List<GameObject>();
                foreach (ISettingUIBinding binding in panel.GetComponentsInChildren<ISettingUIBinding>(true))
                {
                    toRemove.Add(((MonoBehaviour)binding).gameObject);
                }
                foreach (Transform child in panel.transform)
                {
                    if (child.name.StartsWith("[Header ") || child.name.StartsWith("[Subheading "))
                    {
                        toRemove.Add(child.gameObject);
                    }
                }
                foreach (GameObject row in toRemove)
                {
                    Object.DestroyImmediate(row);
                }
            }
        }

        /// <summary>The Row slot for a Setting's type: slider for float and int, dropdown for a list, toggle for on/off.</summary>
        internal static MonoBehaviour RowFor(ISettingBackend setting, SettingsMenuRows rows)
        {
            if (setting is FloatSliderSetting)
            {
                return rows.FloatSliderRow;
            }
            if (setting is IntSliderSetting)
            {
                return rows.IntSliderRow;
            }
            if (setting is IOptionsSetting)
            {
                return rows.DropdownRow;
            }
            if (setting is BaseSetting<bool>)
            {
                return rows.ToggleRow;
            }
            return null;
        }

        private static IEnumerable<ISettingBackend> EnabledSettingsOf(SettingsRegistry registry, SettingCategory category)
        {
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                if (group == null || group.Category != category)
                {
                    continue;
                }
                foreach (ISettingBackend setting in group.Settings)
                {
                    if (setting != null && setting.IsEnabled)
                    {
                        yield return setting;
                    }
                }
            }
        }

        // Rows made before device Rows had a header and a toggler get them now, so running Fill Rows again repairs a menu.
        private static void RepairDeviceRow(TabPanel panel, ISettingBackend setting, SettingsMenuRows rows)
        {
            IDeviceSpecificSetting device = setting as IDeviceSpecificSetting;
            MonoBehaviour template = RowFor(setting, rows);
            if (device == null || template == null)
            {
                return;
            }
            string typeName = setting.GetType().AssemblyQualifiedName;
            foreach (ISettingUIBinding binding in panel.GetComponentsInChildren<ISettingUIBinding>(true))
            {
                SerializedProperty target = new SerializedObject((MonoBehaviour)binding).FindProperty(TARGET_TYPE_PATH);
                if (target != null && target.stringValue == typeName)
                {
                    Transform row = ((MonoBehaviour)binding).transform;
                    DeviceRowSetup.Prepare(panel.transform, device, template, row.GetSiblingIndex());
                    DeviceRowSetup.Show(panel.transform, row.gameObject, device.ForGamepad);
                    return;
                }
            }
        }

        // Running Fill Rows again gives a menu made earlier its subheadings and real names.
        private static void RefreshShownRow(TabPanel panel, ISettingBackend setting, SettingsMenuRows rows)
        {
            MonoBehaviour template = RowFor(setting, rows);
            if (template == null)
            {
                return;
            }
            string typeName = setting.GetType().AssemblyQualifiedName;
            foreach (ISettingUIBinding binding in panel.GetComponentsInChildren<ISettingUIBinding>(true))
            {
                SerializedProperty target = new SerializedObject((MonoBehaviour)binding).FindProperty(TARGET_TYPE_PATH);
                if (target != null && target.stringValue == typeName)
                {
                    SubheadingSetup.EnsureAbove(panel.transform, setting, template, ((MonoBehaviour)binding).transform.GetSiblingIndex());
                    RowPreviewText.Apply((MonoBehaviour)binding, setting);
                    return;
                }
            }
        }

        private static HashSet<string> ShownSettingTypes(Transform panel)
        {
            HashSet<string> shownTypes = new HashSet<string>();
            foreach (ISettingUIBinding binding in panel.GetComponentsInChildren<ISettingUIBinding>(true))
            {
                SerializedProperty target = new SerializedObject((MonoBehaviour)binding).FindProperty(TARGET_TYPE_PATH);
                if (target != null && string.IsNullOrEmpty(target.stringValue) == false)
                {
                    shownTypes.Add(target.stringValue);
                }
            }
            return shownTypes;
        }

        private static void AddRow(Transform panel, MonoBehaviour template, ISettingBackend setting)
        {
            IDeviceSpecificSetting deviceSetting = setting as IDeviceSpecificSetting;
            if (deviceSetting != null)
            {
                DeviceRowSetup.Prepare(panel, deviceSetting, template, InsertIndex(panel));
            }
            GameObject rowObject = InstantiateRow(template.gameObject, panel);
            Undo.RegisterCreatedObjectUndo(rowObject, "Fill Rows");
            rowObject.name = "[" + setting.GetType().Name + "]";
            rowObject.transform.SetSiblingIndex(InsertIndex(panel));
            IDeviceSpecificSetting device = setting as IDeviceSpecificSetting;
            if (device != null)
            {
                DeviceRowSetup.Show(panel, rowObject, device.ForGamepad);
            }
            MonoBehaviour row = (MonoBehaviour)rowObject.GetComponent(template.GetType());
            SerializedObject rowData = new SerializedObject(row);
            rowData.FindProperty(TARGET_TYPE_PATH).stringValue = setting.GetType().AssemblyQualifiedName;
            rowData.FindProperty(TARGET_NAME_PATH).stringValue = setting.GetType().Name;
            rowData.ApplyModifiedPropertiesWithoutUndo();
            RowPreviewText.Apply(row, setting);
        }

        private static GameObject InstantiateRow(GameObject template, Transform panel)
        {
            if (PrefabUtility.IsPartOfPrefabAsset(template))
            {
                return (GameObject)PrefabUtility.InstantiatePrefab(template, panel);
            }
            return Object.Instantiate(template, panel);
        }

        // New Rows go above the tab's Reset to Defaults button, which stays last.
        private static int InsertIndex(Transform panel)
        {
            ResetCategoryButton reset = panel.GetComponentInChildren<ResetCategoryButton>(true);
            if (reset != null && reset.transform.parent == panel)
            {
                return reset.transform.GetSiblingIndex();
            }
            return panel.childCount - 1;
        }

        private static void RebuildNavigation(TabPanel panel)
        {
            AutoVerticalNavigation navigation = panel.GetComponent<AutoVerticalNavigation>();
            if (navigation != null)
            {
                navigation.BuildNavigation();
            }
        }
    }
}
