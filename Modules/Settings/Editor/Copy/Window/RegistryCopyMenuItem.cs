using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The right-click entry on a Settings Registry in the Project window: opens the Make a copy window for it.</summary>
    internal static class RegistryCopyMenuItem
    {
        private const string MENU_PATH = "Assets/Settings/Make a copy of this Registry";

        [MenuItem(MENU_PATH, true)]
        private static bool CanCopyRegistry()
        {
            return Selection.activeObject is SettingsRegistry;
        }

        [MenuItem(MENU_PATH, false, 2000)]
        private static void CopyRegistry()
        {
            CopyRequest request = new CopyRequest();
            request.Kind = CopyKind.Registry;
            request.SourcePath = AssetDatabase.GetAssetPath(Selection.activeObject);
            MakeCopyWindow.Open(request);
        }
    }
}
