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
        private static readonly Color PreviewTextColor = new Color(0.82f, 0.82f, 0.82f, 0.85f);
        private static readonly Color PreviewCodeColor = new Color(0.65f, 0.80f, 0.96f);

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

        /// <summary>
        /// One line in the steps rail. Styled here, not in the USS: the rail belongs to the window, so the page's stylesheet
        /// never reaches it, and without white-space normal long text is cut off at the rail's edge.
        /// </summary>
        protected static void PreviewLine(VisualElement preview, string text, bool isCode)
        {
            Label line = new Label(text);
            line.style.fontSize = 11;
            line.style.whiteSpace = WhiteSpace.Normal;
            line.style.marginBottom = 3;
            line.style.color = isCode ? PreviewCodeColor : PreviewTextColor;
            preview.Add(line);
        }

        /// <summary>A path, one folder per line, because a path has no spaces to wrap at in the narrow rail.</summary>
        protected static void PreviewPath(VisualElement preview, string path)
        {
            string[] parts = path.Split('/');
            for (int index = 0; index < parts.Length; index++)
            {
                bool isLast = index == parts.Length - 1;
                PreviewLine(preview, parts[index] + (isLast ? string.Empty : "/"), true);
            }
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
