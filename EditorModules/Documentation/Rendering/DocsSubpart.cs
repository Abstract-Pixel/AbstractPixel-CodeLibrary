using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A small labeled divider inside one section ("#### Fields"). A section that explains several related kinds of
    /// thing uses one per kind, so code blocks never follow each other without a label. It is not collapsible and not
    /// listed in "On this page".
    /// </summary>
    public static class DocsSubpart
    {
        public static VisualElement Create(string _text)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("docs-subpart");
            Label label = new Label(_text);
            label.AddToClassList("docs-subpart-label");
            label.selection.isSelectable = true;
            row.Add(label);
            return row;
        }
    }
}
