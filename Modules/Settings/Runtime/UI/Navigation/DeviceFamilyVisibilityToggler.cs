using UnityEngine;
using AbstractPixel.Core;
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
            Apply(currentDeviceFamily, EventSystem.current);
        }

        internal void Apply(DeviceFamily currentDeviceFamily, EventSystem _eventSystem)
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
            GameObject selected = _eventSystem != null ? _eventSystem.currentSelectedGameObject : null;
            bool selectionIsInside = selected != null && selected.transform.IsChildOf(targetUIGameObject.transform);
            Vector3 oldPosition = targetUIGameObject.transform.position;
            targetUIGameObject.SetActive(shouldBeVisible);
            if (!shouldBeVisible && selectionIsInside)
            {
                SelectPartner(currentDeviceFamily, _eventSystem, oldPosition);
            }
        }

        // The Row the player stood on is gone. Its partner in the other pair takes its place on screen, so the closest
        // Row to where it was gets the selection. This happens at once: while the selection is hidden, the menu's
        // navigation selects its first button instead (a tab button, which switches the tab), and the press that
        // switched the device would move on from there.
        private void SelectPartner(DeviceFamily _deviceFamily, EventSystem _eventSystem, Vector3 _oldPosition)
        {
            // The partner Row's toggler may not have run yet for this device change.
            foreach (DeviceFamilyVisibilityToggler toggler in GetComponents<DeviceFamilyVisibilityToggler>())
            {
                if (toggler != this)
                {
                    toggler.Apply(_deviceFamily, _eventSystem);
                }
            }

            // The partner Row was just switched on, so its layout position is only right after a rebuild.
            RectTransform panel = transform as RectTransform;
            if (panel != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
            }

            Selectable partner = ClosestTo(_oldPosition, GetComponentsInChildren<Selectable>(false));
            if (partner != null)
            {
                _eventSystem.SetSelectedGameObject(partner.gameObject);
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
