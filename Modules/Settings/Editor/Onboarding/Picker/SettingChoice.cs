using System;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>One line of the "Which Settings do you want?" picker: a Setting in the Registry and whether the developer keeps it.</summary>
    internal sealed class SettingChoice
    {
        internal int GroupIndex;
        internal int SettingIndex;
        internal Type SettingType;
        internal string DisplayName;
        internal SettingCategory Category;
        internal bool IsOn;

        internal SettingsPackage Package
        {
            get { return SettingsPackages.NeededBy(SettingType); }
        }
    }
}
