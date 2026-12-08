using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// The save setup window: five steps (create the config, save files, autosave, readable files, done) with a steps list and a
    /// live preview on the left. A project that has a config already is a run again: the config step shows ticked and locked.
    /// </summary>
    public class SaveOnboardingWindow : OnboardingWindowBase<SaveOnboardingContext>
    {
        /// <summary>The menu item that opens the setup window.</summary>
        public const string MenuPath = "Tools/External Project Tools/Save System/Set Up Save System";

        internal const string TemplateFolder = "Packages/com.abstractpixel.library/Modules/SaveSystem/Editor/Onboarding/Pages/";

        /// <summary>Opens the window: all five steps in a new project, or from "Save files" on once a config exists.</summary>
        [MenuItem(MenuPath)]
        public static void Open()
        {
            ShowWindow<SaveOnboardingWindow>("Set up Save System");
        }

        protected override string ModuleName
        {
            get { return "Save System"; }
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
            return SaveOnboardingAutoOpen.OpenOnce;
        }

        protected override OnboardingWelcome CreateWelcome()
        {
            return new OnboardingWelcome("Save your players' progress in a few clicks. This takes about a minute.");
        }

        protected override VisualElement CreatePillIcon()
        {
            return new FloppyDiskIcon(SaveSystemBranding.Accent, 14);
        }

        protected override Color? CreatePillAccent()
        {
            return SaveSystemBranding.Accent;
        }

        protected override SaveOnboardingContext CreateContext()
        {
            SaveOnboardingContext context = new SaveOnboardingContext();
            context.Config = SaveSystemConfigFinder.FindInProject();
            context.RunAgain = context.Config != null;
            string folder = context.RunAgain ? System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(context.Config)) : SaveSystemConfigFinder.DefaultFolder;
            context.Folder = SaveConfigFolderCheck.Clean(folder);
            return context;
        }

        protected override List<OnboardingPage<SaveOnboardingContext>> CreatePages()
        {
            List<OnboardingPage<SaveOnboardingContext>> pages = new List<OnboardingPage<SaveOnboardingContext>>();
            pages.Add(new SaveConfigPage());
            pages.Add(new SaveFilesPage());
            pages.Add(new SaveAutosavePage());
            pages.Add(new SaveFormatPage());
            pages.Add(new SaveAllSetPage());
            return pages;
        }
    }
}
