using AbstractPixel.Core.Editor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Lets game management's onboarding make its Settings screen from this module's menu (found by TypeCache).
    /// Copies only: the Ultra quality level belongs to Create Settings, not to game management's setup.
    /// </summary>
    internal class SettingsScreenMaker : ISettingsScreenMaker
    {
        public string MakeSettingsScreen(string folder, string[] searchFolders)
        {
            GameCopy copy = GameCopyMaker.Make(folder, searchFolders);
            if (copy.WasAlreadyThere == false)
            {
                GameCopyMaker.MarkMadeByGameManagement(copy);
            }
            return copy.MenuPath;
        }

        public string FindSettingsScreen()
        {
            GameCopy existing = GameCopyMaker.FindAnywhere();
            return existing == null ? null : existing.MenuPath;
        }
    }
}
