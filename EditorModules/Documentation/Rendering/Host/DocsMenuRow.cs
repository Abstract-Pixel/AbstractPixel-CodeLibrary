using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The row for a step that names a Unity menu item: the menu path as a breadcrumb on the left and a button on the
    /// right that opens it. Written as: action menu "Tools/Some Tool/Set Up" "Set Up".
    /// </summary>
    public static class DocsMenuRow
    {
        public static VisualElement Create(DocsDirective _directive, string _logPrefix)
        {
            string menuPath = _directive.Argument(1);
            string label = DocsActions.LabelOf(_directive);

            VisualElement row = new VisualElement();
            row.userData = _directive;
            row.AddToClassList("docs-action");
            row.AddToClassList("docs-menu-row");

            Label path = new Label(menuPath.Replace("/", "  ›  "));
            path.AddToClassList("docs-menu-path");
            path.tooltip = menuPath.Replace("/", " > ");
            row.Add(path);

            Button button = DocsChip.Create(DocsIcons.GlyphSelect, label, "Opens " + menuPath.Replace("/", " > "), () => Open(menuPath, _logPrefix));
            button.AddToClassList("docs-menu-button");
            row.Add(button);
            return row;
        }

        /// <summary>Runs the menu item. A missing item says so in the Console instead of failing quietly.</summary>
        public static void Open(string _menuPath, string _logPrefix)
        {
            bool found = EditorApplication.ExecuteMenuItem(_menuPath);
            if (!found)
            {
                Debug.LogWarning(_logPrefix + " The menu item '" + _menuPath + "' was not found. Check that the module is installed, then look in the Tools menu.");
            }
        }
    }
}
