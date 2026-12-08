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
        internal static void EnsureAbove(Transform panel, ISettingBackend setting, MonoBehaviour rowTemplate, int insertIndex)
        {
            SettingSubheadingAttribute subheading = setting.GetType().GetCustomAttribute<SettingSubheadingAttribute>(false);
            if (subheading == null || string.IsNullOrEmpty(subheading.Text))
            {
                return;
            }
            string labelName = "[Subheading " + subheading.Text + "]";
            if (panel.Find(labelName) != null)
            {
                return;
            }
            GameObject label = DeviceRowSetup.FindLabel(rowTemplate.transform);
            if (label == null)
            {
                return;
            }
            GameObject header = Object.Instantiate(label, panel);
            Undo.RegisterCreatedObjectUndo(header, "Fill Rows");
            header.name = labelName;
            header.SetActive(true);
            DeviceRowSetup.SetText(header, subheading.Text);
            header.AddComponent<SettingsSubheading>();
            header.transform.SetSiblingIndex(insertIndex);
        }
    }
}
