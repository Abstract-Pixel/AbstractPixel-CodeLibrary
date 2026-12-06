namespace AbstractPixel.Settings.Editor
{
    /// <summary>What the Make a copy window is copying.</summary>
    internal enum CopyKind
    {
        Menu,
        RowType,
        Registry,
        /// <summary>A new Setting with its own Save Key, made from an existing one.</summary>
        Setting
    }
}
