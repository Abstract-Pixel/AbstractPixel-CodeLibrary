using System;
using UnityEditor.IMGUI.Controls;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// One choice in the Add Setting picker. It carries its Category and Setting type itself, because Unity replaces
    /// a dropdown item's id with a hash of its name, so an id lookup finds nothing.
    /// </summary>
    internal class AddSettingItem : AdvancedDropdownItem
    {
        internal SettingCategory Category { get; }
        internal Type SettingType { get; }

        internal AddSettingItem(string name, SettingCategory category, Type settingType) : base(name)
        {
            Category = category;
            SettingType = settingType;
        }
    }
}
