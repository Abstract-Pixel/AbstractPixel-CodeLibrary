using System.Collections;
using System.Collections.Generic;
using AbstractPixel.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

namespace AbstractPixel.Core.UI
{
    // Selection: which button is selected first, and how mouse, controller and device changes move or clear it.
    public partial class AutoSpatialNavigation
    {
        // Keeps the first button selected until the player navigates with the controller. It has no time
        // limit: an entrance animation can keep the buttons non-interactable for as long as it needs.
        // It also reselects when Unity drops the selection, which happens whenever an animation sets the
        // selected button's interactable to false (for example when its OnEnable runs after this one).
        private void TryCompleteInitialSelection()
        {
            if (!isInitialSelectionPending)
            {
                return;
            }

            bool isControllerInUse = InputDeviceTracker.IsMenuNavigationDevice();
            if (!isControllerInUse || isWaitingForControllerNavigation)
            {
                // Stay pending: if the player picks up the controller during the entrance, the first button is still chosen.
                return;
            }

            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem == null)
            {
                return;
            }

            if (HasUsableSelection(currentEventSystem))
            {
                return;
            }

            Selectable initialTarget = FindInitialSelectionTarget();
            if (initialTarget == null)
            {
                return;
            }

            SelectNow(initialTarget);
        }

        // The player pressed a controller button while something in this menu is selected: from now on
        // the selection is theirs, so the initial selection stops reselecting the first button.
        private void EndInitialSelectionIfPlayerTookOver()
        {
            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem == null)
            {
                return;
            }

            GameObject currentSelection = currentEventSystem.currentSelectedGameObject;
            if (currentSelection == null)
            {
                return;
            }

