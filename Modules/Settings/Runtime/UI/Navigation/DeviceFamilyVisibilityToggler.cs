using UnityEngine;
using AbstractPixel.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    public class DeviceFamilyVisibilityToggler : MonoBehaviour
    {
        [Header("UI Target")]
        [Tooltip("Assign the child GameObject containing the actual UI element (e.g., the Slider row). Do NOT assign the GameObject this script is attached to.")]
        [SerializeField] private GameObject targetUIGameObject;

        [Header("Device Configuration")]
        [SerializeField] private List<DeviceFamily> visibleForDevices = new List<DeviceFamily>();

        private void OnEnable()
        {
            // EDGE CASE FIX: Prevent errors if the designer forgets to assign the target UI
            if (targetUIGameObject == null)
            {
                return;
            }
            
            InputDeviceTracker.OnDeviceFamilyChanged += Apply;
            Apply(InputDeviceTracker.CurrentDeviceFamily);
        }

        private void OnDisable()
        {
            InputDeviceTracker.OnDeviceFamilyChanged -= Apply;
        }

        internal void Apply(DeviceFamily currentDeviceFamily)
        {
            if (targetUIGameObject == null)
            {
                return;
            }

            // EDGE CASE FIX: If the list is empty, it safely evaluates to false rather than crashing.
            bool shouldBeVisible = visibleForDevices.Contains(currentDeviceFamily);

            if (targetUIGameObject.activeSelf == shouldBeVisible)
            {
                return;
            }
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            bool selectionIsInside = selected != null && selected.transform.IsChildOf(targetUIGameObject.transform);
            Vector3 oldPosition = targetUIGameObject.transform.position;
            targetUIGameObject.SetActive(shouldBeVisible);
            if (!shouldBeVisible && selectionIsInside && isActiveAndEnabled)
            {
                StartCoroutine(SelectPartnerNextFrame(oldPosition));
            }
        }

        // The Row the player stood on is gone. Its partner in the other pair has taken its place on screen, so the
        // closest Row to where it was gets the selection. Waits a frame so every toggler has finished swapping.
        private IEnumerator SelectPartnerNextFrame(Vector3 oldPosition)
        {
            yield return null;
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || (eventSystem.currentSelectedGameObject != null && eventSystem.currentSelectedGameObject.activeInHierarchy))
            {
                yield break;
            }
            Selectable partner = ClosestTo(oldPosition, transform.GetComponentsInChildren<Selectable>(false));
            if (partner != null)
            {
                eventSystem.SetSelectedGameObject(partner.gameObject);
            }
        }

        internal static Selectable ClosestTo(Vector3 position, IEnumerable<Selectable> candidates)
        {
            Selectable closest = null;
            float closestDistance = float.MaxValue;
            foreach (Selectable candidate in candidates)
            {
                if (candidate == null || !candidate.IsInteractable() || !candidate.gameObject.activeInHierarchy)
                {
                    continue;
                }
                float distance = Mathf.Abs(candidate.transform.position.y - position.y);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = candidate;
                }
            }
            return closest;
        }
    }
}
