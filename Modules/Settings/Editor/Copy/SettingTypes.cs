using System;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Finds the class of a Setting in a Registry by its Save Key.</summary>
    internal static class SettingTypes
    {
        internal static Type Find(SettingsRegistry registry, string saveKey)
        {
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                foreach (ISettingBackend setting in group.Settings)
                {
                    if (setting != null && setting.SaveKey == saveKey)
                    {
                        return setting.GetType();
                    }
                }
            }
            throw new InvalidOperationException("The Registry has no Setting saved as '" + saveKey + "'.");
        }
    }
}
