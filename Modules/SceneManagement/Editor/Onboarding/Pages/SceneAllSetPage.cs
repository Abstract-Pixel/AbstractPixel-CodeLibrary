using AbstractPixel.Core.Editor;
using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// Step 8: what was set up, as path chips with a Select button, then a numbered list of what to try next (the scene
    /// picker, and the Addressables package when it is missing). Buttons open the settings page and the guide.
    /// </summary>
    internal sealed class SceneAllSetPage : SceneOnboardingPage
    {
        public override string NextText
        {
            get { return "Finish"; }
        }

        // Back would lead to Ready, whose Set up has run already.
        public override bool BackAllowed
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "All set"; }
        }

        protected override string Intro
        {
            get { return "The scene system is ready. Change any of this later in Project Settings > Abstract Pixel > Scene System."; }
        }

        protected override string Topic
        {
            get { return null; }
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            _body.Add(OnboardingTick.Create(string.Empty));
            _body.Add(WhatWasSetUp(_context));
            _body.Add(NextSteps());
            VisualElement buttons = EditorUI.Row();
            buttons.style.marginTop = 10;
            buttons.Add(EditorUI.Button("Open the settings page", "Opens Project Settings at the Scene System page", SceneSystemSettingsProvider.Open));
            buttons.Add(EditorUI.Button("Read the guide", "Opens the scene system documentation at its Home page", () => SceneSystemDocs.Open(SceneSystemDocTopics.Home)));
            _body.Add(buttons);
        }

        // The settings asset as a path chip; on a first run also the answers that made something.
        private static VisualElement WhatWasSetUp(SceneOnboardingContext _context)
        {
            VisualElement box = OnboardingBox.Create("What was set up");
            string settingsPath = AssetDatabase.GetAssetPath(_context.Settings);
            box.Add(OnboardingPathRow.Create("Settings", settingsPath, () => SelectAsset(settingsPath)));
            if (_context.RunAgain)
            {
                return box;
            }
            box.Add(Line("New scenes go to " + SceneNewScenesPage.PlaceName(_context.Choices) + "."));
            AddLineIfAny(box, SceneSystemSetup.LaunchSceneLine(_context.Choices));
            AddLineIfAny(box, SceneSystemSetup.LoadingSceneLine(_context.Choices));
            return box;
        }

        // A numbered list: the scene picker first, then the one optional package when it is missing.
        private static VisualElement NextSteps()
        {
            VisualElement box = OnboardingBox.Create("Try it");
            VisualElement pickerWords;
            box.Add(OnboardingNumberedBlock.Create(1, "Scene picker", out pickerWords));
            pickerWords.Add(Line("Open any scene group from the toolbar, with its scene set."));
            pickerWords.Add(ScenePickerToolbarHint.ButtonOrHint());
            if (AddressableScenes.IsInstalled)
            {
                return box;
            }
            box.Add(OnboardingBox.Separator());
            box.Add(OnboardingNumberedBlock.Create(2, "Addressables (optional package)", "Install it from the Package Manager to load scenes on demand. Without it, scenes load from Build Settings."));
            return box;
        }

        private static void AddLineIfAny(VisualElement _box, string _text)
        {
            if (!string.IsNullOrEmpty(_text))
            {
                _box.Add(Line(_text));
            }
        }

        private static Label Line(string _text)
        {
            Label line = new Label(_text);
            line.style.whiteSpace = WhiteSpace.Normal;
            line.style.marginTop = 2;
            line.style.marginBottom = 2;
            return line;
        }

        private static void SelectAsset(string _assetPath)
        {
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(_assetPath);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, "The scene system is set up.");
        }
    }
}
