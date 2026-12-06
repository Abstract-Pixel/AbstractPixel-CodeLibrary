using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The pop-up list behind Add Setting: a plain Unity menu (mouse, arrow keys and Enter all work). On a Category tab
    /// it adds into that Category; on the All tab each Setting type opens to its Categories, so the developer picks
    /// where the new Setting goes.
    /// </summary>
    internal static class AddSettingPicker
    {
        internal static void Show(Rect buttonArea, List<Type> choices, SettingCategory openCategory, Action<SettingCategory, Type> picked)
        {
            GenericMenu menu = Build(choices, openCategory, picked);
            menu.DropDown(buttonArea);
        }

        internal static GenericMenu Build(List<Type> choices, SettingCategory openCategory, Action<SettingCategory, Type> picked)
        {
            GenericMenu menu = new GenericMenu();
            if (choices.Count == 0)
            {
                menu.AddDisabledItem(new GUIContent("Every Setting class is already in this game"));
                return menu;
            }

            foreach (Type choice in choices)
            {
                if (openCategory != SettingCategory.None)
                {
                    AddItem(menu, ShownName(choice), () => picked(openCategory, choice));
                    continue;
                }

                foreach (SettingCategory category in Enum.GetValues(typeof(SettingCategory)))
                {
                    if (category != SettingCategory.None)
                    {
                        SettingCategory targetCategory = category;
                        AddItem(menu, ShownName(choice) + "/Into " + category, () => picked(targetCategory, choice));
                    }
                }
            }
            return menu;
        }

        private static void AddItem(GenericMenu menu, string path, GenericMenu.MenuFunction onPicked)
        {
            menu.AddItem(new GUIContent(path), false, onPicked);
        }

        private static string ShownName(Type choice)
        {
            return ObjectNames.NicifyVariableName(choice.Name);
        }
    }
}
