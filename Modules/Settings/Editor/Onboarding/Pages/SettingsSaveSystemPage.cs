using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Step 8: Settings are saved by the Save System, so the setup cannot end before it is set up. While it is missing,
    /// Next is off and the page offers its setup window; the page notices when it is done.
    /// </summary>
    internal sealed class SettingsSaveSystemPage : SettingsOnboardingPage
    {
        private const int CHECK_EVERY_MILLISECONDS = 500;

        protected override string Heading
        {
            get { return "Save your Settings"; }
        }

        protected override string Intro
        {
            get { return "Your players' Settings are saved by the Save System, so it must be set up before you are done."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            VisualElement status = new VisualElement();
            body.Add(status);
            Show(status, context);
            // The Save System has its own window, so this page checks again until that window has done its work.
            body.schedule.Execute(() => Show(status, context)).Every(CHECK_EVERY_MILLISECONDS);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, SettingsNeighbours.SaveSystemIsSetUp() ? "Save System is set up." : "Save System is not set up yet.", false);
        }

        private static void Show(VisualElement status, SettingsOnboardingContext context)
        {
            bool isSetUp = SettingsNeighbours.SaveSystemIsSetUp();
            bool changed = context.CanContinue != isSetUp;
            context.CanContinue = isSetUp;
            if (status.childCount > 0 && !changed)
            {
                return;
            }
            status.Clear();
            if (isSetUp)
            {
                status.Add(Line("The Save System is set up. Settings will be saved and loaded."));
            }
            else
            {
                status.Add(Warning("The Save System is not set up. Without it your Settings are lost every time the game closes."));
                Button open = new Button(SettingsNeighbours.OpenSaveSystemSetup);
                open.text = "Set up the Save System";
                open.tooltip = "Opens the Save System setup window. This page unlocks Next when it is done.";
                status.Add(open);
            }
            context.Changed?.Invoke();
        }
    }
}
