using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.Core
{
    /// <summary>
    /// When this element is selected with a controller or keyboard, scrolls the ScrollRect above it just enough to show
    /// it. Put it on a TMP_Dropdown's template Item: every option is cloned from the item, so the open list follows the
    /// selection and its scrollbar moves with it. Mouse selections are ignored; the mouse scrolls the list itself.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ScrollIntoViewOnSelect : MonoBehaviour, ISelectHandler
    {
        public void OnSelect(BaseEventData _eventData)
        {
            bool selectedByPointer = _eventData is PointerEventData;
            if (selectedByPointer)
            {
                return;
            }

            ScrollRect scrollRect = GetComponentInParent<ScrollRect>();
            if (scrollRect == null || scrollRect.content == null)
            {
                return;
            }

            ScrollRectReveal.ScrollToShow(scrollRect, transform);
        }
    }
}
