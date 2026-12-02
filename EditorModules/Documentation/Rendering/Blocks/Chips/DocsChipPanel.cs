using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A row of choices with one panel under it. Picking a choice empties the panel and lets that choice fill it
    /// again. The choices are separate chips, or one joined <see cref="DocsTabRow"/>. The try-it block, the file
    /// preview and the Scenes status demo are all built on it.
    /// </summary>
    public static class DocsChipPanel
    {
        public const string RootClass = "docs-chip-panel";
        public const string ChipClass = "docs-chip-choice";
        public const string SelectedClass = "docs-chip-choice-selected";
        public const string PanelClass = "docs-chip-panel-content";

        /// <summary>Draws the choices and shows the one at <paramref name="_firstSelected"/>.</summary>
        public static VisualElement Create(IList<DocsChipChoice> _choices, int _firstSelected = 0, bool _asTabs = false)
        {
            VisualElement root = new VisualElement();
            root.AddToClassList(RootClass);
            if (!_asTabs)
            {
                root.AddToClassList("docs-status-demo");
            }

            VisualElement panel = new VisualElement();
            panel.AddToClassList(PanelClass);
            int first = _firstSelected >= 0 && _firstSelected < _choices.Count ? _firstSelected : 0;
            if (_asTabs)
            {
                AddTabs(root, panel, _choices, first);
            }
            else
            {
                AddChips(root, panel, _choices, first);
            }
            root.Add(panel);
            if (_choices.Count > 0)
            {
                _choices[first].FillPanel(panel);
            }
            return root;
        }

        private static void AddTabs(VisualElement _root, VisualElement _panel, IList<DocsChipChoice> _choices, int _first)
        {
            List<string> labels = new List<string>();
            foreach (DocsChipChoice choice in _choices)
            {
                labels.Add(choice.Label);
            }
            DocsTabRow tabs = new DocsTabRow(labels, _index =>
            {
                _panel.Clear();
                _choices[_index].FillPanel(_panel);
            });
            tabs.Select(_first);
            _root.Add(tabs.Root);
        }

        private static void AddChips(VisualElement _root, VisualElement _panel, IList<DocsChipChoice> _choices, int _first)
        {
            VisualElement chipRow = new VisualElement();
            chipRow.AddToClassList("docs-status-demo-buttons");
            _root.Add(chipRow);
            List<Button> chips = new List<Button>();
            for (int index = 0; index < _choices.Count; index++)
            {
                DocsChipChoice choice = _choices[index];
                Button chip = new Button();
                chip.text = choice.Label;
                chip.AddToClassList("docs-status-demo-button");
                chip.AddToClassList(ChipClass);
                chip.clicked += () => Select(chips, chip, _panel, choice);
                chips.Add(chip);
                chipRow.Add(chip);
            }
            if (chips.Count > 0)
            {
                foreach (Button chip in chips)
                {
                    chip.EnableInClassList(SelectedClass, chip == chips[_first]);
                }
            }
        }

        private static void Select(List<Button> _chips, Button _picked, VisualElement _panel, DocsChipChoice _choice)
        {
            foreach (Button chip in _chips)
            {
                chip.EnableInClassList(SelectedClass, chip == _picked);
            }
            _panel.Clear();
            _choice.FillPanel(_panel);
        }
    }
}
