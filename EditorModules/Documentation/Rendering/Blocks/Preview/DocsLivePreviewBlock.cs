using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A live preview: one chip per choice and one switch. The panel shows what the module says the choice produces
    /// right now, its size and why. The module gives the labels and a function; the engine draws and redraws.
    /// </summary>
    public static class DocsLivePreviewBlock
    {
        public const string SwitchClass = "docs-preview-switch";

        /// <param name="_choiceLabels">One chip each.</param>
        /// <param name="_switchLabel">The switch's text.</param>
        /// <param name="_build">Gets the chosen label and the switch state; returns what to show.</param>
        public static VisualElement Create(IList<string> _choiceLabels, string _switchLabel, Func<string, bool, DocsLivePreview> _build)
        {
            bool switchIsOn = false;
            List<DocsChipChoice> choices = new List<DocsChipChoice>();
            foreach (string label in _choiceLabels)
            {
                string picked = label;
                choices.Add(new DocsChipChoice(label, _panel => Fill(_panel, picked, _switchLabel, _build, () => switchIsOn, _on => switchIsOn = _on)));
            }
            VisualElement block = DocsChipPanel.Create(choices);
            block.AddToClassList("docs-preview");
            return block;
        }

        private static void Fill(VisualElement _panel, string _choice, string _switchLabel, Func<string, bool, DocsLivePreview> _build, Func<bool> _isOn, Action<bool> _setOn)
        {
            Toggle toggle = new Toggle(_switchLabel);
            toggle.AddToClassList(SwitchClass);
            toggle.SetValueWithoutNotify(_isOn());
            _panel.Add(toggle);

            VisualElement result = new VisualElement();
            _panel.Add(result);
            Action redraw = () => Draw(result, _build(_choice, _isOn()));
            toggle.RegisterValueChangedCallback(_change =>
            {
                _setOn(_change.newValue);
                redraw();
            });
            redraw();
        }

        private static void Draw(VisualElement _result, DocsLivePreview _preview)
        {
            _result.Clear();
            Label sample = new Label(_preview.SampleText);
            sample.AddToClassList("docs-tryit-file");
            _result.Add(sample);
            Label size = new Label(_preview.SizeText);
            size.AddToClassList("docs-preview-size");
            _result.Add(size);
            Label reason = new Label(_preview.ReasonText);
            reason.AddToClassList("docs-text");
            _result.Add(reason);
        }
    }
}
