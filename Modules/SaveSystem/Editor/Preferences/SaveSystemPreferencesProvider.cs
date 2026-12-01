using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Preferences > Abstract Pixel > Save System: choices for you, in every project.</summary>
    internal static class SaveSystemPreferencesProvider
    {
        internal const string PagePath = "Preferences/Abstract Pixel/Save System";
        internal const string ShowLabelsToggleName = "showLabelsToggle";
        internal const string OnlyProblemsToggleName = "onlyProblemsToggle";

        [SettingsProvider]
        internal static SettingsProvider CreateSaveSystemSettingsProvider()
        {
            SettingsProvider provider = new SettingsProvider(PagePath, SettingsScope.User);
            provider.label = "Save System";
            provider.keywords = new HashSet<string> { "save", "save system", "hierarchy", "label", "badge", "setup wrong" };
            provider.activateHandler = (searchContext, root) => root.Add(BuildSaveSystemPreferencesPage());
            return provider;
        }

        internal static VisualElement BuildSaveSystemPreferencesPage()
        {
            VisualElement page = new VisualElement();
            page.style.paddingLeft = 10;
            page.style.paddingTop = 6;

            Toggle showLabels = CreateSwitchToggle(ShowLabelsToggleName, "Show save labels in the Hierarchy",
                "Turns every save label in the Hierarchy on or off. Only you see this: it is not saved in the project.");
            Toggle onlyProblems = CreateSwitchToggle(OnlyProblemsToggleName, "Only show problems",
                "Shows only the red 'Setup wrong' labels and hides the rest, so a big scene stays calm.");

            showLabels.SetValueWithoutNotify(HierarchyLabelPreferences.ShowLabels);
            onlyProblems.SetValueWithoutNotify(HierarchyLabelPreferences.OnlyShowProblems);
            onlyProblems.SetEnabled(showLabels.value);
            showLabels.RegisterValueChangedCallback(change =>
            {
                HierarchyLabelPreferences.ShowLabels = change.newValue;
                onlyProblems.SetEnabled(change.newValue);
            });
            onlyProblems.RegisterValueChangedCallback(change => HierarchyLabelPreferences.OnlyShowProblems = change.newValue);

            page.Add(showLabels);
            page.Add(onlyProblems);
            return page;
        }

        static Toggle CreateSwitchToggle(string name, string label, string tooltip)
        {
            Toggle toggle = new Toggle(label);
            toggle.name = name;
            toggle.tooltip = tooltip;
            toggle.labelElement.style.minWidth = 210;
            return toggle;
        }
    }
}
