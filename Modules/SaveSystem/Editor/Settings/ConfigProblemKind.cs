namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>A way the project's save system config can be set up wrong. Each has a fix button on the settings page.</summary>
    internal enum ConfigProblemKind
    {
        NoConfig,
        InResources,
        TwoConfigs,
        NotPreloaded
    }
}
