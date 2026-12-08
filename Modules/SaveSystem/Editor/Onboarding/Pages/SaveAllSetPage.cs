using AbstractPixel.EditorModules.Onboarding;
using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Step 5: everything is set. Points to the settings page and the documentation.</summary>
    internal sealed class SaveAllSetPage : SaveOnboardingPage
    {
        public override string Title
        {
            get { return "All set"; }
        }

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
            get { return "Saving is ready. Mark a field with [Save] and call SaveActions.Save to write it."; }
        }

        protected override void BuildBody(VisualElement body, SaveOnboardingContext context)
        {
            body.Add(OnboardingTick.Create(string.Empty));
            body.Add(Note("Change any of this later in Project Settings > Abstract Pixel > Save System. Run this setup again from there if you want."));
            VisualElement buttons = EditorUI.Row();
            buttons.Add(EditorUI.Button("Open the settings page", "Opens Project Settings at the Save System page", () => SettingsService.OpenProjectSettings(SaveSettingsProvider.PagePath)));
            buttons.Add(EditorUI.Button("Read the guide", "Opens the Save System documentation", () => SaveSystemDocs.Open(SaveSystemDocTopics.Home)));
            body.Add(buttons);
        }

        public override void BuildPreview(VisualElement preview, SaveOnboardingContext context)
        {
            PreviewLine(preview, "Config:", false);
            PreviewPath(preview, AssetDatabase.GetAssetPath(context.Config));
            PreviewLine(preview, "It is in Preloaded Assets. Ready to save.", false);
        }
    }
}
