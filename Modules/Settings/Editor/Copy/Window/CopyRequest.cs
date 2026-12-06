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
    }
}
