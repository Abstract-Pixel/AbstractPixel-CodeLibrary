using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.GameManagement.Documentation
{
    /// <summary>
    /// The Game Management documentation's settings for the shared docs engine, and the one set of engine services
    /// built from them. The other classes here are thin: they pass these values to the engine.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class GameManagementDocsModule
    {
        public const string LogPrefix = "[Game management documentation]";
        public const string WindowTitle = "Game Management documentation";

        private const string Library = "Packages/com.abstractpixel.library/";
        private const string Module = Library + "Modules/GameManagement/";
        public const string Pages = Module + "Editor/Documentation/Pages/";

        public static readonly DocsModule Instance = new DocsModule(CreateSettings());

        private static DocsModuleSettings CreateSettings()
        {
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.LibraryRoot = Library;
            settings.PagesRoot = Pages;
            settings.ContentsPath = Pages + "Contents.md";
            settings.GlossaryPath = Module + "GLOSSARY.md";
            settings.SourceFolders = new[] { Module };
            settings.LogPrefix = LogPrefix;
            settings.Title = WindowTitle;
            settings.IconName = DocsIcons.GameView;
            settings.Accent = AbstractPixel.GameManagement.Editor.GameManagementBranding.Accent;
            settings.PrefsKeyPrefix = "AbstractPixel.GameManagementDocs.";
            settings.ViewKeyPrefix = "gm-docs";
            settings.ReporterName = "Game Management";
            settings.TypeNamespaces = new[] { "AbstractPixel.GameManagement.", "AbstractPixel.GameManagement.Debugging." };
            settings.CategoryByPagePrefix.Add("api/", "API");
            return settings;
        }
    }
}
