namespace AbstractPixel.Settings.Editor
{
    /// <summary>What the Make a copy window was opened for.</summary>
    internal class CopyRequest
    {
        internal CopyKind Kind;
        /// <summary>The menu prefab, the Row prefab or the Registry asset to copy. For a Row type the window lets the developer pick the Row.</summary>
        internal string SourcePath;
        /// <summary>For a Row type: the game's menu whose Row slot starts using the copy.</summary>
        internal string MenuPath;
        /// <summary>For a Setting: the Registry it lives in and its Save Key (its class name).</summary>
        internal string RegistryPath;
        internal string SettingSaveKey;
        /// <summary>For a Setting: what the player chose. False means "Change how it looks" (copy the Row), true means a new Setting.</summary>
        internal bool MakeNewSetting;
    }
}
