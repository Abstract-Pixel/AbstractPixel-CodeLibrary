using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 6: what was made and what is left, in the same words as the Settings Page.</summary>
    internal sealed class SettingsAllSetPage : SettingsOnboardingPage
    {
        public override string NextText
        {
            get { return "Finish"; }
        }

        protected override string Heading
        {
            get { return "All set"; }
        }

        protected override string Intro
        {
            get { return "Your Settings are ready. Press Play to try the menu. You can edit the Settings later in Project Settings > Abstract Pixel > Settings."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            body.Add(OnboardingTick.Create(string.Empty));
            body.Add(Line(CreateSettings.Summary(context.Result, context.RowsFilled)));
            VisualElement buttons = ButtonRow();
            buttons.Add(ActionButton("Open the Settings Page", "Opens Project Settings at the Settings page", () => SettingsService.OpenProjectSettings(SettingsPageProvider.PAGE_PATH)));
            buttons.Add(ActionButton("See every Setting", "Opens the Settings catalog in the documentation", () => SettingsDocs.Open(SettingsDocTopics.CATALOG)));
            buttons.Add(ActionButton("Make it yours", "Opens the page about writing your own Setting", () => SettingsDocs.Open(SettingsDocTopics.MAKE_YOUR_OWN_SETTING)));
            body.Add(buttons);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Settings is set up.", false);
        }
    }
}
