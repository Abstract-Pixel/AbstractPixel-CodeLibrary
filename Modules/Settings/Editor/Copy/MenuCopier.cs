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

        /// <summary>
        /// Copies the menu prefab. A Row slot that holds a Row from the library gets a copy of that Row in the same
        /// folder (one that is already there is reused), so a library update never changes the game's look. A Row the game
        /// already owns stays as it is.
        /// </summary>
        internal static string CopyMenu(string menuPath, string folder, string name)
        {
            string menuCopy = CopyPrefab(menuPath, folder, name);
            CopyLibraryRows(menuCopy, folder);
            return menuCopy;
        }

        private static void CopyLibraryRows(string menuPath, string folder)
        {
            SettingsMenuRows slots = AssetDatabase.LoadAssetAtPath<GameObject>(menuPath).GetComponent<SettingsMenuRows>();
            SerializedObject data = new SerializedObject(slots);
            foreach (string slotName in ROW_SLOTS)
            {
                SerializedProperty slot = data.FindProperty(slotName);
                Component current = slot.objectReferenceValue as Component;
                string currentPath = current == null ? null : AssetDatabase.GetAssetPath(current);
                if (currentPath == null || currentPath.StartsWith("Assets/"))
                {
                    continue;
                }
                GameObject rowCopy = AssetDatabase.LoadAssetAtPath<GameObject>(RowCopyIn(currentPath, folder));
                slot.objectReferenceValue = rowCopy.GetComponent(current.GetType());
            }
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(slots);
            AssetDatabase.SaveAssets();
        }

        // Reuses a Row copy that is already in the folder with the library Row's name; otherwise makes it. Never overwrites.
        private static string RowCopyIn(string libraryRowPath, string folder)
        {
            string wanted = folder + "/" + System.IO.Path.GetFileName(libraryRowPath);
            if (AssetDatabase.LoadAssetAtPath<GameObject>(wanted) != null)
            {
                return wanted;
            }
            return CopyPrefab(libraryRowPath, folder, System.IO.Path.GetFileNameWithoutExtension(libraryRowPath));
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
