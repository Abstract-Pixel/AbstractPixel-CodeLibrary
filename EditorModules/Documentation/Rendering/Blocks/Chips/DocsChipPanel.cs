using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A row of chips with one panel under it. Picking a chip empties the panel and lets that chip fill it again. The
    /// try-it block, the file preview and the Scenes status demo are all built on it.
    /// </summary>
    public static class DocsChipPanel
    {
        public const string RootClass = "docs-chip-panel";
        public const string ChipClass = "docs-chip-choice";
        public const string SelectedClass = "docs-chip-choice-selected";
        public const string PanelClass = "docs-chip-panel-content";

        /// <summary>Draws the chips and shows the chip at <paramref name="_firstSelected"/>.</summary>
        public static VisualElement Create(IList<DocsChipChoice> _choices, int _firstSelected = 0)
        {
            VisualElement root = new VisualElement();
            root.AddToClassList(RootClass);
            root.AddToClassList("docs-status-demo");

            VisualElement chipRow = new VisualElement();
            chipRow.AddToClassList("docs-status-demo-buttons");
            root.Add(chipRow);

            VisualElement panel = new VisualElement();
            panel.AddToClassList(PanelClass);
            root.Add(panel);

            List<Button> chips = new List<Button>();
            for (int index = 0; index < _choices.Count; index++)
            {
                DocsChipChoice choice = _choices[index];
                Button chip = new Button();
                chip.text = choice.Label;
                chip.AddToClassList("docs-status-demo-button");
                chip.AddToClassList(ChipClass);
                chip.clicked += () => Select(chips, chip, panel, choice);
                chips.Add(chip);
                chipRow.Add(chip);
            }
            if (_choices.Count > 0)
            {
                int first = _firstSelected >= 0 && _firstSelected < _choices.Count ? _firstSelected : 0;
                Select(chips, chips[first], panel, _choices[first]);
            }
            return root;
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
