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
                ScrollRectReveal.ScrollToShow(scrollRect, FindRowOf(selected.transform));
            }
        }

        /// <summary>
        /// The list row that holds the selected control. A row's label and frame can reach past its control (a
        /// dropdown box inside a taller row), so showing only the control left half the row under the edge.
        /// A row is a direct child of the content, or a child of a vertical list inside it.
        /// </summary>
        private Transform FindRowOf(Transform _selected)
        {
            Transform candidate = _selected;
            while (candidate.parent != null && candidate.parent != scrollRect.content)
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
