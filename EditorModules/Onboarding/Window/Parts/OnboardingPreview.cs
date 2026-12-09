using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// Builds the "What this step changes" box in the steps rail: plain lines, a folder on one line and files as a list with
    /// icons. Every module uses it, so the box reads the same in every setup window.
    /// </summary>
    public static class OnboardingPreview
    {
        public static void Text(VisualElement _preview, string _text)
        {
            Label line = new Label(_text);
            line.AddToClassList("ob-preview-text");
            _preview.Add(line);
        }

        /// <summary>
        /// A folder or file path, never cut: each part is its own piece with its "/" kept, so the path wraps between parts when the
        /// panel is narrow. Folders are dim and the last part (the file name) is bright. The tooltip has the whole path.
        /// </summary>
        public static void Folder(VisualElement _preview, string _path)
        {
            VisualElement line = new VisualElement();
            line.tooltip = _path;
            line.AddToClassList("ob-preview-path");
            string[] parts = SplitKeepingSlashes(_path);
            for (int index = 0; index < parts.Length; index++)
            {
                Label part = new Label(parts[index]);
                part.AddToClassList(index == parts.Length - 1 ? "ob-preview-path__last" : "ob-preview-path__folder");
                line.Add(part);
            }
            _preview.Add(line);
        }

        /// <summary>The same path in a dark box, for a path on a page that the developer may want to find (use with a Select button).</summary>
        public static void PathChip(VisualElement _host, string _path)
        {
            Folder(_host, _path);
            _host[_host.childCount - 1].AddToClassList("ob-path-chip");
        }

        /// <summary>"Assets/Settings/Menu.prefab" becomes "Assets/", "Settings/", "Menu.prefab". Every piece keeps its slash.</summary>
        public static string[] SplitKeepingSlashes(string _path)
        {
            System.Collections.Generic.List<string> parts = new System.Collections.Generic.List<string>();
            int start = 0;
            for (int index = 0; index < _path.Length; index++)
            {
                if (_path[index] == '/')
                {
                    parts.Add(_path.Substring(start, index - start + 1));
                    start = index + 1;
                }
            }
            if (start < _path.Length)
            {
                parts.Add(_path.Substring(start));
            }
            return parts.ToArray();
        }

        /// <summary>One file or class name with an icon for its kind.</summary>
        public static void File(VisualElement _preview, string _name)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("ob-preview-file");

            Image icon = new Image();
            icon.AddToClassList("ob-preview-file__icon");
            icon.image = IconFor(_name);
            row.Add(icon);

            Label name = new Label(_name);
            name.tooltip = _name;
            name.AddToClassList("ob-preview-file__name");
            row.Add(name);
            _preview.Add(row);
        }

        public static void Files(VisualElement _preview, params string[] _names)
        {
            foreach (string name in _names)
            {
                File(_preview, name);
            }
        }

        private static Texture IconFor(string _name)
        {
            string extension = Path.GetExtension(_name.TrimEnd('/'));
            string iconName = "DefaultAsset Icon";
            if (_name.EndsWith("/"))
            {
                iconName = "Folder Icon";
            }
            else if (extension.Length == 0)
            {
                // A name with no extension is a class name.
                iconName = "cs Script Icon";
            }
            else if (extension == ".prefab")
            {
                iconName = "Prefab Icon";
            }
            else if (extension == ".cs")
            {
                iconName = "cs Script Icon";
            }
            else if (extension == ".asset")
            {
                iconName = "ScriptableObject Icon";
            }
            return EditorGUIUtility.IconContent(iconName).image;
        }
    }
}
