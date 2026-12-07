using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.Settings.Documentation
{
    /// <summary>
    /// The Settings documentation's values for the shared docs engine, and the one set of engine services built from
    /// them. The other classes here are thin: they pass these values to the engine.
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class SettingsDocsModule
    {
        public const string LOG_PREFIX = "[Settings documentation]";
        public const string WINDOW_TITLE = "Settings documentation";
        public const string MENU_PATH = "Tools/External Project Tools/Settings/Open Settings Documentation";
        public const string HOME_TOPIC = "home";

        private const string LIBRARY_FOLDER = "Packages/com.abstractpixel.library/";
        private const string MODULE_FOLDER = LIBRARY_FOLDER + "Modules/Settings/";
        private const string PAGES_FOLDER = MODULE_FOLDER + "Editor/Documentation/Pages/";

        public static readonly DocsModule Instance = new DocsModule(CreateSettings());

        private static DocsModuleSettings CreateSettings()
        {
            DocsModuleSettings settings = new DocsModuleSettings();
            settings.LibraryRoot = LIBRARY_FOLDER;
            settings.PagesRoot = PAGES_FOLDER;
            settings.ContentsPath = PAGES_FOLDER + "Contents.md";
            settings.GlossaryPath = MODULE_FOLDER + "GLOSSARY.md";
            settings.SourceFolders = new[] { MODULE_FOLDER };
            settings.LogPrefix = LOG_PREFIX;
            settings.Title = WINDOW_TITLE;
            settings.IconName = DocsIcons.Settings;
            settings.Accent = AbstractPixel.Settings.Editor.SettingsEditorColors.Accent;
            settings.PrefsKeyPrefix = "AbstractPixel.SettingsDocs.";
            settings.ViewKeyPrefix = "settings-docs";
            settings.ReporterName = "Settings";
            settings.TypeNamespaces = new[] { "AbstractPixel.Settings." };
            return settings;
        }
    }
}
