using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Core.Editor.UI
{
    /// <summary>
    /// The title bar every module page can share: an accent edge on the left, a soft accent tint, the module's icon and
    /// its title. Settings pages and onboarding use it, so a module looks the same everywhere.
    /// </summary>
    public static class ModuleHeader
    {
        /// <param name="_title">The page title.</param>
        /// <param name="_accent">The module's colour.</param>
        /// <param name="_icon">The module's icon, or null for a title only.</param>
        public static VisualElement Build(string _title, Color _accent, VisualElement _icon)
        {
            VisualElement header = EditorUI.Row();
            header.name = "module-header";
            header.style.backgroundColor = new Color(_accent.r, _accent.g, _accent.b, 0.16f);
            header.style.borderLeftWidth = 4;
            header.style.borderLeftColor = _accent;
            header.style.paddingLeft = 8;
            header.style.paddingRight = 8;
            header.style.paddingTop = 6;
            header.style.paddingBottom = 6;
            header.style.borderTopRightRadius = 4;
            header.style.borderBottomRightRadius = 4;

            if (_icon != null)
            {
                _icon.style.marginRight = 8;
                header.Add(_icon);
            }

            Label title = new Label(_title);
            title.style.fontSize = 16;
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.flexGrow = 1;
            title.style.flexShrink = 1;
            title.style.overflow = Overflow.Hidden;
            title.style.textOverflow = TextOverflow.Ellipsis;
            title.style.whiteSpace = WhiteSpace.NoWrap;
            header.Add(title);
            return header;
        }
    }
}
