namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// Topic ids that code opens with <see cref="GameManagementDocs.Open"/>. An id is the page path under Pages/ without
    /// ".md", then "#" and the heading's slug. Ids never change once code uses them; a test checks each one resolves.
    /// </summary>
    public static class GameManagementDocTopics
    {
        public const string Home = "home";

        // The guide pages.
        public const string GetStarted = "guide/get-started";
        public const string Concepts = "guide/concepts";
        public const string SetUpAGame = "guide/set-up-a-game";
        public const string Requesters = "guide/requesters";
        public const string Reactors = "guide/reactors";
        public const string Debugger = "guide/debugger";
        public const string Troubleshooting = "guide/troubleshooting";

        // The reference pages and the API section.
        public const string FindAProblem = "reference/find-a-problem";
        public const string Glossary = "reference/glossary";
        public const string ApiDailyApi = "api/daily-api";

        // Project Settings > Abstract Pixel > Game Management: the page and its five cards.
        public const string SettingsPage = "guide/set-up-a-game#the-project-settings-page";
        public const string SetupCard = "guide/set-up-a-game#setup-card";
        public const string StatesCard = "guide/set-up-a-game#states-card";
        public const string BetweenScenesCard = "guide/set-up-a-game#between-scenes-card";
        public const string InputCard = "guide/set-up-a-game#input-card";
        public const string DebuggerCard = "guide/set-up-a-game#debugger-card";

        // The setup window: its "Learn more" buttons.
        public const string OnboardingPaths = "guide/set-up-a-game#setup-paths";
        public const string OnboardingAllSet = "guide/set-up-a-game#menu-paths";

        // Inspectors and Preferences.
        public const string StateInspector = "guide/set-up-a-game#the-state-inspector";
        public const string Preferences = "guide/set-up-a-game#preferences";

        /// <summary>The page for a type in the API section, for example "api/gamestatemachine".</summary>
        public static string ApiPage(string _typeName)
        {
            return "api/" + _typeName.ToLowerInvariant();
        }

        /// <summary>The "Learn more" topic of a problem kind: its section in Find a problem.</summary>
        internal static string ForProblem(StateProblemKind _kind)
        {
            return FindAProblem + "#" + ProblemHeadings.SlugOf(_kind);
        }
    }
}
