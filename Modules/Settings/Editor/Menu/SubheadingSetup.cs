using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Adds the small subheading above the first Row of a Setting that has [SettingSubheading]. The label is a copy of the
    /// Row's own label, so it has the font and colour of the game's Rows. Safe to run again: each subheading is made once.
    /// </summary>
    internal static class SubheadingSetup
    {
        // The accent orange of the description panel's title, so a subheading reads as a heading and not as a Row.
        private static readonly Color ACCENT = new Color(0.91372555f, 0.59607846f, 0.1137255f, 1.0f);
        private const float SIZE_FACTOR = 1.15f;

        internal static void EnsureAbove(Transform panel, ISettingBackend setting, MonoBehaviour rowTemplate, int insertIndex)
        {
            SettingSubheadingAttribute subheading = setting.GetType().GetCustomAttribute<SettingSubheadingAttribute>(false);
            if (subheading == null || string.IsNullOrEmpty(subheading.Text))
            {
                return;
            }
            string labelName = "[Subheading " + subheading.Text + "]";
            GameObject label = DeviceRowSetup.FindLabel(rowTemplate.transform);
            if (label == null)
            {
                return;
            }
            Transform existing = panel.Find(labelName);
            if (existing != null)
            {
                // Made by an earlier run: give it the current look, sized from the Row's own label so it never compounds.
                ApplyLook(existing.gameObject, label);
                return;
            }
            GameObject header = Object.Instantiate(label, panel);
            Undo.RegisterCreatedObjectUndo(header, "Fill Rows");
            header.name = labelName;
            header.SetActive(true);
            DeviceRowSetup.SetText(header, subheading.Text);
            ApplyLook(header, label);
            header.AddComponent<SettingsSubheading>();
            header.transform.SetSiblingIndex(insertIndex);
        }

        // Accent colour and about 15% bigger than the Row's label.
        internal static void ApplyLook(GameObject header, GameObject rowLabel)
        {
            float rowSize = ReadSize(rowLabel);
            foreach (MonoBehaviour behaviour in header.GetComponents<MonoBehaviour>())
            {
                SerializedObject data = new SerializedObject(behaviour);
                SerializedProperty color = data.FindProperty("m_fontColor");
                if (color == null)
                {
                    continue;
                }
                color.colorValue = ACCENT;
                SerializedProperty color32 = data.FindProperty("m_fontColor32");
                if (color32 != null)
                {
                    color32.colorValue = ACCENT;
                }
                if (rowSize > 0.0f)
                {
                    data.FindProperty("m_fontSize").floatValue = rowSize * SIZE_FACTOR;
                    SerializedProperty baseSize = data.FindProperty("m_fontSizeBase");
                    if (baseSize != null)
                    {
                        baseSize.floatValue = rowSize * SIZE_FACTOR;
                    }
                }
                data.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static float ReadSize(GameObject label)
        {
            foreach (MonoBehaviour behaviour in label.GetComponents<MonoBehaviour>())
            {
                SerializedProperty size = new SerializedObject(behaviour).FindProperty("m_fontSize");
                if (size != null)
                {
                    return size.floatValue;
                }
            }
            return 0.0f;
        }
    }
}
