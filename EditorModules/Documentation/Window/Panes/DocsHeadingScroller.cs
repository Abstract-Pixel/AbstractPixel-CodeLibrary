using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>Scrolls a page to one of its headings and flashes the heading's row.</summary>
    public static class DocsHeadingScroller
    {
        private const long FlashMilliseconds = 1000;

        /// <summary>Returns false when the page has no such heading.</summary>
        public static bool ScrollTo(DocsRenderContext _context, ScrollView _pageScroll, string _anchor)
        {
            VisualElement row;
            if (_context == null || !_context.HeadingRows.TryGetValue(_anchor, out row))
            {
                return false;
            }
            // A heading inside closed parts opens them first, so the link lands on something you can see.
            for (VisualElement parent = row; parent != null; parent = parent.parent)
            {
                DocsSectionFold.OpenIfSection(parent);
                Foldout fold = parent as Foldout;
                if (fold != null)
                {
                    fold.value = true;
                }
                // A member row sits in a member list that starts closed.
                if (parent.ClassListContains("docs-member-table"))
                {
                    DocsMemberTables.SetOpen(parent, true);
                }
            }
            row.AddToClassList("docs-flash");
            _pageScroll.schedule.Execute(() => ScrollToIfStillShown(_pageScroll, row)).StartingIn(30);
            row.schedule.Execute(() => row.RemoveFromClassList("docs-flash")).StartingIn(FlashMilliseconds);
            return true;
        }

        // The page may have changed in the 30 ms before the scroll runs; a row from the old page is skipped.
        private static void ScrollToIfStillShown(ScrollView _pageScroll, VisualElement _row)
        {
            bool isOnThePage = _pageScroll.contentContainer.Contains(_row);
            if (!isOnThePage)
            {
                return;
            }
            _pageScroll.ScrollTo(_row);
        }
    }
}
