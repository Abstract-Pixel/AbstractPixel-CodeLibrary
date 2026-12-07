using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 5: where the menu goes in a scene, and who opens it.</summary>
    internal sealed class SettingsScenePage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "Where the menu goes"; }
        }

        protected override string Intro
        {
            get { return "Drag the Settings Menu prefab into the scene that should show it, for example your main menu. The prefab brings its own Canvas, so it needs no parent."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            body.Add(Note("With game management: its setup uses this same menu as the Settings screen and opens it for you. It never makes a second menu."));
            body.Add(Note("Without game management: turn the menu on from your own button, for example an Options button."));
            body.Add(SelectButton("Select the menu", context.Result.Copy.MenuPath));
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Settings Menu", true);
            PreviewLine(preview, "  (has its own Canvas)", false);
        }
    }
}
