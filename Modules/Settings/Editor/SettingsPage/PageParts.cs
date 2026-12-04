using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Small building blocks every card on the Settings Page uses, styled by game management's page sheet.</summary>
    internal static class PageParts
    {
        internal static VisualElement Section(string title, string helpText, out VisualElement card)
        {
            VisualElement section = new VisualElement();
            VisualElement header = Row("gm-section-header");
            Label label = new Label(title);
            label.AddToClassList("gm-section-title");
            label.AddToClassList("settings-accent-title");
            header.Add(label);
            header.Add(HelpButton(helpText));
            section.Add(header);
            card = new VisualElement();
            card.AddToClassList("gm-card");
            section.Add(card);
            return section;
        }

        internal static Button HelpButton(string helpText)
        {
            Button button = new Button();
            button.text = "?";
            button.tooltip = helpText;
            button.AddToClassList("gm-help-button");
            return button;
        }

        internal static VisualElement StatusLine(bool isFine, string text)
        {
            VisualElement line = Row("settings-status-line");
            VisualElement dot = new VisualElement();
            dot.AddToClassList("settings-dot");
            dot.AddToClassList(isFine ? "settings-dot-fine" : "settings-dot-look");
            line.Add(dot);
            line.Add(new Label(text));
            return line;
        }

        internal static Label Hint(string text)
        {
            Label hint = new Label(text);
            hint.AddToClassList("gm-hint");
            return hint;
        }

        internal static Button LeftButton(string text, System.Action clicked)
        {
            Button button = new Button(clicked);
            button.text = text;
            button.AddToClassList("gm-left-button");
            return button;
        }

        // Wired by a later ticket: shown so the developer sees what is coming, greyed so nobody clicks into nothing.
        internal static Button LaterButton(string text)
        {
            Button button = LeftButton(text, null);
            button.SetEnabled(false);
            button.tooltip = "Comes in a later ticket.";
            return button;
        }

        internal static VisualElement ButtonLine()
        {
            VisualElement buttons = new VisualElement();
            buttons.AddToClassList("settings-buttons");
            return buttons;
        }

        internal static VisualElement Row(string className)
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.AddToClassList(className);
            return row;
        }
    }
}
