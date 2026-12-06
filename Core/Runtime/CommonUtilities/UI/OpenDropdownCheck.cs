using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AbstractPixel.Core
{
    /// <summary>
    /// Tells whether the player is inside an open dropdown list. The Cancel press that closes a list must not
    /// also count as a Back press that leaves the menu, so Back code asks this first.
    /// </summary>
    public static class OpenDropdownCheck
    {
        /// <summary>True while the selected object belongs to a dropdown whose list is open.</summary>
        public static bool IsListOpen()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            GameObject selection = eventSystem.currentSelectedGameObject;
            if (selection == null)
            {
                return false;
            }

            // The open list is a child of its dropdown, so its options (the selection) sit under it.
            TMP_Dropdown textMeshProDropdown = selection.GetComponentInParent<TMP_Dropdown>();
            return textMeshProDropdown != null && textMeshProDropdown.IsExpanded;
        }
    }
}
