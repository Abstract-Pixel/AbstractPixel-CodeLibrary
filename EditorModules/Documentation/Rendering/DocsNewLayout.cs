using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Fact rows: a bullet list whose every item starts with "**Label:**" becomes label and value columns, one row
    /// each, with a divider between rows. (New layout only.)
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class DocsFactRows
    {
        private static readonly Regex LabelPattern = new Regex(@"^\*\*([^*]+?):\*\*\s*(.*)$");

        public static bool Applies(DocsBlock _block)
        {
            if (_block.Ordered || _block.Items.Count < 2)
            {
                return false;
            }
            foreach (DocsListItem item in _block.Items)
            {
                if (!LabelPattern.IsMatch(item.Text ?? ""))
                {
                    return false;
                }
            }
            return true;
        }

        public static void Split(string _text, out string _label, out string _value)
        {
            Match match = LabelPattern.Match(_text ?? "");
            _label = match.Success ? match.Groups[1].Value : "";
            _value = match.Success ? match.Groups[2].Value : _text;
        }

        public static VisualElement Create(DocsBlock _block, DocsRenderContext _context)
        {
            VisualElement rows = new VisualElement();
            rows.AddToClassList("docs-facts");
            foreach (DocsListItem item in _block.Items)
            {
                string label;
                string value;
                Split(item.Text, out label, out value);
                VisualElement row = Row(label, value, _context);
                row.EnableInClassList("docs-facts-alt", rows.childCount % 2 == 1);
                rows.Add(row);
            }
            if (rows.childCount > 0)
            {
                rows[rows.childCount - 1].AddToClassList("docs-facts-last");
            }
            return rows;
        }

        public static VisualElement Row(string _label, string _valueMarkdown, DocsRenderContext _context)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("docs-facts-row");
            Label label = new Label(_label);
            label.AddToClassList("docs-facts-label");
            row.Add(label);
            row.Add(DocsText.Create(_valueMarkdown, "docs-facts-value", _context));
            return row;
        }
    }
}
