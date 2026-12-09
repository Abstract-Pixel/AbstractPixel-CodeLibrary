using AbstractPixel.Core;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    [RequireComponent(typeof(CanvasGroup))]
    public class TabPanel : MonoBehaviour
    {
        [SerializeField, ReadOnly(true)] private CanvasGroup panelCanvasGroup;
        [Tooltip("The Category whose Settings this tab shows. Fill Rows makes one Row per Enabled Setting of it.")]
        [SerializeField] private SettingCategory category;

        public SettingCategory Category => category;

        [Header("Tab Panel Feedbacks")]
        [SerializeField] private float fadeDuration = 0.25f;
        [SerializeField] private AnimationCurve fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        // World-space distance under which two selectables count as one row when picking the first option.
        private const float ROW_TOLERANCE = 0.01f;

        // Showing a tab's panel builds its layout, which can make one frame last 100 ms or more. Counting all of it would make
        // the new panel pop in almost fully shown instead of fading in, so one frame never moves the fade by more than this.
        private const float MAX_FADE_STEP_SECONDS = 1f / 30f;

        private Coroutine activeFadeRoutine;

        private void OnValidate()
        {
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = GetComponent<CanvasGroup>();
            }
        }

        /// <summary>True while the player can see and use this panel (it is fading in or fully shown).</summary>
        public bool IsShown => panelCanvasGroup != null && panelCanvasGroup.interactable;

        // Switching tabs must not turn objects on or off: the Editor Hierarchy window redraws its whole tree for every
        // change and that froze one frame for over 100 ms. So every panel stays active and a hidden one is only
        // transparent and does not take clicks. The one SetActive here wakes a panel that was saved switched off.
        private void WakeUp()
        {
            if (gameObject.activeSelf == false)
            {
                gameObject.SetActive(true);
            }
        }

        /// <param name="_selectFirstElement">False when the player is on the tab bar and should stay there.</param>
        public void ShowPanel(bool _selectFirstElement = true)
        {
            WakeUp();
            BecomeScrollContent();
            if (activeFadeRoutine != null)
            {
                StopCoroutine(activeFadeRoutine);
            }
            activeFadeRoutine = StartCoroutine(FadeRoutine(1.0f, true));
            if (_selectFirstElement)
            {
                SetFirstElementSelected();
            }
        }

        // Tabs share one scroll area: the shown tab becomes its content and starts at the top.
        private void BecomeScrollContent()
        {
            ScrollRect scrollRect = GetComponentInParent<ScrollRect>();
            if (scrollRect == null)
            {
                return;
            }

            scrollRect.StopMovement();
            scrollRect.content = (RectTransform)transform;
            scrollRect.verticalNormalizedPosition = 1f;
        }

        public void HidePanel()
        {
            if (activeFadeRoutine != null)
            {
                StopCoroutine(activeFadeRoutine);
            }
            activeFadeRoutine = StartCoroutine(FadeRoutine(0.0f, false));
        }

        public void HidePanelImmediate()
        {
            WakeUp();
            if (activeFadeRoutine != null)
            {
                StopCoroutine(activeFadeRoutine);
                activeFadeRoutine = null;
            }
            panelCanvasGroup.alpha = 0.0f;
            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;
        }

        private IEnumerator FadeRoutine(float targetAlpha, bool makeInteractable)
        {
            panelCanvasGroup.interactable = makeInteractable;
            panelCanvasGroup.blocksRaycasts = makeInteractable;

            float startAlpha = panelCanvasGroup.alpha;
            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Mathf.Min(Time.unscaledDeltaTime, MAX_FADE_STEP_SECONDS);

                // Normalize time between 0 and 1 for the curve
                float normalizedTime = elapsedTime / fadeDuration;
                float curveValue = fadeCurve.Evaluate(normalizedTime);

                panelCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, curveValue);
                yield return null;
            }

            panelCanvasGroup.alpha = targetAlpha;
            activeFadeRoutine = null;
        }

        /// <summary>
        /// Gamepad or keyboard only: selects the panel's first option (the top-most, then left-most usable selectable).
        /// With the mouse nothing is selected, so no option shows a stale highlight.
        /// </summary>
        public void SetFirstElementSelected()
        {
            bool isControllerInUse = InputDeviceTracker.IsMenuNavigationDevice();
            if (isControllerInUse == false)
            {
                return;
            }

            // A panel switched on this frame has not been laid out yet, so its rows still share one position and the
            // Reset to Defaults button below them read as the top-most option. Lay the panel out before comparing.
            Canvas.ForceUpdateCanvases();
            Selectable firstSelectable = FindFirstUsableSelectable();
            EventSystem eventSystem = EventSystem.current;
            if (firstSelectable == null || eventSystem == null)
            {
                return;
            }

            eventSystem.SetSelectedGameObject(firstSelectable.gameObject);
        }

        /// <summary>The usable selectable nearest the top of the panel (left-most on a tie).</summary>
        private Selectable FindFirstUsableSelectable()
        {
            Selectable firstSelectable = null;
            Vector3 firstPosition = Vector3.zero;
            Selectable[] selectables = GetComponentsInChildren<Selectable>(false);
            foreach (Selectable selectable in selectables)
            {
                bool isUsable = selectable.gameObject.activeInHierarchy && selectable.IsInteractable();
                if (isUsable == false)
                {
                    continue;
                }

                Vector3 position = selectable.transform.position;
                bool isFirstFound = firstSelectable == null;
                bool isHigher = position.y > firstPosition.y + ROW_TOLERANCE;
                bool isSameRowFurtherLeft = Mathf.Abs(position.y - firstPosition.y) <= ROW_TOLERANCE && position.x < firstPosition.x;
                if (isFirstFound || isHigher || isSameRowFurtherLeft)
                {
                    firstSelectable = selectable;
                    firstPosition = position;
                }
            }

            return firstSelectable;
        }
    }
}