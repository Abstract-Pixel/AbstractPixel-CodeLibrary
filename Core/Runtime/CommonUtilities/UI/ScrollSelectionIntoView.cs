using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.Core
{
    /// <summary>
    /// Put it next to a ScrollRect. Whenever the selection moves to something inside the ScrollRect's content (a
    /// controller or keyboard moving down a list), scrolls just enough to show it. Works for rows added at run time,
    /// because it watches the Event System instead of each row.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScrollRect))]
    public sealed class ScrollSelectionIntoView : MonoBehaviour
    {
        private ScrollRect scrollRect;
        private GameObject lastSelected;

        private void Awake()
        {
            scrollRect = GetComponent<ScrollRect>();
        }

        private void LateUpdate()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return;
            }

            GameObject selected = eventSystem.currentSelectedGameObject;
            if (selected == lastSelected)
            {
                return;
            }

            lastSelected = selected;
            bool selectedInsideContent = selected != null && scrollRect.content != null && selected.transform.IsChildOf(scrollRect.content);
            if (selectedInsideContent)
            {
                ScrollRectReveal.ScrollToShowSelection(scrollRect, selected.transform);
            }
        }
    }
}
