using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Tints a page header or a section heading with the module's accent colour: a soft background and a solid edge on
    /// the left. A module without an accent colour keeps the plain look.
    /// </summary>
    public static class DocsTint
    {
        public const float PageHeaderStrength = 0.30f;
        public const float SectionHeadingStrength = 0.20f;
        private const float EdgeWidth = 4f;

        /// <param name="_strength">How much of the accent shows in the background, 0 to 1.</param>
        public static void Apply(VisualElement _element, DocsModuleSettings _settings, float _strength)
        {
            if (!_settings.Accent.HasValue)
            {
                return;
            }
            Color accent = _settings.Accent.Value;
            _element.style.backgroundColor = new Color(accent.r, accent.g, accent.b, _strength);
            _element.style.borderLeftWidth = EdgeWidth;
            _element.style.borderLeftColor = accent;
        }
    }
}
