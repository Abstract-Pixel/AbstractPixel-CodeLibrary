using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// The scene system setup window, on the shared onboarding base like the Save System's: a welcome screen, then one page
    /// per question with a steps list and a live preview on the left. A project that is set up already is a run again: only
    /// Opening Scenes and All set show, the other steps are ticked and locked.
    /// </summary>
    public class SceneSystemOnboardingWindow : OnboardingWindowBase<SceneOnboardingContext>
    {
        /// <summary>The menu item that opens the setup window.</summary>
        public const string MenuPath = "Tools/External Project Tools/Scene System/Set Up Scene System";

        internal const string TemplateFolder = "Packages/com.abstractpixel.library/Modules/SceneManagement/Editor/Onboarding/Pages/";

        /// <summary>Opens the window: every step in a new project, or Opening Scenes and All set once the project is set up.</summary>
        [MenuItem(MenuPath)]
        public static void Open()
        {
            ShowWindow<SceneSystemOnboardingWindow>("Set up the scene system");
        }

        // The "?" in the tab bar. Unity calls this by reflection.
        private void ShowButton(Rect _position)
        {
            SceneSystemHelp.TabBarButton(_position, SceneSystemDocTopics.SetupWindow);
        }

        protected override string ModuleName
        {
            get { return "Scene System"; }
        }

        protected override string PageFolder
        {
            get { return TemplateFolder; }
        }

        protected override bool UseStepsRail
        {
            get { return true; }
        }

        protected override OnboardingOpenOnce CreateOpenOnce()
        {
            return SceneSystemOnboardingAutoOpen.OpenOnce;
        }

        protected override OnboardingWelcome CreateWelcome()
        {
            return new OnboardingWelcome("Let's set up scenes for this project. It takes a minute, and you can change everything later in Project Settings.");
        }

        protected override Color? CreatePillAccent()
        {
            return SceneSystemBranding.Accent;
        }

        protected override Color? CreateWindowAccent()
        {
            return SceneSystemBranding.Accent;
        }

        protected override SceneOnboardingContext CreateContext()
        {
            SceneOnboardingContext context = new SceneOnboardingContext();
            context.Settings = SceneSystemSettingsAssets.Find();
            context.RunAgain = context.Settings != null;
            context.MigrationPlan = SceneSystemSetup.MigrationPlanFor(SceneGroupAssets.FindAll());
            return context;
        }

        protected override List<OnboardingPage<SceneOnboardingContext>> CreatePages()
        {
            List<OnboardingPage<SceneOnboardingContext>> pages = new List<OnboardingPage<SceneOnboardingContext>>();
            pages.Add(new SceneFolderPage());
            pages.Add(new SceneNewScenesPage());
            pages.Add(new SceneLaunchScenePage());
            pages.Add(new SceneLoadingScenePage());
            pages.Add(new SceneSetsPage());
            pages.Add(new SceneOpeningScenesPage());
            pages.Add(new SceneReadyPage());
            pages.Add(new SceneAllSetPage());
            return pages;
        }
    }
}
