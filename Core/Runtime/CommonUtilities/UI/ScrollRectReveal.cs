using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Core
{
    /// <summary>
    /// Scrolls a ScrollRect just enough to show one item inside its content. Shared by AutoSpatialNavigation and the
    /// components that follow the selection, so the math lives in one place.
    /// </summary>
    internal static class ScrollRectReveal
    {
        /// <summary>Shows the list Row that holds the selected control (see FindRowOf).</summary>
        internal static void ScrollToShowSelection(ScrollRect _scrollRect, Transform _selected)
        {
            ScrollToShow(_scrollRect, FindRowOf(_scrollRect, _selected));
        }

        /// <summary>Moves the content vertically by the amount the item sticks out of the viewport, if any.</summary>
        internal static void ScrollToShow(ScrollRect _scrollRect, Transform _item)
        {
            // Rows built or switched on this frame are not laid out yet; lay them out first so their rects are final.
            Canvas.ForceUpdateCanvases();

            RectTransform viewport = _scrollRect.viewport != null ? _scrollRect.viewport : (RectTransform)_scrollRect.transform;
            Bounds itemInViewport = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, _item);
            Rect viewportRect = viewport.rect;

            float contentShift = VerticalShift(itemInViewport.min.y, itemInViewport.max.y, viewportRect.yMin, viewportRect.yMax);
            if (Mathf.Approximately(contentShift, 0f))
            {
                return;
            }

            _scrollRect.StopMovement();
            RectTransform content = _scrollRect.content;
            content.anchoredPosition += new Vector2(0f, contentShift);
        }

        /// <summary>
        /// How far the content must move up (positive) or down (negative) to show an item. An item taller than the
        /// view shows its top, where a Row's label is.
        /// </summary>
        internal static float VerticalShift(float _itemBottom, float _itemTop, float _viewBottom, float _viewTop)
        {
            float overflowAbove = _itemTop - _viewTop;
            if (overflowAbove > 0f)
            {
                return -overflowAbove;
            }

            float overflowBelow = _viewBottom - _itemBottom;
            if (overflowBelow > 0f)
            {
                return overflowBelow;
            }

            return 0f;
        }

        /// <summary>
        /// The list Row that holds the selected control. A Row's label and frame can reach past its control (a
        /// dropdown box inside a taller Row), so showing only the control left half the Row under the edge.
        /// A Row is a direct child of the content, or a child of a vertical list inside it.
        /// </summary>
        private static Transform FindRowOf(ScrollRect _scrollRect, Transform _selected)
        {
            Transform candidate = _selected;
            while (candidate.parent != null && candidate.parent != _scrollRect.content)
            {
                bool parentIsVerticalList = candidate.parent.GetComponent<VerticalLayoutGroup>() != null;
                if (parentIsVerticalList)
                {
                    return candidate;
                }

                candidate = candidate.parent;
            }

            return candidate;
        }
    }
}
