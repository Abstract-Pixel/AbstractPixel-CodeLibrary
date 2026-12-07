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

        /// <summary>The search box's width before the history row is dragged: it never gets smaller than this.</summary>
        public const float MinSearchWidth = 180f;

        /// <summary>The search box takes this share of the history row, so both grow and shrink with the one handle.</summary>
        public const float SearchShareOfHistory = 0.5f;

        /// <summary>How wide the search box is when the history row is this wide.</summary>
        public static float SearchWidth(float _historyWidth)
        {
            return System.Math.Max(MinSearchWidth, _historyWidth * SearchShareOfHistory);
        }
    }
}
