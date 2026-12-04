using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Create Settings button (Settings onboarding): asks for a folder, makes the Game Copy there, adds an Ultra
    /// quality level if missing, and says on its last page what it did and what is left.
    /// </summary>
    internal static class CreateSettings
    {
        private const string TITLE = "Create Settings";

        internal static void AskForFolderAndMake()
        {
            GameCopy existing = GameCopyMaker.FindAnywhere();
            if (existing != null)
            {
                ShowExisting(existing);
                return;
            }
            string picked = EditorUtility.SaveFolderPanel("Create Settings: pick the folder for your Settings", "Assets", "Settings");
            if (string.IsNullOrEmpty(picked))
            {
                return;
            }
            string folder = ToAssetsPath(picked);
            if (folder == null)
            {
                EditorUtility.DisplayDialog(TITLE, "Pick a folder inside this project's Assets folder. Nothing was made.", "OK");
                return;
            }
            MakeInto(folder);
        }

        internal static void MakeInto(string folder)
        {
            GameCopy copy = GameCopyMaker.Make(folder);
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(copy.RegistryPath);
            string ultra = registry == null ? null : UltraQualityLevel.AddWhereMissing(registry);
            AssetDatabase.SaveAssets();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(copy.MenuPath);
            SettingsService.NotifySettingsProviderChanged();
            EditorUtility.DisplayDialog(TITLE, LastPage(copy, ultra), "OK");
        }

        // Either onboarding may have made the Game Copy already: say who, add Ultra if missing, offer Select, copy nothing.
        private static void ShowExisting(GameCopy existing)
        {
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(existing.RegistryPath);
            string ultra = registry == null ? null : UltraQualityLevel.AddWhereMissing(registry);
            AssetDatabase.SaveAssets();
            string madeBy = existing.MadeByGameManagement ? "by game management onboarding" : "by Create Settings";
            string message = "Settings is already set up, " + madeBy + ": " + existing.MenuPath + "\nNothing new was copied.\n"
                + (ultra ?? "Ultra was already a quality level.");
            if (EditorUtility.DisplayDialog(TITLE, message, "Select", "Close"))
            {
                Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(existing.MenuPath);
                EditorGUIUtility.PingObject(Selection.activeObject);
            }
        }

        private static string LastPage(GameCopy copy, string ultra)
        {
            List<string> lines = new List<string>();
            if (copy.WasAlreadyThere)
            {
                lines.Add("Settings is already set up, so nothing new was made: " + copy.MenuPath);
            }
            else
            {
                lines.Add("Made your Settings: the Registry, the menu, its Rows and the description panel, in " + Path.GetDirectoryName(copy.MenuPath).Replace('\\', '/') + ".");
                lines.Add("The Registry is in Preloaded Assets, so the game finds it.");
            }
            lines.Add(ultra ?? "Ultra was already a quality level.");
            lines.Add("");
            lines.Add("Next: put the Settings Menu under your Canvas and press Fill Rows on each tab panel.");
            lines.Add("Game management's setup can use this menu as its Settings screen; it will not make a second one.");
            return string.Join("\n", lines);
        }

        private static string ToAssetsPath(string absolutePath)
        {
            string assets = Application.dataPath.Replace('\\', '/');
            string path = absolutePath.Replace('\\', '/');
            if (path == assets)
            {
                return "Assets";
            }
            if (path.StartsWith(assets + "/") == false)
            {
                return null;
            }
            return "Assets" + path.Substring(assets.Length);
        }
    }
}
