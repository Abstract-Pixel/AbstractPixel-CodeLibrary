using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>Every Setting of one Registry, found by its type. Built once, the first time the Settings Manager is asked for a Setting.</summary>
    internal sealed class SettingsCatalog
    {
        private readonly Dictionary<Type, ISettingBackend> settingsByType = new Dictionary<Type, ISettingBackend>();
        private readonly HashSet<Type> reportedMissing = new HashSet<Type>();
        private readonly string registryName;

        private SettingsCatalog(string registryName)
        {
            this.registryName = registryName;
        }

        public IEnumerable<ISettingBackend> All
        {
            get
            {
                return settingsByType.Values;
            }
        }

        public static SettingsCatalog Build(SettingsRegistry registry)
        {
            SettingsCatalog catalog = new SettingsCatalog(registry.name);

            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                if (group.Settings == null)
                {
                    continue;
                }

                foreach (ISettingBackend setting in group.Settings)
                {
                    catalog.Add(setting, group.Category);
                }
            }

            return catalog;
        }

        private void Add(ISettingBackend setting, SettingCategory category)
        {
            if (setting == null)
            {
                return;
            }

            Type settingType = setting.GetType();
            if (settingsByType.ContainsKey(settingType))
            {
                // Skip only this copy: every later Setting must still load.
                SettingsLog.Warning($"[Settings] Registry '{registryName}' lists {settingType.Name} twice. The second copy is ignored; remove it from the Registry.");
                return;
            }

            AssignCategory(setting, category);
            settingsByType.Add(settingType, setting);
        }

        // Separate from Build: a Setting may look up other Settings while it starts, so the catalog must be stored first.
        public void InitializeAll()
        {
            foreach (ISettingBackend setting in settingsByType.Values)
            {
                setting.Initialize();
            }
        }

        public ISettingBackend Find(Type settingType)
        {
            // An empty menu Row asks with no type. The Row reports itself, so answer "not found" here.
            if (settingType == null)
            {
                return null;
            }

            if (settingsByType.TryGetValue(settingType, out ISettingBackend foundSetting))
            {
                return foundSetting;
            }

            // A menu Row asks for its Setting every time the menu builds, so say it once per Setting.
            if (reportedMissing.Add(settingType))
            {
                SettingsLog.Error($"[Settings] {settingType.Name} is not in Registry '{registryName}'. Add it to the Registry, or stop asking for it. A menu Row for it is hidden.");
            }
            return null;
        }

        private static void AssignCategory(ISettingBackend setting, SettingCategory category)
        {
            if (setting is ICategoryAssignable assignable)
            {
                assignable.AssignCategory(category);
            }
        }
    }
}
