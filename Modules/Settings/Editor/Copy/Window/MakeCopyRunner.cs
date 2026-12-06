using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Does what the Make a copy window asked, says what happened in the Console and selects the new asset.</summary>
    internal static class MakeCopyRunner
    {
        /// <summary>Returns the path of the copy. <paramref name="sourcePath"/> is the thing to copy (for a Row type, the Row picked in the window).</summary>
        internal static string Run(CopyRequest request, string sourcePath, string folder, string name)
        {
            string copyPath;
            string warning = null;
            switch (request.Kind)
            {
                case CopyKind.Menu:
                    copyPath = MenuCopier.CopyMenu(sourcePath, folder, name);
                    OwnLookCard.PickMenu(AssetDatabase.LoadAssetAtPath<GameObject>(copyPath));
                    break;
                case CopyKind.RowType:
                    copyPath = MenuCopier.CopyRow(sourcePath, folder, name, request.MenuPath);
                    break;
                default:
                    RegistryCopyResult registry = RegistryCopier.Copy(sourcePath, folder, name);
                    copyPath = registry.Path;
                    warning = registry.Warning;
                    break;
            }
            Object made = AssetDatabase.LoadAssetAtPath<Object>(copyPath);
            Selection.activeObject = made;
            EditorGUIUtility.PingObject(made);
            if (warning != null)
            {
                Debug.LogWarning("[Settings] Made a copy: " + copyPath + ". " + warning, made);
            }
            else
            {
                Debug.Log("[Settings] Made a copy: " + copyPath + ".", made);
            }
            return copyPath;
        }
    }
}
