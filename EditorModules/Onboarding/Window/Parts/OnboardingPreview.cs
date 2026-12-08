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
        // A zero-width space after each slash lets a long folder wrap at a slash, so it stays one line of text.
        private const string BREAK_AFTER_SLASH = "/​";

        public static void Text(VisualElement _preview, string _text)
        {
            Label line = new Label(_text);
            line.AddToClassList("ob-preview-text");
            _preview.Add(line);
        }

        /// <summary>The folder as one line, for example "Assets/Settings/".</summary>
        public static void Folder(VisualElement _preview, string _path)
        {
            Label line = new Label(_path.Replace("/", BREAK_AFTER_SLASH));
            line.tooltip = _path;
            line.AddToClassList("ob-preview-folder");
            _preview.Add(line);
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
