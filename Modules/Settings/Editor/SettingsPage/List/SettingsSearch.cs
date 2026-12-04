using System;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Which Settings the Settings Page's search box finds: by name, Category, description or class name, any case.</summary>
    internal static class SettingsSearch
    {
        // A missing Setting (its class was deleted) never matches: it has no row, so it must not be counted either.
        internal static bool Matches(string searchText, ISettingBackend setting, SettingCategory category)
        {
            if (setting == null)
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return true;
            }
            string wanted = searchText.Trim();
            SettingMetadata metadata = setting.Metadata;
            return Contains(metadata.DisplayName, wanted)
                || Contains(category.ToString(), wanted)
                || Contains(metadata.Description, wanted)
                || Contains(setting.GetType().Name, wanted);
        }

        internal static int CountMatches(SettingsRegistry registry, string searchText)
        {
            int count = 0;
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend setting in group.Settings)
                {
                    if (Matches(searchText, setting, group.Category))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        internal static int CountInCategory(SettingsRegistry registry, SettingCategory category)
        {
            int count = 0;
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                if (group.Category != category)
                {
                    continue;
                }
                foreach (ISettingBackend setting in group.Settings)
                {
                    if (setting != null)
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        private static bool Contains(string text, string wanted)
        {
            return text != null && text.IndexOf(wanted, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
