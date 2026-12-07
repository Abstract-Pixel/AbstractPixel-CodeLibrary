using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Card 2 "Settings in this game": search box, Category tabs, one row per Setting and the footer.
    /// Typing refills only the tabs and rows, so the search box keeps its focus.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    // The search and open tab are meant to survive Play, so the developer comes back to the same view.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    internal class SettingsListCard
    {
        // Kept between page rebuilds (Undo, project change), so the developer stays where they were.
        private static string searchText = "";
        private static SettingCategory openCategory = SettingCategory.None;
        // Only one Setting is open at a time; remembered by its Save Key so a reorder keeps it open.
        private static string openSettingKey = "";
        // Set after "+ Add Setting", so the page offers to add the new Setting's Row; cleared once Rows are filled.
        private static bool addedSinceFill;

        private readonly SettingsRegistry registry;
        private readonly Action registryChanged;
        private readonly VisualElement tabsAndRows = new VisualElement();
        private bool isSearching;
        private SettingRowDrag drag;

        public SettingsListCard(SettingsRegistry registry, Action registryChanged)
        {
            this.registry = registry;
            this.registryChanged = registryChanged;
        }

        public VisualElement Create()
        {
            VisualElement section = PageParts.Section("2. Settings in this game", "Find, order and switch off the Settings of this game. The order here is the order of the Rows in the menu.", SettingsDocTopics.SETTINGS_PAGE, out VisualElement card);
            if (registry == null)
            {
                card.Add(PageParts.Hint("No Registry yet. Create one in card 1 to see its Settings here."));
                return section;
            }
            card.Add(AddSettingLine());
            card.Add(Separator());
            ToolbarSearchField search = new ToolbarSearchField();
            search.value = searchText;
            search.AddToClassList("settings-search");
            search.RegisterValueChangedCallback(_change =>
            {
                searchText = _change.newValue;
                Fill();
            });
            card.Add(search);
            card.Add(tabsAndRows);
            Fill();
            card.Add(Footer());
            return section;
        }

        private void Fill()
        {
            tabsAndRows.Clear();
            isSearching = !string.IsNullOrWhiteSpace(searchText);
            int allCount = SettingsSearch.CountMatches(registry, searchText);
            tabsAndRows.Add(CategoryTabBar.Create(registry, openCategory, allCount, OpenTab));
            if (isSearching)
            {
                tabsAndRows.Add(PageParts.Hint(CountHint(allCount)));
            }
            tabsAndRows.Add(SettingColumns.HeaderLine());
            drag = new SettingRowDrag(MoveRow);
            for (int groupIndex = 0; groupIndex < registry.AllSettingsList.Count; groupIndex++)
            {
                AddRowsOfGroup(groupIndex);
            }
        }

        private void AddRowsOfGroup(int groupIndex)
        {
            SettingsCategoryGroup group = registry.AllSettingsList[groupIndex];
            // A search looks through every tab; without one, only the open tab's Settings show.
            bool isGroupShown = isSearching || openCategory == SettingCategory.None || openCategory == group.Category;
            if (!isGroupShown)
            {
                return;
            }
            // Numbers restart in each Category (as in the menu), so a list of several Categories names each one.
            bool isTitleNeeded = openCategory != group.Category;
            for (int settingIndex = 0; settingIndex < group.Settings.Count; settingIndex++)
            {
                ISettingBackend setting = group.Settings[settingIndex];
                if (setting == null && !isSearching)
                {
                    tabsAndRows.Add(MissingScriptRow(groupIndex, settingIndex));
                    continue;
                }
                if (setting == null || !SettingsSearch.Matches(searchText, setting, group.Category))
                {
                    continue;
                }
                if (isTitleNeeded)
                {
                    Label title = new Label(group.Category + "  (" + group.Settings.Count + ")");
                    title.tooltip = group.Category + " Category: " + group.Settings.Count + " Settings in it. Drag a row's handle to change the order.";
                    title.AddToClassList("settings-group-title");
                    tabsAndRows.Add(title);
                    isTitleNeeded = false;
                }
                AddRow(setting, groupIndex, settingIndex);
            }
        }

        private void AddRow(ISettingBackend setting, int groupIndex, int settingIndex)
        {
            bool isOpen = setting.SaveKey == openSettingKey;
            SettingRowView row = new SettingRowView(setting, groupIndex, settingIndex, new RowLook(isSearching, isOpen));
            row.EnabledChanged += _isEnabled => SetEnabled(groupIndex, settingIndex, _isEnabled);
            row.OpenClicked += () => ToggleOpen(setting.SaveKey);
            row.MoreClicked += _button => SettingMoreMenu.Show(_button, row, registry, registryChanged);
            drag.Register(row);
            tabsAndRows.Add(row);
            if (isOpen)
            {
                tabsAndRows.Add(new OpenedSettingView(registry, groupIndex, settingIndex, registryChanged));
            }
        }

        // A Setting whose class was deleted loads as null. Shown so it can be seen and removed (like the preset table).
        private VisualElement MissingScriptRow(int groupIndex, int settingIndex)
        {
            VisualElement line = PageParts.Row("settings-missing-row");
            Label name = new Label("Missing script");
            name.tooltip = "This Setting's class was deleted or renamed, so it does nothing in the game. Remove it, or bring the class back.";
            line.Add(name);
            Button remove = new Button(() => RemoveMissing(groupIndex, settingIndex));
            remove.text = "Remove";
            remove.tooltip = "Take this missing Setting out of the Registry. Undo works.";
            line.Add(remove);
            return line;
        }

        private void RemoveMissing(int groupIndex, int settingIndex)
        {
            SettingsListEdit.Remove(registry, groupIndex, settingIndex);
            registryChanged();
        }

        private void ToggleOpen(string saveKey)
        {
            openSettingKey = openSettingKey == saveKey ? "" : saveKey;
            Fill();
        }

        private string CountHint(int matchCount)
        {
            string matchWord = matchCount == 1 ? " match" : " matches";
            return matchCount + matchWord + " for \"" + searchText.Trim() + "\". Counts show how many Settings each Category has.";
        }

        private void OpenTab(SettingCategory category)
        {
            openCategory = category;
            Fill();
        }

        private void MoveRow(SettingRowView dragged, SettingRowView dropTarget)
        {
            SettingsListOrder.Move(registry, dragged.GroupIndex, dragged.SettingIndex, dropTarget.SettingIndex);
            registryChanged();
        }

        private void SetEnabled(int groupIndex, int settingIndex, bool isEnabled)
        {
            using (SerializedObject registryData = new SerializedObject(registry))
            {
                string path = SettingsListOrder.SettingsListPath(groupIndex) + ".Array.data[" + settingIndex + "].<IsEnabled>k__BackingField";
                SerializedProperty enabled = registryData.FindProperty(path);
                if (enabled == null)
                {
                    UnityEngine.Debug.LogError("[Settings] The Settings Page could not find the Enabled box at " + path + " in " + registry.name + ". Reimport the library or report it.");
                    return;
                }
                enabled.boolValue = isEnabled;
                Undo.SetCurrentGroupName(isEnabled ? "Keep Setting in game" : "Leave Setting out of game");
                registryData.ApplyModifiedProperties();
            }
            registryChanged();
        }

        // Add Setting sits above the list (owner), so it is never buried under a long list of rows.
        private VisualElement AddSettingLine()
        {
            VisualElement line = PageParts.Row("settings-add-line");
            Button add = new Button();
            add.clicked += () => ShowPicker(add);
            add.text = "+ Add Setting";
            add.tooltip = "Pick a Setting this game does not have yet. On a Category tab it goes into that Category.";
            add.AddToClassList("settings-add-button");
            line.Add(add);
            if (addedSinceFill)
            {
                Button fill = new Button(FillAfterAdd);
                fill.text = "Add its Row to your menus";
                fill.tooltip = "Runs Fill Rows on every tab of your Settings Menu prefab, so the new Setting gets its Row.";
                line.Add(fill);
            }
            return line;
        }

        private void FillAfterAdd()
        {
            // Kept when the fill failed, so the developer can fix what the Console names and press it again.
            if (OwnLookCard.FillEveryTabOfCurrentMenu())
            {
                addedSinceFill = false;
                registryChanged();
            }
        }

        private static VisualElement Separator()
        {
            VisualElement separator = new VisualElement();
            separator.AddToClassList("settings-add-separator");
            return separator;
        }

        private void ShowPicker(Button add)
        {
            AddSettingPicker.Show(add.worldBound, AddSettingChoices.ForRegistry(registry), openCategory, AddPicked);
        }

        private void AddPicked(SettingCategory category, Type settingType)
        {
            SettingsListEdit.Add(registry, category, settingType);
            addedSinceFill = true;
            registryChanged();
        }

        private static VisualElement Footer()
        {
            VisualElement footer = PageParts.Row("gm-list-footer");
            Label hint = new Label("\"Needs in a scene\" says what a scene must have for the Setting to work. Untick a Setting to leave it out of this game.");
            hint.tooltip = hint.text;
            hint.AddToClassList("gm-drop-hint");
            footer.Add(hint);
            return footer;
        }
    }
}
