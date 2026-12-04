using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>One joined bar of Category tabs, each with its count: "All (31)", "Graphics (9)".</summary>
    internal static class CategoryTabBar
    {
        // SettingCategory.None stands for the "All" tab.
        internal static VisualElement Create(SettingsRegistry registry, SettingCategory openCategory, int allCount, Action<SettingCategory> tabClicked)
        {
            VisualElement bar = PageParts.Row("settings-tab-bar");
            bar.Add(Tab("All (" + allCount + ")", SettingCategory.None, openCategory, tabClicked));
            foreach (SettingCategory category in CategoriesIn(registry))
            {
                string text = category + " (" + SettingsSearch.CountInCategory(registry, category) + ")";
                bar.Add(Tab(text, category, openCategory, tabClicked));
            }
            // UI Toolkit has no :last-child, so the last tab is marked to drop its right border inside the bar's frame.
            bar[bar.childCount - 1].AddToClassList("settings-tab-last");
            return bar;
        }

        private static Button Tab(string text, SettingCategory category, SettingCategory openCategory, Action<SettingCategory> tabClicked)
        {
            Button tab = new Button(() => tabClicked(category));
            tab.text = text;
            // On a narrow page the tab text is cut with "…"; hovering shows the full name and count.
            tab.tooltip = text;
            tab.AddToClassList("settings-tab");
            if (category == openCategory)
            {
                tab.AddToClassList("settings-tab-open");
            }
            return tab;
        }

        // In Registry order, each Category once, so the tabs match the menu's tabs.
        private static List<SettingCategory> CategoriesIn(SettingsRegistry registry)
        {
            List<SettingCategory> categories = new List<SettingCategory>();
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                if (!categories.Contains(group.Category))
                {
                    categories.Add(group.Category);
                }
            }
            return categories;
        }
    }
}