            bool isSelectionInsideThisMenu = currentSelection.transform.IsChildOf(transform);
            if (isSelectionInsideThisMenu)
            {
                isInitialSelectionPending = false;
            }
        }

        // The configured first button when it is usable, otherwise the top-left usable button
        // (only when no first button is configured). Returns null when nothing is usable yet.
        private Selectable FindInitialSelectionTarget()
        {
            if (firstSelectedOverride != null)
            {
                bool isOverrideUsable = firstSelectedOverride.gameObject.activeInHierarchy && firstSelectedOverride.IsInteractable();
                if (isOverrideUsable)
                {
                    return firstSelectedOverride;
                }

                return null;
            }

            List<Selectable> validSelectables = GetValidSelectables();
            if (validSelectables.Count == 0)
            {
                return null;
            }

            SortTopLeftFirst(validSelectables);
            return validSelectables[0];
        }

        private void SelectNow(Selectable _target)
        {
            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem == null || _target == null)
            {
                return;
            }

            // Make sure the explicit navigation already includes the target before the next D-pad press.
            BuildNavigation();

            currentEventSystem.SetSelectedGameObject(null);
            currentEventSystem.SetSelectedGameObject(_target.gameObject);
        }

        private void ClearSelection()
        {
            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem == null)
            {
                return;
            }

            if (currentEventSystem.currentSelectedGameObject != null)
            {
                currentEventSystem.SetSelectedGameObject(null);
            }
        }

        // Called when the menu closes: the EventSystem would otherwise keep pointing at a hidden button.
        private void ClearSelectionIfInsideThisMenu()
        {
            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem == null)
            {
                return;
            }

            GameObject currentSelection = currentEventSystem.currentSelectedGameObject;
            if (currentSelection == null)
            {
                return;
            }

            bool isSelectionInsideThisMenu = currentSelection.transform.IsChildOf(transform);
            if (isSelectionInsideThisMenu)
            {
                currentEventSystem.SetSelectedGameObject(null);
            }
        }

        // A selection counts only while its object is visible and usable. A hidden or disabled one
        // receives the D-pad presses but nothing visible happens.
        private bool HasUsableSelection(EventSystem _eventSystem)
        {
            GameObject currentSelection = _eventSystem.currentSelectedGameObject;
            if (currentSelection == null)
            {
                return false;
            }

            if (!currentSelection.activeInHierarchy)
            {
                return false;
            }

            Selectable selectedSelectable = currentSelection.GetComponent<Selectable>();
            if (selectedSelectable != null && !selectedSelectable.IsInteractable())
            {
                return false;
            }

            return true;
        }

        private void DetectMouseMovementAndDeselect()
        {
            Mouse currentMouse = Mouse.current;
            if (currentMouse == null)
            {
                return;
            }

            Vector2 mouseDelta = currentMouse.delta.ReadValue();
            if (mouseDelta.sqrMagnitude > MOUSE_MOVE_THRESHOLD_SQR)
            {
                lastPointerScreenPosition = currentMouse.position.ReadValue();
                isWaitingForControllerNavigation = true;

                if (InputDeviceTracker.LastUsedDevice != currentMouse)
                {
                    InputDeviceTracker.SetActiveDevice(currentMouse);
                }

                EventSystem currentEventSystem = EventSystem.current;
                if (currentEventSystem != null && currentEventSystem.currentSelectedGameObject != null)
                {
                    currentEventSystem.SetSelectedGameObject(null);
                }
            }
        }

        private void DetectControllerInputAndAdaptSelection()
        {
            Gamepad navigatingGamepad = FindGamepadThatNavigatedThisFrame();
            if (navigatingGamepad == null)
            {
                return;
            }

            isWaitingForControllerNavigation = false;

            if (InputDeviceTracker.LastUsedDevice != navigatingGamepad)
            {
                InputDeviceTracker.SetActiveDevice(navigatingGamepad);
            }

            if (isInitialSelectionPending)
            {
                if (TrySelectButtonUnderMouse())
                {
                    isInitialSelectionPending = false;
                    return;
                }

                // The first button is selected by TryCompleteInitialSelection as soon as it is usable.
                EndInitialSelectionIfPlayerTookOver();
                return;
            }

            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem != null && !HasUsableSelection(currentEventSystem))
            {
                SelectClosestButtonToLastPointerPosition();
            }
        }

        // A button in this menu under the mouse is where the controller takes over, so this press
        // navigates from it (this runs before the EventSystem) instead of from the first button.
        private bool TrySelectButtonUnderMouse()
        {
            EventSystem currentEventSystem = EventSystem.current;
            if (currentEventSystem == null || HasUsableSelection(currentEventSystem))
            {
                return false;
            }

            Selectable hoveredSelectable = MouseHoverSelectableFinder.FindUsableSelectable();
            if (hoveredSelectable == null || !hoveredSelectable.transform.IsChildOf(transform))
            {
                return false;
            }

            SelectNow(hoveredSelectable);
            return true;
        }

        // Checks every connected gamepad, not only Gamepad.current: with two pads connected (or a Steam Deck
        // plus a controller) Gamepad.current can be the idle one and the presses would go unnoticed.
        private Gamepad FindGamepadThatNavigatedThisFrame()
        {
            ReadOnlyArray<Gamepad> connectedGamepads = Gamepad.all;

            for (int index = 0; index < connectedGamepads.Count; ++index)
            {
                Gamepad gamepad = connectedGamepads[index];
                if (WasNavigationTriggered(gamepad))
                {
                    return gamepad;
                }
            }

            return null;
        }

        private bool WasNavigationTriggered(Gamepad _gamepad)
        {
            if (_gamepad.dpad.up.wasPressedThisFrame ||
                _gamepad.dpad.down.wasPressedThisFrame ||
                _gamepad.dpad.left.wasPressedThisFrame ||
                _gamepad.dpad.right.wasPressedThisFrame ||
                _gamepad.buttonSouth.wasPressedThisFrame ||
                _gamepad.buttonEast.wasPressedThisFrame)
            {
                return true;
            }

            Vector2 leftStick = _gamepad.leftStick.ReadValue();
            if (leftStick.sqrMagnitude >= STICK_NAV_THRESHOLD_SQR)
            {
                return true;
            }

            return false;
        }

        public void SelectClosestButtonToLastPointerPosition()
        {
            List<Selectable> validSelectables = GetValidSelectables();
            if (validSelectables.Count == 0)
            {
                return;
            }

            Selectable targetToSelect = null;

            if (lastPointerScreenPosition.x >= 0f && lastPointerScreenPosition.y >= 0f)
            {
                for (int index = 0; index < validSelectables.Count; ++index)
                {
                    RectTransform rectTransform = validSelectables[index].transform as RectTransform;
                    if (rectTransform != null && RectTransformUtility.RectangleContainsScreenPoint(rectTransform, lastPointerScreenPosition, targetCamera))
                    {
                        targetToSelect = validSelectables[index];
                        break;
                    }
                }

                if (targetToSelect == null)
                {
                    float shortestDistanceSqr = float.MaxValue;
                    for (int index = 0; index < validSelectables.Count; ++index)
                    {
                        Vector2 buttonCenter = GetScreenCenter(validSelectables[index].transform as RectTransform);
                        float distanceSqr = (buttonCenter - lastPointerScreenPosition).sqrMagnitude;
                        if (distanceSqr < shortestDistanceSqr)
                        {
                            shortestDistanceSqr = distanceSqr;
                            targetToSelect = validSelectables[index];
                        }
                    }
                }
            }

            if (targetToSelect == null)
            {
                if (firstSelectedOverride != null && firstSelectedOverride.gameObject.activeInHierarchy && firstSelectedOverride.IsInteractable())
                {
                    targetToSelect = firstSelectedOverride;
                }
                else
                {
                    SortTopLeftFirst(validSelectables);
                    targetToSelect = validSelectables[0];
                }
            }

            SelectNow(targetToSelect);
        }

        private void SortTopLeftFirst(List<Selectable> _selectables)
        {
            _selectables.Sort((_first, _second) =>
            {
                Vector2 firstCenter = GetScreenCenter(_first.transform as RectTransform);
                Vector2 secondCenter = GetScreenCenter(_second.transform as RectTransform);

                bool isSameRow = Mathf.Abs(firstCenter.y - secondCenter.y) <= 20.0f;
                if (isSameRow)
                {
                    return firstCenter.x.CompareTo(secondCenter.x);
                }

                return secondCenter.y.CompareTo(firstCenter.y);
            });
        }
    }
}
