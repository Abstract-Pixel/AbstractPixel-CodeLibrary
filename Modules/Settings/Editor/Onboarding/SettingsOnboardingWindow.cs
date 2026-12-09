using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Settings setup window: pick the folder (Create Settings), what was made, which Settings, Ultra, where the menu goes,
    /// the menu inputs, scene setup, the Save System and a last page. Once a Game Copy exists (made by this window or by game management's) it is a run again:
    /// the folder step shows ticked and locked.
    /// </summary>
    public class SettingsOnboardingWindow : OnboardingWindowBase<SettingsOnboardingContext>
    {
        /// <summary>The menu item that opens the setup window.</summary>
        public const string MENU_PATH = "Tools/External Project Tools/Settings/Set Up Settings";

        internal const string TEMPLATE_FOLDER = "Packages/com.abstractpixel.library/Modules/Settings/Editor/Onboarding/Pages/";
        internal const string DEFAULT_FOLDER = "Assets/Settings";

        [MenuItem(MENU_PATH)]
        public static void Open()
        {
            ShowWindow<SettingsOnboardingWindow>("Set up Settings");
        }

        protected override string ModuleName
        {
            get { return "Settings"; }
        }

        protected override string PageFolder
        {
            get { return TEMPLATE_FOLDER; }
        }

        protected override bool UseStepsRail
        {
            get { return true; }
        }

        protected override UnityEngine.Color? CreatePillAccent()
        {
            return SettingsEditorColors.Accent;
        }

        protected override UnityEngine.Color? CreateWindowAccent()
        {
            return SettingsEditorColors.Accent;
        }

        protected override OnboardingWelcome CreateWelcome()
        {
            return new OnboardingWelcome("Give your game a Settings menu (graphics, audio, controls) in a few clicks.");
        }

        protected override OnboardingOpenOnce CreateOpenOnce()
        {
            return SettingsOnboardingAutoOpen.OpenOnce;
        }

        protected override SettingsOnboardingContext CreateContext()
        {
            SettingsOnboardingContext context = new SettingsOnboardingContext();
            GameCopy existing = GameCopyMaker.FindAnywhere();
            context.RunAgain = existing != null;
            context.Folder = existing == null ? DEFAULT_FOLDER : System.IO.Path.GetDirectoryName(existing.MenuPath).Replace('\\', '/');
            if (existing != null)
            {
                context.Result = new CreateSettingsResult(existing, null);
                context.Menu.GameManagementOpensMenu = existing.MadeByGameManagement;
                context.SetUpScenesOnSave = SceneSetupSwitch.SetUpOnSave;
            }
            return context;
        }

        protected override string SaveChoices(SettingsOnboardingContext _context)
        {
            return SettingsResumeChoices.Write(_context);
        }

        protected override void RestoreChoices(SettingsOnboardingContext _context, string _choices)
        {
            SettingsResumeChoices.Read(_choices, _context, () => BuildChoices(_context));
        }

        protected override List<OnboardingChainLink> CreateChain(SettingsOnboardingContext _context)
        {
            return SettingsSetupChain.Links(_context.Menu.GameManagementOpensMenu, SettingsNeighbours.SaveSystemIsSetUp(), SettingsNeighbours.GameManagementIsSetUp(), _context.OnLastPage);
        }

        // After a reload the picker has not been shown again, so its lines are rebuilt from the Registry.
        private static List<SettingChoice> BuildChoices(SettingsOnboardingContext _context)
        {
            if (_context.Result == null)
            {
                return null;
            }
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(_context.Result.Copy.RegistryPath);
            return registry == null ? null : SettingsPicker.Choices(registry);
        }

        protected override List<OnboardingPage<SettingsOnboardingContext>> CreatePages()
        {
            List<OnboardingPage<SettingsOnboardingContext>> pages = new List<OnboardingPage<SettingsOnboardingContext>>();
            pages.Add(new SettingsFolderPage());
            pages.Add(new SettingsMadePage());
            pages.Add(new SettingsPickerPage());
            pages.Add(new SettingsUltraPage());
            pages.Add(new SettingsMenuGoesPage());
            pages.Add(new SettingsInputPage());
            pages.Add(new SettingsSceneSetupPage());
            pages.Add(new SettingsRequiredSetupsPage());
            pages.Add(new SettingsAllSetPage());
            return pages;
        }
    }
}
