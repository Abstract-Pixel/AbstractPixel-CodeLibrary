using System.Collections.Generic;
using AbstractPixel.GameManagement.Debugging;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Fills the footer with the selected row's changed-only details, stacks before and after.</summary>
    internal static class DetailsFooter
    {
        private const string InputTooltip = "This state's Input effect calls EnableOnly: only the listed Input Action Maps turn on, and every other map that was on turns off.";

        private const string RuleTooltip = "This state's input map rules switched these Input Action Maps. Maps the state does not list are never changed.";

        public static void Show(VisualElement _pane, RowDetails _details)
        {
            _pane.Clear();
            if (!string.IsNullOrEmpty(_details.Title))
            {
                _pane.Add(Text(_details.Title, "gm-bold"));
            }
            if (_details.RequesterText.Length > 0)
            {
                _pane.Add(TextLine("Requester", _details.RequesterText));
            }
            if (_details.ReasonText.Length > 0)
            {
                _pane.Add(TextLine("Reason", _details.ReasonText));
            }
            foreach (ChangeLine change in _details.Changes)
            {
                _pane.Add(ChangeRow(change));
            }
            if (_details.Message != null)
            {
                _pane.Add(Text(_details.Message, "gm-muted", "gm-d-line"));
            }
            if (_details.StackAfter.Count > 0 || _details.StackBefore.Count > 0)
            {
                _pane.Add(StackRow("Stack before", _details.StackBefore, true));
                _pane.Add(StackRow("Stack after", _details.StackAfter, false));
            }
        }

        private static VisualElement TextLine(string _key, string _value)
        {
            VisualElement row = Line(_key);
            Label value = Text(_value, "gm-d-wrap");
            value.tooltip = _value;
            row.Add(value);
            return row;
        }

        private static VisualElement ChangeRow(ChangeLine _change)
        {
            VisualElement row = Line(_change.Name);
            if (!_change.IsInput)
            {
                row.Add(Text(_change.Before));
                row.Add(Text("→", "gm-dim", "gm-chip-arrow"));
                row.Add(Text(_change.After));
                return row;
            }

            row.tooltip = _change.RuleText != null ? RuleTooltip : InputTooltip;
            VisualElement chips = new VisualElement();
            chips.AddToClassList("gm-chip-row");
            AddChips(chips, _change.MapsOff, " map off", "gm-chip-remove");
            if (_change.MapsOff.Count > 0 && _change.MapsOn.Count > 0)
            {
                chips.Add(Text("→", "gm-dim", "gm-chip-arrow"));
            }
            AddChips(chips, _change.MapsOn, " map on", "gm-chip-add");
            if (_change.MapsOff.Count == 0 && _change.MapsOn.Count == 0)
            {
                chips.Add(Text(_change.Before + " → " + _change.After));
            }
            row.Add(chips);
            if (_change.RuleText != null)
            {
                row.Add(Text(_change.RuleText, "gm-d-wrap", "gm-dim"));
            }
            return row;
        }

        private static void AddChips(VisualElement _into, List<string> _maps, string _suffix, string _colorClass)
        {
            foreach (string map in _maps)
            {
                _into.Add(Text(map + _suffix, "gm-chip", _colorClass));
            }
        }

        private static VisualElement StackRow(string _label, List<DebuggerStackEntry> _stack, bool _first)
        {
            VisualElement line = Line(_label);
            if (_first)
            {
                line.AddToClassList("gm-d-gap");
            }
            VisualElement chips = new VisualElement();
            chips.AddToClassList("gm-d-stack-row");
            if (_stack.Count == 0)
            {
                chips.Add(Text("No state active", "gm-dim"));
            }
            for (int i = 0; i < _stack.Count; i++)
            {
                if (i > 0)
                {
                    chips.Add(Text("›", "gm-sep"));
                }
                chips.Add(StateChip(_stack[i]));
            }
            line.Add(chips);
            return line;
        }

        private static VisualElement StateChip(DebuggerStackEntry _entry)
        {
            VisualElement chip = new VisualElement();
            chip.AddToClassList("gm-state-chip");
            VisualElement dot = new VisualElement();
            dot.AddToClassList("gm-state-dot");
            if (_entry.Color != StateColors.None)
            {
                dot.AddToClassList("gm-state-dot-" + _entry.Color);
            }
            chip.Add(dot);
            chip.Add(Text(_entry.Name, _entry.IsTop ? "gm-bold" : "gm-dim"));
            return chip;
        }

        private static VisualElement Line(string _key)
        {
            VisualElement line = new VisualElement();
            line.AddToClassList("gm-d-line");
            line.Add(Text(_key, "gm-d-k"));
            return line;
        }

        private static Label Text(string _text, params string[] _classes)
        {
            Label label = new Label(_text);
            foreach (string cssClass in _classes)
            {
                label.AddToClassList(cssClass);
            }
            return label;
        }
    }
}
