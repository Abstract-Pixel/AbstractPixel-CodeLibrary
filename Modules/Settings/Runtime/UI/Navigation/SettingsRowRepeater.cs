using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Put on the Settings menu: while something in the menu is selected, holding a direction (keyboard arrows or WASD, D-pad
    /// or left stick) keeps moving. Up and Down walk the rows of the shown tab, faster the longer they are held, and moving
    /// past the last row wraps to the first. Left and Right keep repeating for sliders and tabs.
    /// Unity's own repeat is switched off while the menu has the selection, because it stops working when another controller
    /// reports a resting stick. Both behaviours can be switched off in the Settings Registry.
    /// </summary>
    [DisallowMultipleComponent]
    public class SettingsRowRepeater : MonoBehaviour
    {
        private const float FIRST_DELAY_SECONDS = 0.4f;
        private const float START_INTERVAL_SECONDS = 0.18f;
        private const float FASTEST_INTERVAL_SECONDS = 0.05f;
        private const float SECONDS_TO_FASTEST = 1.5f;

        // Left and Right keep a steady pace, like Unity's own repeat, so slider steps stay predictable.
        private const float SIDEWAYS_FIRST_DELAY_SECONDS = 0.5f;
        private const float SIDEWAYS_INTERVAL_SECONDS = 0.1f;

        // Same row when two selectables are this close in height. Matches TabPanel's first-option rule.
        private const float ROW_TOLERANCE = 0.01f;

        private const float NEVER_SECONDS = 1000000f;

        private readonly HoldRepeatTimer verticalTimer = new HoldRepeatTimer(FIRST_DELAY_SECONDS, START_INTERVAL_SECONDS,
            FASTEST_INTERVAL_SECONDS, SECONDS_TO_FASTEST);

        private readonly HoldRepeatTimer sidewaysTimer = new HoldRepeatTimer(SIDEWAYS_FIRST_DELAY_SECONDS,
            SIDEWAYS_INTERVAL_SECONDS, SIDEWAYS_INTERVAL_SECONDS, 0f);

        private readonly List<Selectable> rows = new List<Selectable>();
        private SettingsRegistry registry = null;
        private AxisEventData moveEvent = null;
        private Vector2Int heldDirection = Vector2Int.zero;
        private GameObject selectedAtPress = null;
        private GameObject selectedLastFrame = null;
        private bool checkWrapNextFrame = false;
        private InputSystemUIInputModule suppressedModule = null;
        private float savedRepeatDelay = 0f;

        private void OnEnable()
        {
            // Looked up once: finding it every frame would allocate in a build.
            registry = SettingsRegistrySource.Find();
        }

        private void OnDisable()
        {
            StopHold();
            RestoreUnityRepeat();
        }

        private void Update()
        {
            EventSystem eventSystem = EventSystem.current;
            bool isOn = registry != null && registry.HoldToRepeat && eventSystem != null;
            bool hasSelectionInMenu = isOn && eventSystem.currentSelectedGameObject != null &&
                                      eventSystem.currentSelectedGameObject.transform.IsChildOf(transform);
            if (hasSelectionInMenu == false)
            {
                StopHold();
                RestoreUnityRepeat();
                selectedLastFrame = eventSystem != null ? eventSystem.currentSelectedGameObject : null;
                return;
            }

            SuppressUnityRepeat(eventSystem);

            Vector2Int direction = ReadSingleDirection();
            if (direction != heldDirection)
            {
                StartHold(direction);
            }

            if (checkWrapNextFrame && registry.WrapRows)
            {
                WrapIfStuck(eventSystem);
            }
            checkWrapNextFrame = false;

            if (heldDirection.y != 0 && verticalTimer.ConsumeRepeat(Time.unscaledTime))
            {
                MoveRows(-heldDirection.y, registry.WrapRows, eventSystem);
            }
            if (heldDirection.x != 0 && sidewaysTimer.ConsumeRepeat(Time.unscaledTime))
            {
                MoveSideways(heldDirection.x, eventSystem);
            }
            selectedLastFrame = eventSystem.currentSelectedGameObject;
        }

        // A diagonal counts as nothing: it is neither a row move nor a slider move.
        private static Vector2Int ReadSingleDirection()
        {
            Vector2Int direction = MenuHeldDirection.Read();
            if (direction.x != 0 && direction.y != 0)
            {
                return Vector2Int.zero;
            }
            return direction;
        }

        private void StartHold(Vector2Int _direction)
        {
            StopHold();
            heldDirection = _direction;
            if (_direction.y != 0)
            {
                verticalTimer.Press(Time.unscaledTime);
                // Last frame's selection, not this frame's: Unity's own move may already have run this frame,
                // and taking the moved-to row here would read as "did not move" and step a second time.
                selectedAtPress = selectedLastFrame;
                checkWrapNextFrame = true;
            }
            if (_direction.x != 0)
            {
                sidewaysTimer.Press(Time.unscaledTime);
            }
        }

        private void StopHold()
        {
            heldDirection = Vector2Int.zero;
            verticalTimer.Release();
            sidewaysTimer.Release();
            checkWrapNextFrame = false;
        }

        private void SuppressUnityRepeat(EventSystem _eventSystem)
        {
            InputSystemUIInputModule module = _eventSystem.currentInputModule as InputSystemUIInputModule;
            if (module == null || module == suppressedModule)
            {
                return;
            }

            RestoreUnityRepeat();
            suppressedModule = module;
            savedRepeatDelay = module.moveRepeatDelay;
            module.moveRepeatDelay = NEVER_SECONDS;
        }

        private void RestoreUnityRepeat()
        {
            if (suppressedModule != null)
            {
                suppressedModule.moveRepeatDelay = savedRepeatDelay;
                suppressedModule = null;
            }
        }

        // Unity already moved the selection on the press, one frame ago. If it did not move, there is no row that way.
        private void WrapIfStuck(EventSystem _eventSystem)
        {
            if (heldDirection.y == 0 || _eventSystem.currentSelectedGameObject != selectedAtPress)
            {
                return;
            }

            MoveRows(-heldDirection.y, true, _eventSystem);
        }

        /// <param name="_step">+1 for the next row down, -1 for the next row up.</param>
        private void MoveRows(int _step, bool _wrapAround, EventSystem _eventSystem)
        {
            CollectRows();
            int currentIndex = IndexOfRow(_eventSystem.currentSelectedGameObject);
            if (currentIndex < 0)
            {
                // On the tab bar or another button outside the rows: Unity's own navigation handles the first press.
                return;
            }

            int targetIndex = RowStepper.NextIndex(currentIndex, rows.Count, _step, _wrapAround);
            if (targetIndex < 0 || targetIndex == currentIndex)
            {
                return;
            }

            _eventSystem.SetSelectedGameObject(rows[targetIndex].gameObject);
        }

        private void MoveSideways(int _step, EventSystem _eventSystem)
        {
            if (moveEvent == null)
            {
                moveEvent = new AxisEventData(_eventSystem);
            }

            moveEvent.Reset();
            moveEvent.moveVector = new Vector2(_step, 0f);
            if (_step < 0)
            {
                moveEvent.moveDir = MoveDirection.Left;
            }
            else
            {
                moveEvent.moveDir = MoveDirection.Right;
            }
            ExecuteEvents.Execute(_eventSystem.currentSelectedGameObject, moveEvent, ExecuteEvents.moveHandler);
        }

        // The usable selectables of the shown tab, from top to bottom (left to right on a tie).
        private void CollectRows()
        {
            rows.Clear();
            TabPanel[] panels = GetComponentsInChildren<TabPanel>(false);
            foreach (TabPanel panel in panels)
            {
                CanvasGroup group = panel.GetComponent<CanvasGroup>();
                if (group != null && group.interactable == false)
                {
                    continue;
                }

                foreach (Selectable selectable in panel.GetComponentsInChildren<Selectable>(false))
                {
                    if (selectable.IsInteractable())
                    {
                        rows.Add(selectable);
                    }
                }
            }

            rows.Sort(CompareTopToBottom);
        }

        private static int CompareTopToBottom(Selectable _first, Selectable _second)
        {
            Vector3 first = _first.transform.position;
            Vector3 second = _second.transform.position;
            if (Mathf.Abs(first.y - second.y) > ROW_TOLERANCE)
            {
                return second.y.CompareTo(first.y);
            }
            return first.x.CompareTo(second.x);
        }

        private int IndexOfRow(GameObject _selected)
        {
            for (int index = 0; index < rows.Count; index++)
            {
                if (rows[index].gameObject == _selected)
                {
                    return index;
                }
            }
            return -1;
        }
    }
}
