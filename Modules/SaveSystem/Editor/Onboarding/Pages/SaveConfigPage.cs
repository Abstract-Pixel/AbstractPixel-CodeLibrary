using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Step 1: pick the folder and make the config. Done on Next, because the later steps edit the config. A run again skips it.</summary>
    internal sealed class SaveConfigPage : SaveOnboardingPage
    {
        public override string Title
        {
            get { return "Create the config"; }
        }

        public override string NextText
        {
            get { return "Create config"; }
        }

        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "Create the config"; }
        }

        protected override string Intro
        {
            get { return "The config is one asset that holds your save settings. The game reads it before the first scene opens."; }
        }

        protected override void BuildBody(VisualElement body, SaveOnboardingContext context)
        {
            TextField folder = new TextField("Folder");
            folder.value = context.Folder;
            HelpBox problem = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            problem.style.display = DisplayStyle.None;
            folder.RegisterValueChangedCallback(change =>
            {
                context.Folder = SaveConfigFolderCheck.Clean(change.newValue);
                string whatIsWrong = SaveConfigFolderCheck.WhatIsWrong(context.Folder);
                problem.text = whatIsWrong;
                problem.style.display = whatIsWrong.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
                context.CanContinue = whatIsWrong.Length == 0;
                context.Changed?.Invoke();
            });
            body.Add(folder);
            body.Add(problem);
            body.Add(Note("The config is also added to Player Settings > Preloaded Assets, so a build can find it in any folder."));

            Toggle dontShow = new Toggle("Do not open this setup by itself again");
            dontShow.value = SaveOnboardingAutoOpen.OpenOnce.IsTurnedOff;
            dontShow.RegisterValueChangedCallback(change => SaveOnboardingAutoOpen.OpenOnce.IsTurnedOff = change.newValue);
            body.Add(dontShow);
        }

        public override bool Leave(VisualElement root, SaveOnboardingContext context)
        {
            context.Config = SaveSystemConfigCreator.CreateOrFind(ConfigPathFor(context.Folder));
            SaveSystemConfigAssets.EnsurePreloaded(context.Config);
            return true;
        }

        public override void BuildPreview(VisualElement preview, SaveOnboardingContext context)
        {
            PreviewLine(preview, "Makes this asset:", false);
            PreviewPath(preview, ConfigPathFor(context.Folder));
            PreviewLine(preview, "Adds it to Player Settings > Preloaded Assets.", false);
        }
    }
}
