using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>A warning on a Setup page: a yellow circle with "!" on the left, the text on the right, and the yellow edge.</summary>
    internal static class OnboardingWarningRow
    {
        /// <summary>A warning with one text. Use the other overload to fill the right side yourself.</summary>
        internal static VisualElement Create(string _text)
        {
            VisualElement body;
            VisualElement row = Create(out body);
            Label label = new Label(_text);
            label.AddToClassList("gm-note-text");
            body.Add(label);
            return row;
        }

        internal static VisualElement Create(out VisualElement _body)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("gm-warning-row");
            Label icon = new Label("!");
            icon.AddToClassList("gm-warning-icon");
            row.Add(icon);
            _body = new VisualElement();
            _body.AddToClassList("gm-warning-body");
            row.Add(_body);
            return row;
        }
    }
}
