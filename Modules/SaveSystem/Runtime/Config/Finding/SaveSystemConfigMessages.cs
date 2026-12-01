namespace AbstractPixel.SaveSystem
{
    /// <summary>The words the save system uses when it finds no config, so every message tells the developer the same fix.</summary>
    internal static class SaveSystemConfigMessages
    {
        /// <summary>The fix, in one sentence: where the config must be and the call that moves an old one.</summary>
        internal const string HowToGetOne = "The save system config can be in any folder under Assets, and it is kept in Player Settings > Preloaded Assets. "
            + "If your config is still in a Resources folder, move it by calling AbstractPixel.SaveSystem.Editor.SaveSystemConfigAssets.MoveOutOfResources() from the Editor. "
            + "If you have none, create one by calling AbstractPixel.SaveSystem.Editor.SaveSystemConfigCreator.CreateConfig() from the Editor.";

        /// <summary>Information, not an error: a game that does not save has no config.</summary>
        internal static readonly string NoConfigFound = "[SaveSystem] No save system config was found, so saving is off and every save system call does nothing. " + HowToGetOne;
    }
}
