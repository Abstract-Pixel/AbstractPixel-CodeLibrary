using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AbstractPixel.Core.UI
{
    // Keyboard: arrow keys move through the menu like a D-pad, so switching to the keyboard selects a button.
    public partial class AutoSpatialNavigation
    {
        private Coroutine keyboardSelectionCoroutine = null;

        private void SelectAfterKeyboardPress()
        {
            isWaitingForControllerNavigation = false;
            if (isInitialSelectionPending)
            {
                // TryCompleteInitialSelection picks the configured first button this frame or once it is usable.
                return;
            }
            if (keyboardSelectionCoroutine != null)
            {
                StopCoroutine(keyboardSelectionCoroutine);
            }
            keyboardSelectionCoroutine = StartCoroutine(SelectClosestAtFrameEnd());
        }

        // The arrow press that switched the device is also read as a move this frame. Waiting until the frame ends
        // keeps that first press from stepping off the button it selects.
        private IEnumerator SelectClosestAtFrameEnd()
        {
            yield return new WaitForEndOfFrame();
            keyboardSelectionCoroutine = null;

            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem != null && !HasUsableSelection(currentEventSystem))
            {
                SelectClosestButtonToLastPointerPosition();
            }
        }
    }
}
