using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 1: pick the folder; Next runs Create Settings. A run again skips it, because the Game Copy exists.</summary>
    internal sealed class SettingsFolderPage : SettingsOnboardingPage
    {
        public override string NextText
        {
            get { return "Create Settings"; }
        }

        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "Pick the folder"; }
        }

        protected override string Intro
        {
            get { return "Your Settings are copied here: the Registry (the list of every Setting), the menu, its Rows and the description panel."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            TextField folder = new TextField("Folder");
            folder.value = context.Folder;
            HelpBox problem = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            problem.style.display = DisplayStyle.None;
            folder.RegisterValueChangedCallback(change =>
            {
                context.Folder = change.newValue.Trim().Replace('\\', '/').TrimEnd('/');
                string whatIsWrong = SettingsFolderCheck.WhatIsWrong(context.Folder);
                problem.text = whatIsWrong;
                problem.style.display = whatIsWrong.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
                context.CanContinue = whatIsWrong.Length == 0;
                context.Changed?.Invoke();
            });
            body.Add(folder);
            body.Add(problem);
            body.Add(Note("The Registry is added to Player Settings > Preloaded Assets, so a build finds it in any folder."));

            Toggle dontShow = new Toggle("Do not open this setup by itself again");
            dontShow.value = SettingsOnboardingAutoOpen.OpenOnce.IsTurnedOff;
            dontShow.RegisterValueChangedCallback(change => SettingsOnboardingAutoOpen.OpenOnce.IsTurnedOff = change.newValue);
            body.Add(dontShow);
        }

        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            CreateFolder(context.Folder);
            context.Result = CreateSettings.Make(context.Folder);
            return true;
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Makes in the folder", false);
            PreviewPath(preview, context.Folder);
            PreviewLine(preview, "these files:", false);
            PreviewLine(preview, GameCopyMaker.REGISTRY_NAME, true);
            PreviewLine(preview, GameCopyMaker.MENU_NAME, true);
            PreviewLine(preview, GameCopyMaker.ROWS_FOLDER + "/ (4 Rows, description panel)", true);
        }

        private static void CreateFolder(string folder)
        {
            string parent = "Assets";
            string[] parts = folder.Split('/');
            for (int index = 1; index < parts.Length; index++)
            {
                string next = parent + "/" + parts[index];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(parent, parts[index]);
                }
                parent = next;
            }
        }
    }
}
