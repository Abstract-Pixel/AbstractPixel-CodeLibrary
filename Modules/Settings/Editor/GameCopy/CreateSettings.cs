using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Create Settings: makes the Game Copy in a folder (or finds the one already made, by either onboarding). The Ultra
    /// quality level is added later, by the setup's Ultra step, and only when Graphics Preset is picked.
    /// </summary>
    internal static class CreateSettings
    {
        /// <summary>Makes or finds the Game Copy. Shows nothing: the setup window's pages say what was made.</summary>
        internal static CreateSettingsResult Make(string folder)
        {
            GameCopy copy = GameCopyMaker.Make(folder);
            AssetDatabase.SaveAssets();
            SettingsService.NotifySettingsProviderChanged();
            return new CreateSettingsResult(copy, null);
        }
    }
}
