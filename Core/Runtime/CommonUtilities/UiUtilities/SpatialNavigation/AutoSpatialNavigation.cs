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
    // Updates before the EventSystem (order 0), so navigation rebuilt and selection made this frame
    // are already in place when the EventSystem processes this frame's D-pad press.
    [DefaultExecutionOrder(-1100)]
    [DisallowMultipleComponent]
    public partial class AutoSpatialNavigation : MonoBehaviour
    {
        [Header("Auto Selection")]
        [Tooltip("If true, selects the first button on enable while a controller is the last used device. " +
                 "The selection waits (with no time limit) until that button is active and interactable, " +
                 "so entrance animations that disable buttons can take as long as they need.")]
        [SerializeField] private bool autoSelectOnEnable = true;

        [Tooltip("Optional explicit button to highlight first when using a controller. If unassigned, selects the top-leftmost button.")]
        [SerializeField] private Selectable firstSelectedOverride;

        [Header("Navigation Rules")]
        [Tooltip("Both: free 2D search. VerticalList: Up/Down only, ordered top to bottom. HorizontalList: Left/Right only, ordered left to right.")]
        [SerializeField] private SpatialNavigationAxis navigationAxis = SpatialNavigationAxis.Both;

        [Tooltip("If true, pressing Right on the rightmost element loops to the left, and pressing Down on the bottom element loops to the top.")]
        [SerializeField] private bool loopNavigation = true;

        [Tooltip("Maximum angle cone in degrees (from 45 to 85) to search for adjacent buttons.")]
        [Range(45.0f, 85.0f)]
        [SerializeField] private float directionalConeAngle = 75.0f;

        [Tooltip("Polling frequency in seconds to detect UI elements being enabled, disabled, or destroyed dynamically.")]
        [SerializeField] private float evaluationRate = 0.25f;

        private struct UIElementInfo
        {
            public Selectable selectable;
            public Rect screenRect;
            public Vector2 center => screenRect.center;
        }

        private List<Selectable> trackedSelectables = new List<Selectable>();
        private List<bool> trackedInteractableStates = new List<bool>();
        private List<bool> trackedActiveStates = new List<bool>();
        private List<Vector2> trackedPositions = new List<Vector2>();
        private int cachedSelectableCount = -1;

        private Canvas cachedCanvas;
        private Camera targetCamera;
        private Coroutine evaluationCoroutine;
        private Coroutine deferredInitCoroutine;

        // True from enable until the first button has been selected for a controller.
        private bool isInitialSelectionPending = false;

        // True while the mouse or keyboard is in control. Controller input that does not navigate (shoulders and
        // triggers switching a leaderboard tab) must then not select a button: only a real navigation press does.
        private bool isWaitingForControllerNavigation = false;

        private static readonly Vector2 NO_POINTER_POSITION = new Vector2(-1f, -1f);
        private Vector2 lastPointerScreenPosition = NO_POINTER_POSITION;

        private const float ALIGNMENT_EPSILON = 1.0f;
        private const float PERPENDICULAR_WEIGHT = 2.5f;
        private const float STICK_NAV_THRESHOLD_SQR = 0.16f;
        private const float MOUSE_MOVE_THRESHOLD_SQR = 4.0f;

        private void Awake()
        {
            ResolveCanvasAndCamera();
        }

        private void OnEnable()
        {
            ResolveCanvasAndCamera();
            ForceRebuildAllLayouts();
            InitializeStateTracking();
            BuildNavigation();

            InputDeviceTracker.OnCurrentInputDeviceChanged -= HandleDeviceChanged;
            InputDeviceTracker.OnCurrentInputDeviceChanged += HandleDeviceChanged;

            // A pointer position from a previous time this menu was open must not pick the first button.
            lastPointerScreenPosition = NO_POINTER_POSITION;

            // Whatever is selected now belongs to an earlier screen, or to this menu's last visit (and is hidden).
            // Leaving it would block the first selection and send the first D-pad presses to a hidden button.
            ClearSelection();

            isWaitingForControllerNavigation = !InputDeviceTracker.IsMenuNavigationDevice();

            isInitialSelectionPending = false;
            if (autoSelectOnEnable)
            {
                TriggerAutoSelect();
            }

            if (evaluationCoroutine != null)
            {
                StopCoroutine(evaluationCoroutine);
            }
            evaluationCoroutine = StartCoroutine(StateEvaluationRoutine());

            if (deferredInitCoroutine != null)
            {
                StopCoroutine(deferredInitCoroutine);
            }
            deferredInitCoroutine = StartCoroutine(DeferredInitialBuildRoutine());
        }

        private void OnDisable()
        {
            InputDeviceTracker.OnCurrentInputDeviceChanged -= HandleDeviceChanged;

            isInitialSelectionPending = false;
            ClearSelectionIfInsideThisMenu();

            if (evaluationCoroutine != null)
            {
                StopCoroutine(evaluationCoroutine);
                evaluationCoroutine = null;
            }

            if (deferredInitCoroutine != null)
            {
                StopCoroutine(deferredInitCoroutine);
                deferredInitCoroutine = null;
            }
        }

        private void Update()
        {
            RebuildNavigationIfInteractabilityChanged();
            DetectMouseMovementAndDeselect();
            DetectControllerInputAndAdaptSelection();
            TryCompleteInitialSelection();
        }

        // Entrance animations switch buttons interactable one by one. Rebuilding as soon as that happens
        // (instead of on the next poll) means the D-pad reaches each button the frame it becomes usable.
        // Reads cached state only, so it does not allocate.
        private void RebuildNavigationIfInteractabilityChanged()
        {
            bool statesChanged = false;

            for (int index = 0; index < trackedSelectables.Count; ++index)
            {
                Selectable selectable = trackedSelectables[index];
                if (selectable == null)
                {
                    continue;
                }

                bool currentInteractable = selectable.IsInteractable();
                bool currentActive = selectable.gameObject.activeInHierarchy;

                if (currentInteractable != trackedInteractableStates[index] || currentActive != trackedActiveStates[index])
                {
                    trackedInteractableStates[index] = currentInteractable;
                    trackedActiveStates[index] = currentActive;
                    statesChanged = true;
                }
            }

            if (statesChanged)
            {
                BuildNavigation();
            }
        }

        private IEnumerator DeferredInitialBuildRoutine()
        {
            yield return null;

            ForceRebuildAllLayouts();
            InitializeStateTracking();
            BuildNavigation();

            deferredInitCoroutine = null;
        }

        private void ResolveCanvasAndCamera()
        {
            if (cachedCanvas == null)
            {
                cachedCanvas = GetComponentInParent<Canvas>();
            }

            if (cachedCanvas != null && cachedCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                targetCamera = cachedCanvas.worldCamera != null ? cachedCanvas.worldCamera : Camera.main;
            }
            else
            {
                targetCamera = null;
            }
        }

        private void ForceRebuildAllLayouts()
        {
            LayoutGroup[] childLayoutGroups = GetComponentsInChildren<LayoutGroup>(false);
            for (int layoutIndex = 0; layoutIndex < childLayoutGroups.Length; ++layoutIndex)
            {
                RectTransform layoutRect = childLayoutGroups[layoutIndex].transform as RectTransform;
                if (layoutRect != null)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRect);
                }
            }

            Canvas.ForceUpdateCanvases();
        }

        private void HandleDeviceChanged(InputDevice _device)
        {
            if (_device is Gamepad || _device is Joystick)
            {
                if (isWaitingForControllerNavigation)
                {
                    // Non-navigation input switched the device. DetectControllerInputAndAdaptSelection handles real navigation.
                    return;
                }

                if (isInitialSelectionPending)
                {
                    // TryCompleteInitialSelection picks the configured first button this frame or once it is usable.
                    return;
                }

                EventSystem currentEventSystem = EventSystem.current;
                if (currentEventSystem != null && !HasUsableSelection(currentEventSystem))
                {
                    SelectClosestButtonToLastPointerPosition();
                }
            }
            else if (_device is Keyboard)
            {
                SelectAfterKeyboardPress();
            }
            else if (_device is Mouse)
            {
                isWaitingForControllerNavigation = true;

                EventSystem currentEventSystem = EventSystem.current;
                if (currentEventSystem != null && currentEventSystem.currentSelectedGameObject != null)
                {
                    currentEventSystem.SetSelectedGameObject(null);
                }
            }
        }

        // Selects the first button for a controller as soon as it is usable (see TryCompleteInitialSelection).
        public void TriggerAutoSelect()
        {
            isInitialSelectionPending = true;
            TryCompleteInitialSelection();
        }

        private void InitializeStateTracking()
        {
            Selectable[] allChildSelectables = GetComponentsInChildren<Selectable>(true);
            cachedSelectableCount = allChildSelectables.Length;

            trackedSelectables.Clear();
            trackedInteractableStates.Clear();
            trackedActiveStates.Clear();
            trackedPositions.Clear();

            for (int index = 0; index < allChildSelectables.Length; ++index)
            {
                Selectable selectable = allChildSelectables[index];
                if (selectable != null)
                {
                    trackedSelectables.Add(selectable);
                    trackedInteractableStates.Add(selectable.IsInteractable());
                    trackedActiveStates.Add(selectable.gameObject.activeInHierarchy);
                    trackedPositions.Add(GetScreenCenter(selectable.transform as RectTransform));
                }
            }
        }

        private IEnumerator StateEvaluationRoutine()
        {
            WaitForSecondsRealtime waitInstruction = new WaitForSecondsRealtime(evaluationRate);

            while (true)
            {
                yield return waitInstruction;

                Selectable[] currentChildSelectables = GetComponentsInChildren<Selectable>(true);
                bool structureChanged = currentChildSelectables.Length != cachedSelectableCount;

                if (structureChanged)
                {
                    ForceRebuildAllLayouts();
                    InitializeStateTracking();
                    BuildNavigation();
                    continue;
                }

                bool statesChanged = false;
                for (int index = 0; index < trackedSelectables.Count; ++index)
                {
                    Selectable selectable = trackedSelectables[index];
                    if (selectable == null)
                    {
                        statesChanged = true;
                        break;
                    }

                    bool currentInteractable = selectable.IsInteractable();
                    bool currentActive = selectable.gameObject.activeInHierarchy;
                    Vector2 currentPos = GetScreenCenter(selectable.transform as RectTransform);

                    if (currentInteractable != trackedInteractableStates[index] ||
                        currentActive != trackedActiveStates[index] ||
                        Vector2.Distance(currentPos, trackedPositions[index]) > ALIGNMENT_EPSILON)
                    {
                        trackedInteractableStates[index] = currentInteractable;
                        trackedActiveStates[index] = currentActive;
                        trackedPositions[index] = currentPos;
                        statesChanged = true;
                    }
                }

                if (statesChanged)
                {
                    ForceRebuildAllLayouts();
                    BuildNavigation();
                }
            }
        }
    }
}
