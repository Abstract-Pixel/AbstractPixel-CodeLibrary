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

        /// <summary>A must-read hint in the shared note box. Put it at the bottom of the page.</summary>
        protected static VisualElement Note(string text)
        {
            return OnboardingNote.Create(text);
        }

        /// <summary>A plain line of text in the page body.</summary>
        protected static Label Line(string text)
        {
            Label line = new Label(text);
            line.AddToClassList("settings-ob-row");
            return line;
        }

        /// <summary>A must-read warning in the shared note box.</summary>
        protected static VisualElement Warning(string text)
        {
            return OnboardingNote.Create(text, OnboardingNoteKind.Warning);
        }

        /// <summary>A small bold heading that starts one idea on a page.</summary>
        protected static Label Subheading(string text)
        {
            Label heading = new Label(text);
            heading.AddToClassList("settings-ob-subheading");
            return heading;
        }

        /// <summary>A thin line between two parts of a page.</summary>
        protected static VisualElement Separator()
        {
            VisualElement line = new VisualElement();
            line.AddToClassList("settings-ob-separator");
            return line;
        }

        /// <summary>One line in the steps rail: plain text, or a file with an icon when isCode is true.</summary>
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

        /// <summary>The button under a package warning: Install for a package Unity can add by name, a store link for one it cannot.</summary>
        protected static Button PackageButton(SettingsPackage package)
        {
            if (package == SettingsPackage.Cinemachine)
            {
                return ActionButton("Install Cinemachine", "Adds " + SettingsPackages.PackageId(package) + " with the Package Manager", () => UnityEditor.PackageManager.Client.Add(SettingsPackages.PackageId(package)));
            }
            return ActionButton("Open BroAudio on the Asset Store", "Opens the Asset Store in your browser. BroAudio is not a package Unity can add by name.", () => Application.OpenURL(BROAUDIO_STORE_URL));
        }

        private const string BROAUDIO_STORE_URL = "https://assetstore.unity.com/?q=BroAudio";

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
