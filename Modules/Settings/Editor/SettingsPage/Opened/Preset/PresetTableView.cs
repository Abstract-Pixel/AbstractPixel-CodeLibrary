using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Preset table of the Graphics Preset: one row per Setting a tier controls, one column per tier, headed by
    /// the tier and its Unity quality level. Each cell edits the value that tier gives that Setting.
    /// </summary>
    internal class PresetTableView
    {
        private readonly SerializedProperty tiers;
        private readonly SettingsRegistry registry;
        private readonly Action registryChanged;
        private readonly List<List<string>> targetsPerTier = new List<List<string>>();

        public PresetTableView(SerializedProperty presetSetting, SettingsRegistry registry, Action registryChanged)
        {
            tiers = SettingProperties.Field(presetSetting, "OptionValues");
            this.registry = registry;
            this.registryChanged = registryChanged;
        }

        public VisualElement Create()
        {
            VisualElement table = new VisualElement();
            table.AddToClassList("settings-preset-table");
            if (tiers == null || tiers.arraySize == 0)
            {
                table.Add(PageParts.Hint("No tiers yet. They are made from the project's Unity quality levels the first time the game runs."));
                return table;
            }
            ReadTargets();
            List<string> rows = PresetTableRows.Rows(targetsPerTier);
            table.Add(HeaderLine());
            foreach (string target in rows)
            {
                table.Add(SettingLine(target));
            }
            if (rows.Count == 0)
            {
                table.Add(PageParts.Hint("No Setting is in the table yet. Add one below; each tier then gives it its own value."));
            }
            table.Add(PageParts.LeftButton("+ Add a Setting to the table", () => ShowAddMenu(rows)));
            return table;
        }

        private void ReadTargets()
        {
            for (int tierIndex = 0; tierIndex < tiers.arraySize; tierIndex++)
            {
                SerializedProperty mappings = Mappings(tierIndex);
                List<string> targets = new List<string>();
                for (int index = 0; index < mappings.arraySize; index++)
                {
                    targets.Add(mappings.GetArrayElementAtIndex(index).FindPropertyRelative(PresetTableRows.TARGET_NAME).stringValue);
                }
                targetsPerTier.Add(targets);
            }
        }

        private VisualElement HeaderLine()
        {
            VisualElement line = PageParts.Row("settings-preset-head");
            line.Add(NameCell("Setting"));
            for (int tierIndex = 0; tierIndex < tiers.arraySize; tierIndex++)
            {
                SerializedProperty tier = tiers.GetArrayElementAtIndex(tierIndex);
                int qualityIndex = tier.FindPropertyRelative("UnityQualityIndex").intValue;
                Label header = new Label(tier.FindPropertyRelative("TierName").stringValue + "\n" + QualityHeader.Text(qualityIndex));
                header.tooltip = QualityHeader.Tooltip(qualityIndex);
                header.AddToClassList("settings-preset-header-label");
                line.Add(Slot(header, "settings-preset-header-slot"));
            }
            VisualElement removeSpacer = new VisualElement();
            removeSpacer.AddToClassList("settings-preset-remove");
            line.Add(removeSpacer);
            return line;
        }

        private VisualElement SettingLine(string target)
        {
            VisualElement line = PageParts.Row("settings-preset-row");
            Type settingType = Type.GetType(target);
            ISettingBackend setting = FindInRegistry(settingType);
            string name = setting != null ? SettingRowText.Name(setting) : (settingType != null ? ObjectNames.NicifyVariableName(settingType.Name) : "Missing script");
            line.Add(NameCell(name));
            for (int tierIndex = 0; tierIndex < tiers.arraySize; tierIndex++)
            {
                line.Add(Slot(Cell(tierIndex, target, setting), null));
            }
            Button remove = new Button(() => RemoveRow(target));
            remove.text = "×";
            remove.AddToClassList("settings-preset-remove");
            remove.tooltip = "Take " + name + " out of the table. Undo works.";
            line.Add(remove);
            return line;
        }

        private VisualElement Cell(int tierIndex, string target, ISettingBackend setting)
        {
            int mappingIndex = PresetTableRows.FindMapping(targetsPerTier[tierIndex], target);
            if (mappingIndex >= 0)
            {
                return SetCell(tierIndex, target, PresetCellField.Create(Mappings(tierIndex).GetArrayElementAtIndex(mappingIndex), setting));
            }
            Button add = new Button(() => AddMapping(tierIndex, Type.GetType(target)));
            add.text = "+";
            add.tooltip = "This tier leaves the Setting as the player set it. Click to give it a value in this tier.";
            add.AddToClassList("settings-preset-cell");
            return add;
        }

        // A cell with a value: the value field, with a small minus button on its right edge that clears it back to "+".
        private VisualElement SetCell(int tierIndex, string target, VisualElement field)
        {
            VisualElement cell = new VisualElement();
            cell.AddToClassList("settings-preset-set-cell");
            field.AddToClassList("settings-preset-set-field");
            cell.Add(field);
            Button clear = new Button(() => ClearCell(tierIndex, target));
            clear.text = "−";
            clear.tooltip = "Remove this value: the preset leaves this Setting as it is.";
            clear.AddToClassList("settings-preset-clear");
            cell.Add(clear);
            return cell;
        }

        private void ClearCell(int tierIndex, string target)
        {
            if (PresetTableRows.RemoveMapping(Mappings(tierIndex), target))
            {
                Save("Remove Preset value");
            }
        }

        private void ShowAddMenu(List<string> rows)
        {
            GenericMenu menu = new GenericMenu();
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                for (int index = 0; index < group.Settings.Count; index++)
                {
                    ISettingBackend setting = group.Settings[index];
                    if (setting == null || setting is GraphicsPresetSetting || rows.Contains(setting.GetType().AssemblyQualifiedName))
                    {
                        continue;
                    }
                    Type settingType = setting.GetType();
                    menu.AddItem(new GUIContent(group.Category + "/" + SettingRowText.Name(setting)), false, () => AddToEveryTier(settingType));
                }
            }
            menu.ShowAsContext();
        }

        private void AddToEveryTier(Type settingType)
        {
            for (int tierIndex = 0; tierIndex < tiers.arraySize; tierIndex++)
            {
                AppendMapping(tierIndex, settingType);
            }
            Save("Add Setting to Preset table");
        }

        private void AddMapping(int tierIndex, Type settingType)
        {
            AppendMapping(tierIndex, settingType);
            Save("Add Preset value");
        }

        private void AppendMapping(int tierIndex, Type settingType)
        {
            SerializedProperty mappings = Mappings(tierIndex);
            mappings.arraySize++;
            SerializedProperty mapping = mappings.GetArrayElementAtIndex(mappings.arraySize - 1);
            mapping.FindPropertyRelative("TargetSettingType.selectedClassName").stringValue = settingType.Name;
            mapping.FindPropertyRelative(PresetTableRows.TARGET_NAME).stringValue = settingType.AssemblyQualifiedName;
        }

        private void RemoveRow(string target)
        {
            for (int tierIndex = 0; tierIndex < tiers.arraySize; tierIndex++)
            {
                PresetTableRows.RemoveMapping(Mappings(tierIndex), target);
            }
            Save("Remove Setting from Preset table");
        }

        private void Save(string undoName)
        {
            Undo.SetCurrentGroupName(undoName);
            tiers.serializedObject.ApplyModifiedProperties();
            registryChanged();
        }

        private SerializedProperty Mappings(int tierIndex)
        {
            return tiers.GetArrayElementAtIndex(tierIndex).FindPropertyRelative("Mappings");
        }

        private ISettingBackend FindInRegistry(Type settingType)
        {
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                for (int index = 0; index < group.Settings.Count; index++)
                {
                    if (group.Settings[index] != null && group.Settings[index].GetType() == settingType)
                    {
                        return group.Settings[index];
                    }
                }
            }
            return null;
        }

        // Every column cell sits in a slot of the same width, so a Button ("+") with other default margins than a
        // field or dropdown cannot push the row out of line with the rows above and below it.
        private static VisualElement Slot(VisualElement content, string extraClass)
        {
            VisualElement slot = new VisualElement();
            slot.AddToClassList("settings-preset-slot");
            if (extraClass != null)
            {
                slot.AddToClassList(extraClass);
            }
            slot.Add(content);
            return slot;
        }

        private static Label NameCell(string text)
        {
            Label cell = new Label(text);
            cell.tooltip = text;
            cell.AddToClassList("settings-preset-name");
            return cell;
        }
    }
}
