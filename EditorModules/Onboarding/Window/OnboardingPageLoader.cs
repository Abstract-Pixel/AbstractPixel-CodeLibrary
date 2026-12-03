using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>Loads a page's UXML and fills in the Abstract Pixel logo and the module's pill.</summary>
    public static class OnboardingPageLoader
    {
        internal static void Load(VisualElement _root, string _pageFolder, string _template, string _moduleName, bool _largeHeader, VisualElement _pillIcon, Color? _pillAccent)
        {
            VisualTreeAsset tree = LoadTemplate(_pageFolder, _template);
            if (tree == null)
            {
                _root.Add(new Label("The setup page '" + _template + "' is missing from " + _pageFolder + ". Reimport the library."));
                return;
            }
            tree.CloneTree(_root);
            Image logo = _root.Q<Image>("logo");
            if (logo != null)
            {
                logo.image = Resources.Load<Texture2D>("AbstractPixelLogo");
            }
            VisualElement pillHost = _root.Q<VisualElement>("pillHost");
            if (pillHost != null)
            {
                pillHost.Add(SystemPill.Create(_moduleName, _largeHeader, _pillIcon, _pillAccent));
            }
        }

        /// <summary>A page template, or a small piece of a page (a card) to clone as many times as needed.</summary>
        public static VisualTreeAsset LoadTemplate(string _pageFolder, string _template)
        {
            return AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(_pageFolder + _template + ".uxml");
        }
    }
}
