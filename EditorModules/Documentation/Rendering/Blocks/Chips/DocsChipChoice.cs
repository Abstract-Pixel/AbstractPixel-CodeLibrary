using System;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>One chip of a <see cref="DocsChipPanel"/>: its label, and what fills the panel when it is picked.</summary>
    public sealed class DocsChipChoice
    {
        public string Label { get; }

        /// <summary>Called each time the chip is picked. It adds the chip's content to the empty panel it is given.</summary>
        public Action<VisualElement> FillPanel { get; }

        public DocsChipChoice(string _label, Action<VisualElement> _fillPanel)
        {
            Label = _label;
            FillPanel = _fillPanel;
        }
    }
}
