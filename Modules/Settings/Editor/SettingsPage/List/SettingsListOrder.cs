using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Moves a Setting inside its Category in the Registry. The Registry order is also the order of the Rows in the
    /// menu, so there is only one order to keep. Recorded with Undo; the asset is marked dirty.
    /// </summary>
    internal static class SettingsListOrder
    {
        internal static void Move(SettingsRegistry registry, int groupIndex, int fromIndex, int toIndex)
        {
            using (SerializedObject registryData = new SerializedObject(registry))
            {
                SerializedProperty settings = registryData.FindProperty(SettingsListPath(groupIndex));
                if (settings == null || !IsInside(fromIndex, settings) || !IsInside(toIndex, settings) || fromIndex == toIndex)
                {
                    return;
                }
                settings.MoveArrayElement(fromIndex, toIndex);
                Undo.SetCurrentGroupName("Move Setting");
                registryData.ApplyModifiedProperties();
            }
        }

        internal static string SettingsListPath(int groupIndex)
        {
            return "AllSettingsList.Array.data[" + groupIndex + "].Settings.List";
        }

        private static bool IsInside(int index, SerializedProperty list)
        {
            return index >= 0 && index < list.arraySize;
        }
    }
}
