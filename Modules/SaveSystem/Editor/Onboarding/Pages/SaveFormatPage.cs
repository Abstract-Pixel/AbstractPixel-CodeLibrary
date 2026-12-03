using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Step 4: the save file type and whether files are readable text or compact.</summary>
    internal sealed class SaveFormatPage : SaveOnboardingPage
    {
        public override string Title
        {
            get { return "Readable files"; }
        }

        protected override string Heading
        {
            get { return "Readable files"; }
        }

        protected override string Intro
        {
            get { return "Readable files are plain text you can open and check. Compact files are smaller and harder to edit."; }
        }

        protected override void BuildBody(VisualElement body, SaveOnboardingContext context)
        {
            body.Add(SettingField(context, "PrimaryFileExtension", "File type"));
            body.Add(SettingField(context, "EditorFileFormat", "In the Editor"));
            body.Add(SettingField(context, "BuildFileFormat", "In a build"));
        }

        public override void BuildPreview(VisualElement preview, SaveOnboardingContext context)
        {
            SaveSystemConfigSO config = context.Config;
            PreviewLine(preview, "Your save file is named:", false);
            PreviewLine(preview, "progress." + config.PrimaryFileExtension, true);
            PreviewLine(preview, "In the Editor: " + config.EditorFileFormat, false);
            PreviewLine(preview, "In a build: " + config.BuildFileFormat, false);
        }
    }
}
