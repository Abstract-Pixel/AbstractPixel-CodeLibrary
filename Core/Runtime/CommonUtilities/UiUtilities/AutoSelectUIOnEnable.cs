using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AbstractPixel.Core
{
    /// <summary>
    /// Selects a button when its screen opens for a gamepad or keyboard player, and again when the player switches to one.
    /// A mouse player gets no selection, so no button shows a highlight they did not ask for.
    /// </summary>
    public class AutoSelectUIOnEnable : MonoBehaviour
    {
        [SerializeField] private Selectable selectableToSelect;
        [Tooltip("If true, selection waits (realtime) until the selectable is interactable and active, e.g. after an entrance animation.")]
        [SerializeField] private bool waitUntilInteractable = false;

        private Coroutine waitForInteractableCoroutine = null;
        private WaitForEndOfFrame endOfFrameWait = null;

        private void OnEnable()
        {
            if (waitUntilInteractable)
            {
                waitForInteractableCoroutine = StartCoroutine(SelectWhenInteractable());
            }
            else
            {
                ApplySelectionForCurrentDevice();
            }

            InputDeviceTracker.OnCurrentInputDeviceChanged += SelectOnDeviceChanged;
        }

        private void OnDisable()
        {
            InputDeviceTracker.OnCurrentInputDeviceChanged -= SelectOnDeviceChanged;
            if (waitForInteractableCoroutine != null)
            {
                StopCoroutine(waitForInteractableCoroutine);
                waitForInteractableCoroutine = null;
            }
        }

        private void ApplySelectionForCurrentDevice()
        {
            if (InputDeviceTracker.IsMenuNavigationDevice())
            {
                // A tab button the player just moved to keeps the selection while its panel opens behind it.
                if (HasUsableSelection())
                {
                    return;
                }
                EventSystem.current?.SetSelectedGameObject(selectableToSelect?.gameObject);
            }
            else
            {
                EventSystem.current?.SetSelectedGameObject(null);
            }
        }

        private bool IsSelectableReady()
        {
            if (selectableToSelect == null)
            {
                return true;
            }
            return selectableToSelect.IsInteractable() && selectableToSelect.gameObject.activeInHierarchy;
        }

        private IEnumerator SelectWhenInteractable()
        {
            while (!IsSelectableReady())
            {
                // yield null runs every rendered frame and does not depend on Time.timeScale.
                yield return null;
            }
            waitForInteractableCoroutine = null;
            ApplySelectionForCurrentDevice();
        }

        private void SelectOnDeviceChanged(InputDevice _device)
        {
            if (_device is Mouse)
            {
                EventSystem.current?.SetSelectedGameObject(null);
                return;
            }
            if (waitForInteractableCoroutine != null)
            {
                // Still waiting for the entrance: that coroutine selects when ready.
                return;
            }
            if (HasUsableSelection())
            {
                // The player already stands on a button (for example a tab they clicked). Keep it, so the
                // first arrow or D-pad press moves from there instead of jumping back to the first button.
                return;
            }
            StopAllCoroutines();

            // A button under the mouse is where the controller takes over. Selecting it now, before the
            // EventSystem updates, lets the press that switched the device navigate from that button.
            Selectable hoveredSelectable = MouseHoverSelectableFinder.FindUsableSelectable();
            if (hoveredSelectable != null)
            {
                EventSystem.current.SetSelectedGameObject(hoveredSelectable.gameObject);
                return;
            }

            // The input that switched the device is also processed as UI navigation this frame.
            // Selecting at the end of the frame stops that first press from moving off the first selectable.
            StartCoroutine(SelectSelectableAtEndOfFrame());
        }

        // The screen is the whole canvas this component sits in, so a tab button next to the panel counts as inside,
        // but a button of another menu (for example the Pause menu behind this one) does not.
        internal Transform ScreenRoot()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            return canvas != null ? canvas.rootCanvas.transform : transform;
        }

        internal static bool IsInsideScreen(GameObject selected, Transform screen)
        {
            return selected.transform.IsChildOf(screen);
        }

        private bool HasUsableSelection()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || eventSystem.currentSelectedGameObject == null)
            {
                return false;
            }
            if (!IsInsideScreen(eventSystem.currentSelectedGameObject, ScreenRoot()))
            {
                return false;
            }
            Selectable selected = eventSystem.currentSelectedGameObject.GetComponent<Selectable>();
            if (selected == null)
            {
                return eventSystem.currentSelectedGameObject.activeInHierarchy;
            }
            return selected.IsInteractable() && selected.gameObject.activeInHierarchy;
        }

        private IEnumerator SelectSelectableAtEndOfFrame()
        {
            if (endOfFrameWait == null)
            {
                endOfFrameWait = new WaitForEndOfFrame();
            }
            yield return endOfFrameWait;

            bool isNavigationDeviceStillInUse = InputDeviceTracker.IsMenuNavigationDevice();
            if (isNavigationDeviceStillInUse && EventSystem.current != null && !HasUsableSelection())
            {
                EventSystem.current.SetSelectedGameObject(selectableToSelect?.gameObject);
            }
        }
    }
}
