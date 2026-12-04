using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The searchable list behind Add Setting. On a Category tab it adds into that Category; on the All tab each
    /// Category is a folder, so the developer picks where the new Setting goes.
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
                AddChoices(root, openCategory);
                return root;
            }
            foreach (SettingCategory category in Enum.GetValues(typeof(SettingCategory)))
            {
                if (category == SettingCategory.None)
                {
                    continue;
                }
                AdvancedDropdownItem folder = new AdvancedDropdownItem(category.ToString());
                AddChoices(folder, category);
                root.AddChild(folder);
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

        private void AddChoices(AdvancedDropdownItem parent, SettingCategory category)
        {
            // Search on the All tab lists every folder's entries together, so each one says where it goes.
            string where = openCategory == SettingCategory.None ? " (into " + category + ")" : "";
            foreach (Type choice in choices)
            {
                parent.AddChild(new AddSettingItem(ObjectNames.NicifyVariableName(choice.Name) + where, category, choice));
            }
        }
    }
}
