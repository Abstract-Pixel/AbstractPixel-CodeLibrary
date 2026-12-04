using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The searchable list behind Add Setting. On a Category tab it adds into that Category; on the All tab each
    /// Setting type is listed once and opens to its Categories, so the developer picks where the new Setting goes.
    /// </summary>
    internal class AddSettingPicker : AdvancedDropdown
    {
        private readonly List<Type> choices;
        private readonly SettingCategory openCategory;
        private readonly Action<SettingCategory, Type> picked;

        public AddSettingPicker(List<Type> choices, SettingCategory openCategory, Action<SettingCategory, Type> picked) : base(new AdvancedDropdownState())
        {
            this.choices = choices;
            this.openCategory = openCategory;
            this.picked = picked;
            minimumSize = new Vector2(260, 320);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            AdvancedDropdownItem root = new AdvancedDropdownItem("Add Setting");
            if (openCategory != SettingCategory.None)
            {
                foreach (Type choice in choices)
                {
                    root.AddChild(new AddSettingItem(ShownName(choice), openCategory, choice));
                }
                return root;
            }
            // A Setting type has no home Category, so on the All tab each type is listed once and the second click
            // picks where it goes.
            foreach (Type choice in choices)
            {
                AdvancedDropdownItem typeFolder = new AdvancedDropdownItem(ShownName(choice));
                AddCategories(typeFolder, choice);
                root.AddChild(typeFolder);
            }
            return root;
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            if (item is AddSettingItem choice)
            {
                picked(choice.Category, choice.SettingType);
            }
        }

        private static void AddCategories(AdvancedDropdownItem typeFolder, Type choice)
        {
            foreach (SettingCategory category in Enum.GetValues(typeof(SettingCategory)))
            {
                if (category == SettingCategory.None)
                {
                    continue;
                }
                // Search lists only these last entries, so each one names its type as well as its Category.
                typeFolder.AddChild(new AddSettingItem(ShownName(choice) + " into " + category, category, choice));
            }
        }

        private static string ShownName(Type choice)
        {
            return ObjectNames.NicifyVariableName(choice.Name);
        }
    }
}
