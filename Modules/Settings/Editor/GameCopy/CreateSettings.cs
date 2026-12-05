using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Create Settings: makes the Game Copy in a folder (or finds the one already made, by either onboarding) and adds an
    /// Ultra quality level if missing. The Settings setup window runs it; the Settings Page opens that window.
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

        /// <summary>
        /// What was made and what is left, in plain lines. <paramref name="rowsFilled"/> is true once the setup window's
        /// Fill Rows step ran, so the next steps never ask for something already done.
        /// </summary>
        internal static string Summary(CreateSettingsResult result, bool rowsFilled)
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
            if (rowsFilled == false)
            {
                lines.Add("Next: press Fill Rows on each tab panel of the menu.");
            }
            if (copy.MadeByGameManagement)
            {
                lines.Add("Game management already uses this menu as its Settings screen, so it is in your scene flow.");
            }
            else
            {
                lines.Add("Next: put the Settings Menu under your Canvas, or let game management's setup use it as its Settings screen; it will not make a second one.");
            }
            lines.Add("Rebinding: the menu's Controls tab is left empty. Put your rebinding UI under its \"Controls Content\" object.");
            return string.Join("\n", lines);
        }
    }
}
