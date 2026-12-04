using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The joined box of a Setting row and the header line above the rows share these columns.</summary>
    internal static class SettingColumns
    {
        internal static VisualElement Body(string name, string kind, string defaultValue, string needs)
        {
            VisualElement body = Columns("settings-row-body", new[] { name, kind, defaultValue, needs });
            Button more = new Button();
            more.text = "⋯";
            more.tooltip = "Copy or reset this Setting: comes in a later ticket.";
            more.SetEnabled(false);
            more.AddToClassList("settings-col-more");
            body.Add(more);
            return body;
        }

        internal static VisualElement HeaderLine()
        {
            VisualElement line = PageParts.Row("settings-head");
            line.Add(Spacer("settings-col-toggle"));
            line.Add(Spacer("settings-arrow"));
            line.Add(Spacer("settings-head-handle"));
            Label number = new Label("#");
            number.AddToClassList("settings-head-number");
            line.Add(number);
            VisualElement body = Columns("settings-head-body", new[] { "Setting", "Kind", "Default", "Needs in a scene" });
            body.Add(Spacer("settings-col-more"));
            line.Add(body);
            return line;
        }

        // Cells in column order: name, kind, Default, needs in a scene.
        private static VisualElement Columns(string className, string[] cells)
        {
            VisualElement body = PageParts.Row(className);
            body.Add(Column(cells[0], "settings-col-name", false));
            body.Add(Column(cells[1], "settings-col-kind", true));
            body.Add(Column(cells[2], "settings-col-default", true));
            body.Add(Column(cells[3], "settings-col-needs", true));
            return body;
        }

        private static Label Column(string text, string className, bool hasSeparator)
        {
            Label column = new Label(text);
            column.tooltip = text;
            column.AddToClassList("settings-col");
            column.AddToClassList(className);
            column.EnableInClassList("settings-separated", hasSeparator);
            return column;
        }

        private static VisualElement Spacer(string className)
        {
            VisualElement spacer = new VisualElement();
            spacer.AddToClassList(className);
            return spacer;
        }
    }
}
