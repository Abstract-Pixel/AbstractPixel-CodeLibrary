using System;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Adds a Setting to the end of its Category, or removes one. Both are recorded with Undo and mark the
    /// Registry dirty, so Ctrl+Z brings a removed Setting back with all its values.
    /// </summary>
    internal static class SettingsListEdit
    {
        internal static bool Add(SettingsRegistry registry, SettingCategory category, Type settingType)
        {
            // Without [Serializable] Unity cannot store the Setting in the Registry and only gives a vague
            // [SerializeReference] error, so the missing line is named here before anything is written.
            if (!settingType.IsSerializable)
            {
                Debug.LogError("[Settings] Add Setting cannot store " + settingType.Name + ": the class has no [System.Serializable] line. Add [System.Serializable] above 'class " + settingType.Name + "' in its script, then press + Add Setting again.");
                return false;
            }
            object newSetting;
            try
            {
                newSetting = Activator.CreateInstance(settingType, true);
            }
            catch (Exception problem)
            {
                Debug.LogError("[Settings] Add Setting could not make a new " + settingType.Name + ": " + problem.Message + ". Give the class a constructor with no parameters.");
                return false;
            }
            using (SerializedObject registryData = new SerializedObject(registry))
            {
                int groupIndex = FindOrAddGroup(registryData, category);
                SerializedProperty settings = registryData.FindProperty(SettingsListOrder.SettingsListPath(groupIndex));
                settings.arraySize++;
                settings.GetArrayElementAtIndex(settings.arraySize - 1).managedReferenceValue = newSetting;
                Undo.SetCurrentGroupName("Add Setting");
                registryData.ApplyModifiedProperties();
            }
            return true;
        }

        internal static void Remove(SettingsRegistry registry, int groupIndex, int settingIndex)
        {
            using (SerializedObject registryData = new SerializedObject(registry))
            {
                SerializedProperty settings = registryData.FindProperty(SettingsListOrder.SettingsListPath(groupIndex));
                if (settings == null || settingIndex < 0 || settingIndex >= settings.arraySize)
                {
                    return;
                }
                settings.DeleteArrayElementAtIndex(settingIndex);
                Undo.SetCurrentGroupName("Remove Setting");
                registryData.ApplyModifiedProperties();
            }
        }

        private static int FindOrAddGroup(SerializedObject registryData, SettingCategory category)
        {
            SerializedProperty groups = registryData.FindProperty("AllSettingsList");
            for (int index = 0; index < groups.arraySize; index++)
            {
                if (groups.GetArrayElementAtIndex(index).FindPropertyRelative("Category").intValue == (int)category)
                {
                    return index;
                }
            }
            groups.arraySize++;
            SerializedProperty newGroup = groups.GetArrayElementAtIndex(groups.arraySize - 1);
            newGroup.FindPropertyRelative("Category").intValue = (int)category;
            newGroup.FindPropertyRelative("GroupName").stringValue = category.ToString();
            newGroup.FindPropertyRelative("Settings.List").arraySize = 0;
            return groups.arraySize - 1;
        }
    }
}
