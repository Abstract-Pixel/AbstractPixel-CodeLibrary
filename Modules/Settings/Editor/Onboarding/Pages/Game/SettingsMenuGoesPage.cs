using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 5: where the menu goes in a scene and who opens it. This is game setup, so it is a short checklist.</summary>
    internal sealed class SettingsMenuGoesPage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "Where the menu goes"; }
        }

        protected override string Intro
        {
            get { return "The menu is a prefab. Put it in the scene that should show it, for example your main menu."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            body.Add(Subheading("1. Find the menu"));
            body.Add(Line("It is in the folder you picked in step 1."));
            body.Add(SelectButton("Select the menu", context.Result.Copy.MenuPath));
            body.Add(Subheading("2. Drag it into your scene"));
            body.Add(Line("Drag the prefab into the scene that shows it. It brings its own Canvas, so it needs no parent."));
            body.Add(Subheading("3. Open it from your own button"));
            body.Add(Line("The menu has a Settings Menu Opener. Drag your own Settings button into its Open Button field. Back, Escape and the controller's B button close it."));
            body.Add(Separator());
            AddGameManagementChoice(body, context);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Settings Menu", true);
            PreviewLine(preview, "  (has its own Canvas)", false);
            PreviewLine(preview, context.Menu.GameManagementOpensMenu ? "Opened by game management" : "Opened by your own button", false);
        }

        private static void AddGameManagementChoice(VisualElement body, SettingsOnboardingContext context)
        {
            body.Add(Subheading("Use game management to open and close the menu?"));
            RadioButtonGroup choice = new RadioButtonGroup(string.Empty, new System.Collections.Generic.List<string> { "Yes", "No" });
            choice.value = context.Menu.GameManagementOpensMenu ? 0 : 1;
            choice.tooltip = "Yes: game management shows and hides the menu as its Settings screen. No: you open it from your own button.";
            VisualElement warning = new VisualElement();
            Refresh(warning, context);
            choice.RegisterValueChangedCallback(change =>
            {
                context.Menu.GameManagementOpensMenu = change.newValue == 0;
                Refresh(warning, context);
                context.Changed?.Invoke();
            });
            body.Add(choice);
            body.Add(warning);
        }

        // With no Game Management setup the Yes answer cannot work yet, so the page says so and shows the way out.
        private static void Refresh(VisualElement warning, SettingsOnboardingContext context)
        {
            warning.Clear();
            if (SettingsNeighbours.GameManagementIsSetUp())
            {
                return;
            }
            warning.Add(Warning("Game management is not set up in this project. Without it, open the menu from your own button (step 3 above), or set game management up first."));
            Button open = new Button(SettingsNeighbours.OpenGameManagementSetup);
            open.text = "Open the Game Management setup";
            open.tooltip = "Opens the Game Management setup window. Come back here when it is done.";
            warning.Add(open);
        }
    }
}
