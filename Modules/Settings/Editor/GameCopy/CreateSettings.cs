using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Create Settings: makes the Game Copy in a folder (or finds the one already made, by either onboarding) and adds an
    /// Ultra quality level if missing. The Settings setup window and the Settings Page share it, so both say the same thing.
    /// </summary>
    internal static class CreateSettings
    {
        /// <summary>Makes or finds the Game Copy and adds Ultra. Shows nothing: the caller shows <see cref="Summary"/>.</summary>
        internal static CreateSettingsResult Make(string folder)
        {
            GameCopy copy = GameCopyMaker.Make(folder);
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(copy.RegistryPath);
            string ultra = registry == null ? null : UltraQualityLevel.AddWhereMissing(registry);
            AssetDatabase.SaveAssets();
            SettingsService.NotifySettingsProviderChanged();
            return new CreateSettingsResult(copy, ultra);
        }

        /// <summary>What was made and what is left, in plain lines.</summary>
        internal static string Summary(CreateSettingsResult result)
        {
            GameCopy copy = result.Copy;
            List<string> lines = new List<string>();
            if (copy.WasAlreadyThere)
            {
                string madeBy = copy.MadeByGameManagement ? "by game management onboarding" : "by Settings setup";
                lines.Add("Settings is already set up, " + madeBy + ": " + copy.MenuPath);
                lines.Add("Nothing new was copied.");
            }
            else
            {
                lines.Add("Made your Settings: the Registry, the menu, its Rows and the description panel, in " + Path.GetDirectoryName(copy.MenuPath).Replace('\\', '/') + ".");
                lines.Add("The Registry is in Preloaded Assets, so the game finds it.");
            }
            lines.Add(result.UltraLine ?? "Ultra was already a quality level.");
            lines.Add("");
            lines.Add("Next: put the Settings Menu under your Canvas and press Fill Rows on each tab panel.");
            lines.Add("Game management's setup can use this menu as its Settings screen; it will not make a second one.");
            return string.Join("\n", lines);
        }
    }
}
