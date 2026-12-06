using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The four Row types a settings menu holds, with the Row prefab each slot points at.</summary>
    internal static class MenuRowTypes
    {
        internal static List<KeyValuePair<string, string>> In(string menuPath)
        {
            List<KeyValuePair<string, string>> types = new List<KeyValuePair<string, string>>();
            GameObject menu = AssetDatabase.LoadAssetAtPath<GameObject>(menuPath);
            SettingsMenuRows slots = menu == null ? null : menu.GetComponent<SettingsMenuRows>();
            if (slots == null)
            {
                return types;
            }
            Add(types, "Slider (decimal numbers)", slots.FloatSliderRow);
            Add(types, "Slider (whole numbers)", slots.IntSliderRow);
            Add(types, "Dropdown", slots.DropdownRow);
            Add(types, "Toggle (on/off)", slots.ToggleRow);
            return types;
        }

        private static void Add(List<KeyValuePair<string, string>> types, string label, Component row)
        {
            if (row != null)
            {
                types.Add(new KeyValuePair<string, string>(label, AssetDatabase.GetAssetPath(row)));
            }
        }
    }
}
