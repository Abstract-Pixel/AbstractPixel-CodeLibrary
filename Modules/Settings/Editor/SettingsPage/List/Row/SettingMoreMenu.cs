using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The ⋯ menu of a Setting row: test actions on the player's saved value, then Remove Setting.
    /// The test actions used to be the debug toolbar inside each Setting's inspector.
    /// </summary>
    internal static class SettingMoreMenu
    {
        internal static void Show(Button anchor, SettingRowView row, SettingsRegistry registry, Action registryChanged)
        {
            int groupIndex = row.GroupIndex;
            int settingIndex = row.SettingIndex;
            ISettingBackend setting = registry.AllSettingsList[groupIndex].Settings[settingIndex];
            string name = SettingRowText.Name(setting);
            GenericMenu menu = new GenericMenu();
            menu.AddItem(new GUIContent("Apply now"), false, () => setting.ApplySettingLogic());
            menu.AddItem(new GUIContent("Save to the settings file"), false, () => EditSavedFile(setting, "Saved"));
            menu.AddItem(new GUIContent("Set current value to Default"), false, () => setting.Initialize());
            menu.AddItem(new GUIContent("Wipe its saved value"), false, () => EditSavedFile(setting, "Wiped"));
            menu.AddSeparator("");
            menu.AddItem(new GUIContent("Remove Setting…"), false, () => AskToRemove(registry, row, name, registryChanged));
            menu.DropDown(anchor.worldBound);
        }

        private static void EditSavedFile(ISettingBackend setting, string action)
        {
            bool isSave = action == "Saved";
            SettingsSaveAdapter.EditSavedSettingsFile(settingsData =>
            {
                if (isSave)
                {
                    setting.SaveToSaveData(settingsData);
                }
                else
                {
                    setting.RemoveFromSaveData(settingsData);
                }
            });
            Debug.Log("[Settings] " + action + " " + setting.GetType().Name + " in the settings file (Editor test action).");
        }

        private static void AskToRemove(SettingsRegistry registry, SettingRowView row, string name, Action registryChanged)
        {
            string message = "Remove \"" + name + "\" from this game? Its Row leaves the menu. Ctrl+Z brings it back with all its values.";
            if (!EditorUtility.DisplayDialog("Remove Setting", message, "Remove", "Keep"))
            {
                return;
            }
            SettingsListEdit.Remove(registry, row.GroupIndex, row.SettingIndex);
            registryChanged();
        }
    }
}
