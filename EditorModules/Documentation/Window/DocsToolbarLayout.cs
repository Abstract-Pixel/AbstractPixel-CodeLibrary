namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>The one rule for when the docs toolbar swaps its words for icons.</summary>
    public static class DocsToolbarLayout
    {
        /// <summary>Under this window width the toolbar shows icons only.</summary>
        public const float CollapseBelowWidth = 560f;

        /// <summary>True when a window this wide needs the icon-only toolbar. A width of 0 means "not measured yet".</summary>
        public static bool IsCollapsed(float _windowWidth)
        {
            return _windowWidth > 0f && _windowWidth < CollapseBelowWidth;
        }
    }
}
