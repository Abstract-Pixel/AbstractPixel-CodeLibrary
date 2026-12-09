using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// One Category of the "Which Settings do you want?" picker, drawn like a docs table: a header bar (name, "N of M
    /// picked", All and None) and under it a table with the columns #, Setting, Package and Picked. The table starts
    /// folded, so 80 Settings stay easy to scan.
    /// </summary>
    internal static class SettingsPickerSection
    {
        /// <summary>Builds the section. <paramref name="_firstNumber"/> is the number of its first row, so numbers run on across Categories.</summary>
        internal static VisualElement Build(SettingCategory _category, List<SettingChoice> _choices, int _firstNumber, Action _changed)
        {
            int total = SettingsPicker.CountIn(_choices, _category);
            VisualElement section = new VisualElement();
            section.AddToClassList("pick-section");

            Label arrow = new Label();
            Label name = new Label(_category.ToString());
            Label count = new Label();
            VisualElement table = new VisualElement();
            table.AddToClassList("pick-table");
            table.style.display = DisplayStyle.None;
            List<Toggle> ticks = new List<Toggle>();

            Action showCount = () => count.text = SettingsPicker.TickedIn(_choices, _category) + " of " + total + " picked";
            Action onTickChanged = () =>
            {
                showCount();
                _changed();
            };
            Action<bool> setFolded = _folded =>
            {
                table.style.display = _folded ? DisplayStyle.None : DisplayStyle.Flex;
                arrow.text = _folded ? "\u25B6" : "\u25BC";
            };
            setFolded(true);
            showCount();

            VisualElement header = BuildHeader(arrow, name, count, _category, ticks);
            foreach (Label clickable in new[] { arrow, name, count })
            {
                clickable.RegisterCallback<ClickEvent>(_click => setFolded(table.style.display == DisplayStyle.Flex));
            }

            table.Add(BuildTableHeader());
            int number = _firstNumber;
            int rowIndex = 0;
            foreach (SettingChoice choice in _choices)
            {
                if (choice.Category != _category)
                {
                    continue;
                }
                VisualElement row = BuildRow(choice, number, rowIndex % 2 == 1, onTickChanged);
                ticks.Add(row.Q<Toggle>());
                table.Add(row);
                number++;
                rowIndex++;
            }
            section.Add(header);
            section.Add(table);
            return section;
        }

        private static VisualElement BuildHeader(Label _arrow, Label _name, Label _count, SettingCategory _category, List<Toggle> _ticks)
        {
            VisualElement header = new VisualElement();
            header.AddToClassList("pick-head");
            _arrow.AddToClassList("pick-head__arrow");
            _name.AddToClassList("pick-head__name");
            _count.AddToClassList("pick-head__count");
            header.Add(_arrow);
            header.Add(_name);
            header.Add(_count);
            VisualElement space = new VisualElement();
            space.style.flexGrow = 1;
            header.Add(space);
            header.Add(BulkButton("All", true, _category, _ticks));
            header.Add(BulkButton("None", false, _category, _ticks));
            return header;
        }

        // Sets every Setting of the Category on or off. The ticks follow through their change events, which also update the count.
        private static Button BulkButton(string _text, bool _isOn, SettingCategory _category, List<Toggle> _ticks)
        {
            Button button = new Button(() =>
            {
                foreach (Toggle tick in _ticks)
                {
                    tick.value = _isOn;
                }
            });
            button.text = _text;
            button.tooltip = "Tick or untick every " + _category + " Setting.";
            button.AddToClassList("pick-head__button");
            return button;
        }

        private static VisualElement BuildTableHeader()
        {
            VisualElement header = new VisualElement();
            header.AddToClassList("pick-row");
            header.AddToClassList("pick-row--header");
            header.Add(Cell("#", "pick-cell--number"));
            header.Add(Cell("Setting", "pick-cell--name"));
            header.Add(Cell("Package", "pick-cell--package"));
            header.Add(Cell("Picked", "pick-cell--picked"));
            return header;
        }

        private static VisualElement BuildRow(SettingChoice _choice, int _number, bool _isAlternate, Action _changed)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("pick-row");
            if (_isAlternate)
            {
                row.AddToClassList("pick-row--alternate");
            }
            row.Add(Cell(_number.ToString(), "pick-cell--number"));
            row.Add(Cell(_choice.DisplayName, "pick-cell--name"));
            row.Add(BuildPackageCell(_choice.Package));

            VisualElement pickedCell = new VisualElement();
            pickedCell.AddToClassList("pick-cell");
            pickedCell.AddToClassList("pick-cell--picked");
            Toggle tick = new Toggle();
            tick.value = _choice.IsOn;
            tick.RegisterValueChangedCallback(_change =>
            {
                _choice.IsOn = _change.newValue;
                _changed();
            });
            pickedCell.Add(tick);
            row.Add(pickedCell);
            return row;
        }

        // The package a Setting needs; a warning icon and a tooltip say when it is not installed yet.
        private static VisualElement BuildPackageCell(SettingsPackage _package)
        {
            VisualElement cell = new VisualElement();
            cell.AddToClassList("pick-cell");
            cell.AddToClassList("pick-cell--package");
            if (_package == SettingsPackage.None)
            {
                cell.Add(new Label("-"));
                return cell;
            }
            cell.Add(new Label(SettingsPackages.ShortName(_package)));
            if (!SettingsPackages.IsInstalled(_package))
            {
                Image warning = new Image();
                warning.image = EditorGUIUtility.IconContent("console.warnicon.sml").image;
                warning.AddToClassList("pick-cell__warning");
                cell.Add(warning);
                cell.tooltip = SettingsPackages.Warning(_package);
            }
            return cell;
        }

        private static Label Cell(string _text, string _columnClass)
        {
            Label cell = new Label(_text);
            cell.AddToClassList("pick-cell");
            cell.AddToClassList(_columnClass);
            return cell;
        }
    }
}
