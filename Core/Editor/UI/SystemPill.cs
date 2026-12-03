using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Core.Editor.UI
{
    /// <summary>
    /// The rounded blue "system" label under the logo of a setup window (Game Management, Scene System), with a small gear.
    /// One look for every system, so a developer sees at once which setup they are in.
    /// </summary>
    public static class SystemPill
    {
        private static readonly Color Fill = new Color(64f / 255f, 140f / 255f, 212f / 255f, 0.16f);
        private static readonly Color Outline = new Color(100f / 255f, 170f / 255f, 230f / 255f, 0.65f);
        private static readonly Color Text = new Color(165f / 255f, 205f / 255f, 245f / 255f, 1f);

        /// <summary>The pill, centred in its parent. Large is for a welcome page.</summary>
        public static VisualElement Create(string _systemName, bool _large)
        {
            return Create(_systemName, _large, null, null);
        }

        /// <summary>The pill with the module's own icon instead of the gear. Pass null for the gear.</summary>
        public static VisualElement Create(string _systemName, bool _large, VisualElement _icon, Color? _accent)
        {
            Color fill = Fill;
            Color outline = Outline;
            Color text = Text;
            if (_accent.HasValue)
            {
                fill = new Color(_accent.Value.r, _accent.Value.g, _accent.Value.b, 0.16f);
                outline = new Color(_accent.Value.r, _accent.Value.g, _accent.Value.b, 0.75f);
                text = Color.Lerp(_accent.Value, Color.white, 0.35f);
            }
            VisualElement pill = new VisualElement();
            pill.name = "systemPill";
            pill.style.flexDirection = FlexDirection.Row;
            pill.style.alignItems = Align.Center;
            pill.style.alignSelf = Align.Center;
            pill.style.flexShrink = 0;
            pill.style.paddingTop = _large ? 5 : 3;
            pill.style.paddingBottom = _large ? 5 : 3;
            pill.style.paddingLeft = _large ? 14 : 8;
            pill.style.paddingRight = _large ? 20 : 12;
            pill.style.backgroundColor = fill;
            EditorUI.SetRadius(pill, _large ? 16 : 11);
            EditorUI.SetBorder(pill, outline, 1);

            VisualElement icon = _icon;
            if (icon == null)
            {
                Image gear = new Image();
                gear.image = SystemPillIcon.Get();
                gear.scaleMode = ScaleMode.ScaleToFit;
                gear.tintColor = text;
                icon = gear;
            }
            icon.style.width = _large ? 18 : 13;
            icon.style.height = _large ? 18 : 13;
            icon.style.marginRight = _large ? 8 : 5;
            pill.Add(icon);

            Label label = new Label(_systemName);
            label.style.color = text;
            label.style.fontSize = _large ? 16 : 10;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            pill.Add(label);
            return pill;
        }
    }
}
