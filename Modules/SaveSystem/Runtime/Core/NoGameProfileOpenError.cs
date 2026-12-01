using System.Linq;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// The one error for "game code saved while no game profile is open". It names the setting that fixes it for
    /// most games and where to find that setting. Only calls from game code log it; the automatic saves stay quiet.
    /// </summary>
    internal static class NoGameProfileOpenError
    {
        /// <summary>For <c>SaveActions.SaveAll</c>: logs the error only when a registered object needs a game profile and none is open.</summary>
        public static void LogIfSaveAllHasGameProfileDataButNoneIsOpen(SaveSession session)
        {
            bool hasGameProfileData = session.SavedObjects.AllEntries.Any(entry => entry.Location != SaveLocation.Global);
            if (hasGameProfileData && session.ProfileManager.CurrentGameProfileId == null)
            {
                LogNoGameProfileOpen("SaveAll");
            }
        }

        /// <param name="whatWasAsked">What was asked, such as "SaveAll" or "Saving the save file 'Game'".</param>
        public static void LogNoGameProfileOpen(string whatWasAsked)
        {
            SaveLog.Error($"[SaveSystem] {whatWasAsked} has data that lives in a game profile, but no game profile is open, so that data was not saved. Set 'Startup Policy' to 'Auto Set Up' in the save system config (Tools > External Project Tools > Save System > Create Config selects it), or open a game profile first, for example SaveActions.GameProfiles.CreateNew().Open().");
        }
    }
}
