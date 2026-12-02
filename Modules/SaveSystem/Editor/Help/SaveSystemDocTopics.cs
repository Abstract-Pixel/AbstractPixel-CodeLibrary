namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// Topic ids that save system code opens with <see cref="SaveSystemDocs.Open"/>. An id is the page path under Pages/
    /// without ".md", then "#" and the heading's slug. Ids never change once code uses them; a test checks each one resolves.
    /// </summary>
    public static class SaveSystemDocTopics
    {
        public const string Home = "home";

        // The guide pages.
        public const string QuickStart = "guide/quick-start";
        public const string SetUpAProject = "guide/set-up-a-project";
        public const string WhatIsSavedWhere = "guide/what-is-saved-where";
        public const string SaveData = "guide/save-data";
        public const string SaveObjects = "guide/save-objects";
        public const string SaveSlots = "guide/save-slots";
        public const string SaveFiles = "guide/save-files";
        public const string WholeFiles = "guide/whole-files";
        public const string CustomData = "guide/custom-data";
        public const string Events = "guide/events";
        public const string Debug = "guide/debug";
        public const string RemoveForGood = "guide/remove-for-good";
        public const string Migration = "guide/migration";
        public const string FileFormat = "guide/file-format";
        public const string Platforms = "guide/platforms";

        // The reference pages.
        public const string Problems = "reference/problems";
        public const string Glossary = "reference/glossary";

        // Windows and inspectors.
        public const string SavedObjectsWindow = "guide/debug#saved-objects";

        /// <summary>The page for a type in the API section, for example "api/SaveTransform".</summary>
        public static string ApiPage(string _typeName)
        {
            return "api/" + _typeName.ToLowerInvariant();
        }
    }
}
