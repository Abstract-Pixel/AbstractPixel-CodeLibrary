using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// The scene system's colour, a light red-orange, so the settings page, the setup window and the docs all show the
    /// same one. The light Editor theme gets a darker shade, because the light one is too faint as text on a pale grey.
    /// </summary>
    public static class SceneSystemBranding
    {
        private static readonly Color DARK_THEME_ACCENT = new Color32(0xF0, 0x70, 0x5A, 0xFF);
        private static readonly Color LIGHT_THEME_ACCENT = new Color32(0xC4, 0x44, 0x2E, 0xFF);

        public static Color Accent
        {
            get { return EditorGUIUtility.isProSkin ? DARK_THEME_ACCENT : LIGHT_THEME_ACCENT; }
        }
    }
}
