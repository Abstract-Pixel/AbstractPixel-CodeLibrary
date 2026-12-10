namespace AbstractPixel.Core.Editor
{
    /// <summary>
    /// A module that can make a Settings screen for the game. Lets game management's onboarding use the Settings
    /// module's menu without either module referencing the other: onboarding finds an implementation with TypeCache.
    /// An implementation needs a public parameterless constructor.
    /// </summary>
    public interface ISettingsScreenMaker
    {
        /// <summary>
        /// Makes the Settings screen in <paramref name="folder"/> (an Assets path), or finds the one already made under
        /// <paramref name="searchFolders"/>. Onboarding passes all of Assets; its tests pass only their own temporary folder,
        /// so a game's real Settings screen does not change their result.
        /// Returns the Assets path of the menu prefab, whose root holds one child named Content with a "Back Button" inside.
        /// </summary>
        string MakeSettingsScreen(string folder, string[] searchFolders);

        /// <summary>
        /// The Assets path of the Settings screen already in the project (made by either onboarding), or null.
        /// Lets onboarding offer the existing menu instead of making a second one.
        /// </summary>
        string FindSettingsScreen();
    }
}
