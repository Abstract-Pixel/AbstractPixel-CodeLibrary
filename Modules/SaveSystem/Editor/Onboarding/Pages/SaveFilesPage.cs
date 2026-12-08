using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Step 2: see the save files, and add your own type. Adding one writes its class into GameSaveFiles.cs, which compiles.</summary>
    internal sealed class SaveFilesPage : SaveOnboardingPage
    {
        public override string Title
        {
            get { return "Save files"; }
        }

        // The config was made on the step before, so there is nothing to go back to.
        public override bool BackAllowed
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "Save files"; }
        }

        protected override string Intro
        {
            get { return "Each save file is one file on disk for one kind of data. The built-in ones are already here. Add your own below."; }
        }

        protected override void BuildBody(VisualElement body, SaveOnboardingContext context)
        {
            VisualElement list = new VisualElement();
            list.AddToClassList("save-ob-card");
            int number = 1;
            foreach (SaveFileDefinition row in context.Config.SaveFileList)
            {
                list.Add(FileRow(row, number));
                number++;
            }
            body.Add(list);

            Label addHeading = new Label("Add your own save file");
            addHeading.AddToClassList("save-ob-subheading");
            body.Add(addHeading);
            TextField nameField = new TextField("Name");
            nameField.tooltip = "For example Ghost Runs. It becomes the class GameSaveFiles.GhostRuns.";
            body.Add(nameField);
            HelpBox problem = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            problem.style.display = DisplayStyle.None;
            body.Add(problem);
            body.Add(EditorUI.Button("Add save file", "Adds the save file and writes its class into GameSaveFiles.cs. Unity compiles, then this window comes back on this step.", () => Add(context, nameField.value, problem)));
            body.Add(Note("Adding a save file writes one class into GameSaveFiles.cs and Unity compiles. This window comes back on this step."));
        }

        // One row: its number, its name, then small rounded tags. A thin line separates it from the row above.
        private static VisualElement FileRow(SaveFileDefinition row, int number)
        {
            VisualElement line = new VisualElement();
            line.AddToClassList("save-ob-file-row");
            if (number > 1)
            {
                line.AddToClassList("save-ob-file-row-separated");
            }

            Label numberLabel = new Label(number.ToString());
            numberLabel.AddToClassList("save-ob-file-number");
            line.Add(numberLabel);

            Label nameLabel = new Label(row.Name);
            nameLabel.AddToClassList("save-ob-file-name");
            line.Add(nameLabel);

            if (row.Name != row.Location.ToString())
            {
                line.Add(Tag(row.Location.ToString(), "Where this save file is kept."));
            }
            if (row.IsBuiltIn)
            {
                line.Add(Tag("Built in", "Made by the save system. You cannot remove it."));
            }
            else
            {
                line.Add(Tag("Custom", "A save file you added. It has its own class in GameSaveFiles.cs."));
            }
            return line;
        }

        private static Label Tag(string text, string tooltip)
        {
            Label tag = new Label(text);
            tag.tooltip = tooltip;
            tag.AddToClassList("save-ob-tag");
            return tag;
        }

        private static void Add(SaveOnboardingContext context, string name, HelpBox problem)
        {
            Undo.RecordObject(context.Config, "Add save file");
            string whatIsWrong = CustomSaveFileAdder.TryAdd(context.Config.EditableSaveFileList, name, SaveLocation.GameProfile);
            problem.text = whatIsWrong;
            problem.style.display = whatIsWrong.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
            if (whatIsWrong.Length > 0)
            {
                return;
            }
            EditorUtility.SetDirty(context.Config);
            SaveFilesCodeWriter.WriteFile(context.Config);
        }

        public override void BuildPreview(VisualElement preview, SaveOnboardingContext context)
        {
            PreviewLine(preview, context.Config.SaveFileList.Count + " save files in the config.", false);
            bool wroteHeading = false;
            foreach (SaveFileDefinition row in context.Config.SaveFileList)
            {
                if (!row.IsGameSaveFile)
                {
                    continue;
                }
                if (!wroteHeading)
                {
                    PreviewLine(preview, "Classes in GameSaveFiles:", false);
                    wroteHeading = true;
                }
                PreviewLine(preview, SaveFileDefinition.ClassNameFor(row.Name), true);
            }
        }
    }
}
