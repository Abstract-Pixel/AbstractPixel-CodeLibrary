namespace AbstractPixel.Settings.Editor
{
    /// <summary>The second Registry that Make a copy made, and the warning to show about Preloaded Assets.</summary>
    internal class RegistryCopyResult
    {
        internal string Path;
        /// <summary>True when the original Registry is in Preloaded Assets, so a build still finds the original.</summary>
        internal bool PreloadedStillPointsAtOriginal;
        internal string Warning;
    }
}
