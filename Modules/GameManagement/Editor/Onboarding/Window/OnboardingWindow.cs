using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The setup window. A project with no settings sees seven pages; a project that has them (a run again) sees four, starting at
    /// "Which menus?", with the menus it already has ticked and locked. Nothing is made until "Set up" on the Ready page.
    /// </summary>
    public class OnboardingWindow : OnboardingWindowBase<OnboardingContext>
    {
        /// <summary>The menu item that opens the setup window.</summary>
        public const string MenuPath = "Tools/External Project Tools/Game Management/Set Up Game Management";

        internal const string TemplateFolder = "Packages/com.abstractpixel.library/Modules/GameManagement/Editor/Onboarding/Window/Pages/";

        /// <summary>Opens the window: the full set-up in a new project, or "Which menus?" onward once settings exist.</summary>
        [MenuItem(MenuPath)]
        public static void Open()
        {
            ShowWindow<OnboardingWindow>("Set up Game Management");
        }

        /// <summary>The name in the pill under the logo.</summary>
        protected override string ModuleName
        {
            get { return "Game Management"; }
        }

        /// <summary>Where the page templates are.</summary>
        protected override string PageFolder
        {
            get { return TemplateFolder; }
        }

        /// <summary>The same steps list on the left as the Settings and Save System windows.</summary>
        protected override bool UseStepsRail
        {
            get { return true; }
        }

        /// <summary>A controller in the pill, since Game Management is about how the game plays.</summary>
        protected override VisualElement CreatePillIcon()
        {
            return new GamepadIcon(GameManagementBranding.Accent, 16);
        }

        /// <summary>The same teal as the Game Management docs.</summary>
        protected override Color? CreatePillAccent()
        {
            return GameManagementBranding.Accent;
        }

        /// <summary>The window's accent colour (step dots, buttons): the same teal as the pill.</summary>
        protected override Color? CreateWindowAccent()
        {
            return GameManagementBranding.Accent;
        }

        /// <summary>Reads the project: settings that exist already make this a run again.</summary>
        protected override OnboardingContext CreateContext()
        {
            GameManagementSettings settings = GameManagementSettingsAssets.FindProjectSettings();
            bool settingsExist = settings != null && settings.Catalog != null;
            OnboardingContext context = new OnboardingContext();
            context.RunAgain = settingsExist;
            context.Choices = settingsExist ? OnboardingChoices.ForExistingSettings(settings) : new OnboardingChoices();
            AbstractPixel.Core.Editor.ISettingsScreenMaker screenMaker = SettingsScreenHook.Find();
            context.Choices.SettingsModuleFound = screenMaker != null;
            context.Choices.ExistingSettingsMenuPath = screenMaker == null ? null : screenMaker.FindSettingsScreen();
            context.Folder = settingsExist ? System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(settings)).Replace('\\', '/') : OnboardingChoices.CleanFolder(context.Choices.SettingsFolder);
            context.PlayExists = settingsExist && OnboardingStateMaker.FindListed(settings.Catalog, OnboardingMenuInfo.PlayStateName) != null;
            return context;
        }

        /// <summary>All seven pages; a run again skips welcome, folder and input.</summary>
        protected override List<OnboardingPage<OnboardingContext>> CreatePages()
        {
            List<OnboardingPage<OnboardingContext>> pages = new List<OnboardingPage<OnboardingContext>>();
            pages.Add(new OnboardingWelcomePage());
            pages.Add(new OnboardingFolderPage());
            pages.Add(new OnboardingMenusPage());
            pages.Add(new OnboardingPathsPage());
            pages.Add(new OnboardingInputPage());
            pages.Add(new OnboardingReadyPage());
            pages.Add(new OnboardingAllSetPage());
            return pages;
        }
    }
}
