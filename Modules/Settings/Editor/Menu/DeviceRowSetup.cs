using System.Collections.Generic;
using AbstractPixel.Core;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Makes the Rows of a device-specific Setting (mouse sensitivity, controller sensitivity) show only while that kind of
    /// device is in use, under a header. The toggler sits on the tab panel, which stays active, so it can bring a hidden Row back.
    /// </summary>
    internal static class DeviceRowSetup
    {
        // Same inset as the label of a Row (the Row prefabs' left padding), so the header lines up with the labels.
        private const float HEADER_INSET = 14f;

        /// <summary>Families a Row is shown for. Before any input (Unknown) the keyboard and mouse Rows show.</summary>
        internal static List<DeviceFamily> FamiliesFor(bool forGamepad)
        {
            if (forGamepad)
            {
                return new List<DeviceFamily>
                {
                    DeviceFamily.Xbox, DeviceFamily.PlayStation, DeviceFamily.Nintendo, DeviceFamily.SteamDevice, DeviceFamily.GenericGamepad
                };
            }
            return new List<DeviceFamily> { DeviceFamily.KeyboardMouse, DeviceFamily.Unknown };
        }

        /// <summary>Adds the header (once per kind of device) above the first Row of that kind, and hides both with the toggler.</summary>
        internal static void Prepare(Transform panel, IDeviceSpecificSetting setting, MonoBehaviour rowTemplate, int insertIndex)
        {
            string headerName = "[Header " + setting.DeviceHeader + "]";
            GameObject label = FindLabel(rowTemplate.transform);
            if (label == null)
            {
                return;
            }
            Transform existing = panel.Find(headerName);
            if (existing != null)
            {
                // A device header looks like every other subheading, also when it was made by an earlier run.
                SubheadingSetup.ApplyLook(existing.gameObject, label);
                return;
            }
            GameObject header = Object.Instantiate(label, panel);
            Undo.RegisterCreatedObjectUndo(header, "Fill Rows");
            header.name = headerName;
            header.SetActive(true);
            SetText(header, setting.DeviceHeader);
            SubheadingSetup.ApplyLook(header, label);
            header.transform.SetSiblingIndex(insertIndex);
            Show(panel, header, setting.ForGamepad);
        }

        // The Row's own label is copied, so the header has the font and colour of the game's Rows. TextMeshPro is not
        // referenced here, so the label is found by its text property.
        internal static GameObject FindLabel(Transform row)
        {
            foreach (MonoBehaviour behaviour in row.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour != null && new SerializedObject(behaviour).FindProperty("m_text") != null)
                {
                    return behaviour.gameObject;
                }
            }
            return null;
        }

        internal static void SetText(GameObject label, string text)
        {
            foreach (MonoBehaviour behaviour in label.GetComponents<MonoBehaviour>())
            {
                SerializedObject data = new SerializedObject(behaviour);
                SerializedProperty textProperty = data.FindProperty("m_text");
                if (textProperty != null)
                {
                    textProperty.stringValue = text;
                    data.FindProperty("m_fontStyle").intValue = 1;
                    data.FindProperty("m_margin").vector4Value = new Vector4(HEADER_INSET, 0, 0, 0);
                    data.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        /// <summary>
        /// Hides the target unless the device in use is of the Setting's kind. Safe to run again. Togglers whose Row was
        /// deleted (Fill Rows makes Rows again) have no target and do nothing, so they are removed here.
        /// </summary>
        internal static void Show(Transform panel, GameObject target, bool forGamepad)
        {
            foreach (DeviceFamilyVisibilityToggler toggler in panel.GetComponents<DeviceFamilyVisibilityToggler>())
            {
                Object togglerTarget = new SerializedObject(toggler).FindProperty("targetUIGameObject").objectReferenceValue;
                if (togglerTarget == target)
                {
                    return;
                }
                if (togglerTarget == null)
                {
                    Undo.DestroyObjectImmediate(toggler);
                }
            }
            DeviceFamilyVisibilityToggler added = Undo.AddComponent<DeviceFamilyVisibilityToggler>(panel.gameObject);
            SerializedObject data = new SerializedObject(added);
            data.FindProperty("targetUIGameObject").objectReferenceValue = target;
            SerializedProperty families = data.FindProperty("visibleForDevices");
            List<DeviceFamily> shown = FamiliesFor(forGamepad);
            families.arraySize = shown.Count;
            for (int index = 0; index < shown.Count; index++)
            {
                families.GetArrayElementAtIndex(index).enumValueIndex = (int)shown[index];
            }
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
