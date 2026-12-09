using AbstractPixel.EditorModules.Onboarding;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 2: shows the files step 1 made, or found already made by either onboarding, one idea at a time.</summary>
    internal sealed class SettingsMadePage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "Your copies"; }
        }

        protected override string Intro
        {
            get { return "Step 1 copied the Settings files into your project. These are your game's own copies: change them freely, library updates never touch them."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            GameCopy copy = context.Result.Copy;
            if (copy.WasAlreadyThere)
            {
                string madeBy = copy.MadeByGameManagement ? "game management onboarding" : "Settings setup";
                body.Add(Line("Settings was already set up by " + madeBy + ", so nothing new was copied."));
            }
            body.Add(Subheading("Registry"));
            body.Add(Line("The list of every Setting in your game. It is in Player Settings > Preloaded Assets, so a build finds it in any folder."));
            OnboardingPreview.PathChip(body, copy.RegistryPath);
            body.Add(SelectButton("Select the Registry", copy.RegistryPath));
            body.Add(Subheading("Settings Menu"));
            body.Add(Line("The menu your players open, with its Rows and description panel."));
            OnboardingPreview.PathChip(body, copy.MenuPath);
            body.Add(SelectButton("Select the menu", copy.MenuPath));
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Registry:", false);
            PreviewPath(preview, context.Result.Copy.RegistryPath);
            PreviewLine(preview, "Menu:", false);
            PreviewPath(preview, context.Result.Copy.MenuPath);
        }
    }
}
