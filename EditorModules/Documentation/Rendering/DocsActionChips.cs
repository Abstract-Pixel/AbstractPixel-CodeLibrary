using System;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Draws an action directive as a chip. A chip that selects a script gets "Open script in IDE" beside it, and a
    /// chip that opens a window or settings page gets a small muted line saying where it opens.
    /// </summary>
    public static class DocsActionChips
    {
        /// <param name="_directive">The directive; it is kept as the element's userData for tests and probes.</param>
        /// <param name="_icon">The glyph on the chip.</param>
        /// <param name="_tooltip">What the chip does.</param>
        /// <param name="_run">Called on a click.</param>
        /// <param name="_place">Where the chip opens, shown beside it ("Preferences › Abstract Pixel › Scenes"), or null.</param>
        public static VisualElement Create(DocsDirective _directive, string _icon, string _tooltip, Action _run, string _place)
        {
            string kind = _directive.Argument(0);
            Button chip = DocsChip.Create(_icon, DocsActions.LabelOf(_directive), _tooltip, _run);
            chip.userData = _directive;
            chip.AddToClassList("docs-action");
            bool selectsAScript = kind == "select" && _directive.Argument(1).EndsWith(".cs", StringComparison.OrdinalIgnoreCase);
            if (selectsAScript)
            {
                return WithOpenScriptChip(chip, _directive);
            }
            if (_place != null)
            {
                return WithPlace(chip, _directive, _place);
            }
            return chip;
        }

        // The button, and beside it a small muted path saying where it opens.
        private static VisualElement WithPlace(Button _chip, DocsDirective _directive, string _place)
        {
            VisualElement row = new VisualElement();
            row.userData = _directive;
            row.AddToClassList("docs-action");
            row.AddToClassList("docs-action-row");
            _chip.RemoveFromClassList("docs-action");
            _chip.tooltip = "Opens " + _place.Replace(" › ", " > ");
            row.Add(_chip);
            Label place = new Label(_place);
            place.AddToClassList("docs-action-place");
            place.tooltip = _chip.tooltip;
            row.Add(place);
            return row;
        }

        // "Select the script" on a type page gets "Open script in IDE" beside it, in the same chip style.
        private static VisualElement WithOpenScriptChip(Button _selectChip, DocsDirective _directive)
        {
            string scriptPath = _directive.Argument(1);
            VisualElement row = new VisualElement();
            row.userData = _directive;
            row.AddToClassList("docs-action");
            row.AddToClassList("docs-action-row");
            _selectChip.RemoveFromClassList("docs-action");
            row.Add(_selectChip);

            Button openChip = DocsChip.Create(DocsIcons.GlyphOpen, "Open script in IDE", "Opens " + System.IO.Path.GetFileName(scriptPath) + " in your code editor", () => DocsActions.OpenScript(scriptPath));
            // A missing script leaves the button greyed out, so a click never fails.
            bool scriptExists = DocsActions.ScriptAt(scriptPath) != null;
            openChip.SetEnabled(scriptExists);
            row.Add(openChip);
            return row;
        }
    }
}
