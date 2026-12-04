using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Core
{
    /// <summary>
    /// Scrolls a ScrollRect just enough to show one item inside its content. Shared by the components that follow
    /// the selection, so the math lives in one place.
    /// </summary>
    internal static class ScrollRectReveal
    {
        /// <summary>Moves the content vertically by the amount the item sticks out of the viewport, if any.</summary>
        internal static void ScrollToShow(ScrollRect _scrollRect, Transform _item)
        {
            // Rows built or switched on this frame are not laid out yet; lay them out first so their rects are final.
            Canvas.ForceUpdateCanvases();

            RectTransform viewport = _scrollRect.viewport != null ? _scrollRect.viewport : (RectTransform)_scrollRect.transform;
            Bounds itemInViewport = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, _item);
            Rect viewportRect = viewport.rect;

            float overflowAbove = itemInViewport.max.y - viewportRect.yMax;
            float overflowBelow = viewportRect.yMin - itemInViewport.min.y;

            float contentShift = 0f;
            if (overflowAbove > 0f)
            {
                contentShift = -overflowAbove;
            }
            else if (overflowBelow > 0f)
            {
                contentShift = overflowBelow;
            }

            if (Mathf.Approximately(contentShift, 0f))
            {
                return;
            }

            _scrollRect.StopMovement();
            RectTransform content = _scrollRect.content;
            content.anchoredPosition += new Vector2(0f, contentShift);
        }
    }
}
