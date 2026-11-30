namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The directive names the engine itself draws, so every module's pages may use them. A module adds its own names
    /// beside these in <see cref="DocsModuleSettings.KnownDirectives"/>.
    /// </summary>
    #if UNITY_7000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class DocsCoreDirectives
    {
        public static readonly string[] Names =
        {
            "level", "action", "done-when", "marks", "layout", "type-header", "members", "locate", "decision", "adr-list"
        };
    }
}
