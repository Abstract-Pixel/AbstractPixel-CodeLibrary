using System.Collections.Generic;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Two Settings must never share a Save Key, or one would overwrite the other's saved value.</summary>
    internal static class SaveKeyCheck
    {
        /// <summary>Every Save Key that more than one Setting in the Registry uses.</summary>
        internal static List<string> Duplicates(SettingsRegistry registry)
        {
            HashSet<string> seen = new HashSet<string>();
            List<string> duplicates = new List<string>();
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend setting in group.Settings)
                {
                    if (setting != null && seen.Add(setting.SaveKey) == false && duplicates.Contains(setting.SaveKey) == false)
                    {
                        duplicates.Add(setting.SaveKey);
                    }
                }
            }
            return duplicates;
        }

        /// <summary>The plain-words problem the page shows when two Settings share a Save Key, or null when all is fine.</summary>
        internal static string PageProblem(SettingsRegistry registry)
        {
            List<string> duplicates = Duplicates(registry);
            if (duplicates.Count == 0)
            {
                return null;
            }
            return "Two Settings share the Save Key '" + string.Join("', '", duplicates) + "'. They overwrite each other's saved value. Give one of them its own class name.";
        }

        /// <summary>False, with the reason in plain words, when the Registry already has a Setting with this Save Key.</summary>
        internal static bool CanAdd(SettingsRegistry registry, ISettingBackend setting, out string why)
        {
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend existing in group.Settings)
                {
                    if (existing != null && existing.SaveKey == setting.SaveKey)
                    {
                        why = $"The Registry already has a Setting saved as '{setting.SaveKey}'. Two Settings with one Save Key would overwrite each other's saved value. Give the new Setting its own name.";
                        return false;
                    }
                }
            }
            why = null;
            return true;
        }
    }
}
