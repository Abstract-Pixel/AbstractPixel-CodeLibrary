using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// Template Method: every save setup page shares one UXML shell (logo, pill, header, footer). A page gives its title, its
    /// one-line intro and its body, and what it changes for the preview.
    /// </summary>
    internal abstract class SaveOnboardingPage : OnboardingPage<SaveOnboardingContext>
    {
        protected abstract string Heading { get; }

        protected abstract string Intro { get; }

        protected abstract void BuildBody(VisualElement body, SaveOnboardingContext context);

        public override string Template
        {
            get { return "SaveOnboardingPage"; }
        }

        public override void Wire(VisualElement root, SaveOnboardingContext context)
        {
            root.Q<VisualElement>("headerHost").Add(ModuleHeader.Build("Set up Save System", SaveSystemBranding.Accent, new FloppyDiskIcon(SaveSystemBranding.Accent, 22)));
            root.Q<Label>("pageTitle").text = Heading;
            root.Q<Label>("pageLine").text = Intro;
            BuildBody(root.Q<VisualElement>("pageBody"), context);
        }

        /// <summary>A field for a config setting. A change is written to the asset and the preview refreshes.</summary>
        protected static VisualElement SettingField(SaveOnboardingContext context, string propertyName, string label)
        {
            PropertyField field = ConfigFieldFactory.Create(context.Data, propertyName, label);
            field.TrackSerializedObjectValue(context.Data, changed =>
            {
                AssetDatabase.SaveAssetIfDirty(context.Config);
                context.Changed?.Invoke();
            });
            return field;
        }

        protected static Label Note(string text)
        {
            Label note = new Label(text);
            note.AddToClassList("save-ob-note");
            return note;
        }

        protected static void PreviewLine(VisualElement preview, string text, bool isCode)
        {
            Label line = new Label(text);
            line.AddToClassList(isCode ? "save-ob-preview-code" : "save-ob-preview-line");
            preview.Add(line);
        }

        /// <summary>A path, one folder per line, because a long path does not wrap by itself in the narrow preview.</summary>
        protected static void PreviewPath(VisualElement preview, string path)
        {
            string[] parts = path.Split('/');
            for (int index = 0; index < parts.Length; index++)
            {
                bool isLast = index == parts.Length - 1;
                PreviewLine(preview, parts[index] + (isLast ? string.Empty : "/"), true);
            }
        }

        internal static string ConfigPathFor(string folder)
        {
            return folder + "/" + System.IO.Path.GetFileName(SaveSystemConfigFinder.DefaultAssetPath);
        }
    }
}
