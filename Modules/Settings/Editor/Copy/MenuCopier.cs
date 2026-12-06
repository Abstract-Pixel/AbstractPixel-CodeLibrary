using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Makes real copies (not prefab variants) of a settings menu or of one Row type, in a folder the developer picks.
    /// A copy never replaces a file that is already there: a second copy with the same name gets a new name.
    /// </summary>
    internal static class MenuCopier
    {
        private static readonly string[] ROW_SLOTS = { "floatSliderRow", "intSliderRow", "dropdownRow", "toggleRow" };

        /// <summary>Copies the menu prefab. Its Row slots keep pointing at the same Rows as the menu it came from.</summary>
        internal static string CopyMenu(string menuPath, string folder, string name)
        {
            return CopyPrefab(menuPath, folder, name);
        }

        /// <summary>
        /// Copies one Row prefab. When <paramref name="menuPath"/> is given, the Row slot of that menu that held the
        /// original Row now holds the copy, so Fill Rows uses it.
        /// </summary>
        internal static string CopyRow(string rowPath, string folder, string name, string menuPath)
        {
            string copyPath = CopyPrefab(rowPath, folder, name);
            if (string.IsNullOrEmpty(menuPath) == false)
            {
                PutCopyInSlot(menuPath, rowPath, copyPath);
            }
            return copyPath;
        }

        private static string CopyPrefab(string sourcePath, string folder, string name)
        {
            string wanted = folder + "/" + name + ".prefab";
            string path = AssetDatabase.GenerateUniqueAssetPath(wanted);
            if (AssetDatabase.CopyAsset(sourcePath, path) == false)
            {
                throw new System.InvalidOperationException($"Make a copy could not copy '{sourcePath}' to '{path}'. Check that the folder exists and is inside Assets, then try again.");
            }
            return path;
        }

        // Edits the prefab asset's own component, so the prefab keeps every internal ID.
        private static void PutCopyInSlot(string menuPath, string originalRowPath, string copyPath)
        {
            SettingsMenuRows slots = AssetDatabase.LoadAssetAtPath<GameObject>(menuPath).GetComponent<SettingsMenuRows>();
            GameObject copy = AssetDatabase.LoadAssetAtPath<GameObject>(copyPath);
            SerializedObject data = new SerializedObject(slots);
            foreach (string slotName in ROW_SLOTS)
            {
                SerializedProperty slot = data.FindProperty(slotName);
                Component current = slot.objectReferenceValue as Component;
                if (current != null && AssetDatabase.GetAssetPath(current) == originalRowPath)
                {
                    slot.objectReferenceValue = copy.GetComponent(current.GetType());
                }
            }
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(slots);
            AssetDatabase.SaveAssets();
        }
    }
}
