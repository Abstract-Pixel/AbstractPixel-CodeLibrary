using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 2: the Registry and the Game Copy that step 1 made, or found already made by either onboarding.</summary>
    internal sealed class SettingsMadePage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "Registry and Game Copy"; }
        }

        protected override string Intro
        {
            get { return "These are your game's own copies. Change them freely: library updates never touch them."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            GameCopy copy = context.Result.Copy;
            if (copy.WasAlreadyThere)
            {
                string madeBy = copy.MadeByGameManagement ? "game management onboarding" : "Settings setup";
                body.Add(Note("Settings was already set up by " + madeBy + ", so nothing new was copied."));
            }
            body.Add(Note("Registry: " + copy.RegistryPath + ". It is in Preloaded Assets, so the game finds it."));
            body.Add(Note("Settings Menu: " + copy.MenuPath + ", with its Rows and description panel."));
            VisualElement buttons = ButtonRow();
            buttons.Add(SelectButton("Select the Registry", copy.RegistryPath));
            buttons.Add(SelectButton("Select the menu", copy.MenuPath));
            body.Add(buttons);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Registry:", false);
            PreviewLine(preview, context.Result.Copy.RegistryPath, true);
            PreviewLine(preview, "Menu:", false);
            PreviewLine(preview, context.Result.Copy.MenuPath, true);
        }
    }
}
