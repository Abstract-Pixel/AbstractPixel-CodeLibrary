using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Template Method: every Settings setup page shares one UXML shell (logo, pill, header, footer). A page gives its title,
    /// its one-line intro, its body and what it shows in the preview.
    /// </summary>
    internal abstract class SettingsOnboardingPage : OnboardingPage<SettingsOnboardingContext>
    {
        protected abstract string Heading { get; }

        protected abstract string Intro { get; }

        protected abstract void BuildBody(VisualElement body, SettingsOnboardingContext context);

        public override string Template
        {
            get { return "SettingsOnboardingPage"; }
        }

        public override string Title
        {
            get { return Heading; }
        }

        public override void Wire(VisualElement root, SettingsOnboardingContext context)
        {
            root.Q<Label>("pageTitle").text = Heading;
            root.Q<Label>("pageLine").text = Intro;
            BuildBody(root.Q<VisualElement>("pageBody"), context);
        }

        protected static Label Note(string text)
        {
            Label note = new Label(text);
            note.AddToClassList("settings-ob-note");
            return note;
        }

        protected static void PreviewLine(VisualElement preview, string text, bool isCode)
        {
            Label line = new Label(text);
            line.AddToClassList(isCode ? "settings-ob-preview-code" : "settings-ob-preview-line");
            preview.Add(line);
        }

        protected static Button SelectButton(string text, string assetPath)
        {
            return ActionButton(text, "Selects " + assetPath + " in the Project window", () =>
            {
                Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>(assetPath);
                EditorGUIUtility.PingObject(Selection.activeObject);
            });
        }

        protected static Button ActionButton(string text, string tooltip, System.Action clicked)
        {
            Button button = new Button(clicked);
            button.text = text;
            button.tooltip = tooltip;
            return button;
        }

        /// <summary>Buttons side by side.</summary>
        protected static VisualElement ButtonRow()
        {
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.flexWrap = Wrap.Wrap;
            return row;
        }
    }
}
