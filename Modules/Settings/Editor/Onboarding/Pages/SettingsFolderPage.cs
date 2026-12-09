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
            get { return "Choose where the copies of the Settings files go."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            TextField folder = new TextField("Folder for your Settings files");
            folder.tooltip = "Your Settings are copied here: the Registry (the list of every Setting), the menu, its Rows and the description panel.";
            folder.value = context.Folder;
            HelpBox problem = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            problem.style.display = DisplayStyle.None;
            folder.RegisterValueChangedCallback(change =>
            {
                context.Folder = SettingsFolderCheck.Normalize(change.newValue);
                string whatIsWrong = SettingsFolderCheck.WhatIsWrong(context.Folder);
                problem.text = whatIsWrong;
                problem.style.display = whatIsWrong.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
                context.CanContinue = whatIsWrong.Length == 0;
                context.Changed?.Invoke();
            });
            body.Add(folder);
            body.Add(problem);
            body.Add(Note("The Registry is added to Player Settings > Preloaded Assets, so a build finds it in any folder."));
        }

        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            // What the developer sees in the field is what gets made: read it again here instead of trusting an earlier copy.
            TextField field = root.Q<TextField>();
            if (field != null)
            {
                context.Folder = SettingsFolderCheck.Normalize(field.value);
            }
            if (SettingsFolderCheck.WhatIsWrong(context.Folder).Length > 0)
            {
                return false;
            }
            CreateFolder(context.Folder);
            context.Result = CreateSettings.Make(context.Folder);
            return true;
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Makes in the folder", false);
            PreviewPath(preview, context.Folder + "/");
            PreviewLine(preview, "these files:", false);
            PreviewLine(preview, GameCopyMaker.REGISTRY_NAME, true);
            PreviewLine(preview, GameCopyMaker.MENU_NAME, true);
            PreviewLine(preview, GameCopyMaker.ROWS_FOLDER + "/", true);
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
