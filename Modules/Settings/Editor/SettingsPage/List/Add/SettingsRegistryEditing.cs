using System;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Adds your own Setting class to a Settings Registry from an Editor script or a test, the same way the Settings
    /// Page's "+ Add Setting" button does. It records Undo and marks the Registry dirty.
    /// </summary>
    public static class SettingsRegistryEditing
    {
        /// <summary>Adds a new <typeparamref name="TSetting"/> to the end of the Category. False when nothing was added; the Console says why.</summary>
        public static bool Add<TSetting>(SettingsRegistry registry, SettingCategory category) where TSetting : ISettingBackend, new()
        {
            return Add(registry, typeof(TSetting), category);
        }

        /// <summary>Adds a new Setting of this class to the end of the Category. False when nothing was added; the Console says why.</summary>
        public static bool Add(SettingsRegistry registry, Type settingType, SettingCategory category)
        {
            if (registry == null || settingType == null)
            {
                Debug.LogError("[Settings] Add needs a Registry and a Setting class. Pass your Settings Registry asset and the class, for example Add<MySetting>(registry, SettingCategory.Gameplay).");
                return false;
            }

            bool isUsableSetting = typeof(ISettingBackend).IsAssignableFrom(settingType) && !settingType.IsAbstract && !settingType.IsGenericTypeDefinition;
            if (!isUsableSetting)
            {
                Debug.LogError("[Settings] Add: " + settingType.Name + " is not a Setting. Pick a class that inherits BaseSetting<T> (for example BoolSetting) and is not abstract.");
                return false;
            }

            if (category == SettingCategory.None)
            {
                Debug.LogError("[Settings] Add: pick a real Category for " + settingType.Name + ", not None. It decides which tab shows the Setting.");
                return false;
            }

            if (AddSettingChoices.Missing(registry, new[] { settingType }).Count == 0)
            {
                Debug.LogWarning("[Settings] Add: " + settingType.Name + " is already in Registry '" + registry.name + "'. A game holds each Setting class once, so nothing was added.");
                return false;
            }

            return SettingsListEdit.Add(registry, category, settingType);
        }
    }
}
