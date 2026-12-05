using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.Core.UI
{
    /// <summary>
    /// Remembers which button of a menu was selected when the menu was covered by another one (Settings over Pause), and
    /// selects it again when the menu shows, so Back lands where the player left. Used once: a later open starts fresh.
    /// </summary>
    [Serializable]
    public class SelectionMemory
    {
        private Selectable remembered;

        /// <summary>Remembers with the current Event System. Callers without a UI reference use this one.</summary>
        public void RememberSelection(GameObject _menu)
        {
            Remember(EventSystem.current, _menu);
        }

        /// <summary>Restores with the current Event System.</summary>
        public void RestoreSelection()
        {
            Restore(EventSystem.current);
        }

        /// <summary>Remembers the selected button if it is inside <paramref name="_menu"/>; otherwise forgets.</summary>
        public void Remember(EventSystem _eventSystem, GameObject _menu)
        {
            remembered = null;
            if (_eventSystem == null || _menu == null)
            {
                return;
            }
            GameObject selected = _eventSystem.currentSelectedGameObject;
            if (selected != null && selected.transform.IsChildOf(_menu.transform))
            {
                remembered = selected.GetComponent<Selectable>();
            }
        }

        /// <summary>Selects the remembered button if it can still be used, then forgets it.</summary>
        public void Restore(EventSystem _eventSystem)
        {
            Selectable target = remembered;
            remembered = null;
            if (_eventSystem == null || target == null)
            {
                return;
            }
            if (target.gameObject.activeInHierarchy && target.IsInteractable())
            {
                _eventSystem.SetSelectedGameObject(target.gameObject);
            }
        }
    }
}
