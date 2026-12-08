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

        /// <summary>A must-read hint in the shared note box. Put it at the bottom of the page.</summary>
        protected static VisualElement Note(string text)
        {
            return OnboardingNote.Create(text);
        }

        protected static void PreviewLine(VisualElement preview, string text, bool isCode)
        {
            if (isCode)
            {
                OnboardingPreview.File(preview, text);
                return;
            }
            OnboardingPreview.Text(preview, text);
        }

        /// <summary>A folder or file path on one line.</summary>
        protected static void PreviewPath(VisualElement preview, string path)
        {
            OnboardingPreview.Folder(preview, path);
        }

        internal static string ConfigPathFor(string folder)
        {
            return folder + "/" + System.IO.Path.GetFileName(SaveSystemConfigFinder.DefaultAssetPath);
        }
    }
}
