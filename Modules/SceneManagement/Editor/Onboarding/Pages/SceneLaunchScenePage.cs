using System.IO;
using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>Step 3, optional: a scene, such as a splash, that the game opens first. It is put at build index 0. A run again skips it.</summary>
    internal sealed class SceneLaunchScenePage : SceneOnboardingPage
    {
        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "Launch Scene"; }
        }

        protected override string Intro
        {
            get { return "Optional: a splash or intro the game opens first."; }
        }

        protected override string Topic
        {
            get { return SceneSystemDocTopics.SetupLaunchScene; }
        }

        protected override string[] NewWords
        {
            get { return SceneSystemTerms.WordsPerStep[3]; }
        }

        protected override string Problem(SceneOnboardingContext _context)
        {
            return SceneSystemSetup.LaunchSceneProblem(_context.Choices);
        }

        protected override string NextTextFor(SceneOnboardingContext _context)
        {
            return _context.Choices.LaunchScene == LaunchSceneChoice.None ? "Skip" : "Next";
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            SceneSystemSetupChoices choices = _context.Choices;
            _body.Add(EditorUI.ChoiceCard("No launch scene", "The game opens the start scene group right away.", choices.LaunchScene == LaunchSceneChoice.None, true,
                "You can add one later in Project Settings > Abstract Pixel > Scene System > Start-up.", () => Pick(choices, LaunchSceneChoice.None)));
            _body.Add(EditorUI.ChoiceCard("Use a scene I have", "The scene you pick opens first, then the start scene group.", choices.LaunchScene == LaunchSceneChoice.Existing, true,
                "It becomes the launch scene and moves to build index 0, the scene a build opens first.", () => Pick(choices, LaunchSceneChoice.Existing)));
            _body.Add(EditorUI.ChoiceCard("Create one", "Setup makes a new scene with a camera and a light, and opens it first.", choices.LaunchScene == LaunchSceneChoice.CreateNew, true,
                "Setup saves a new scene where you choose, makes it the launch scene and puts it at build index 0.", () => Pick(choices, LaunchSceneChoice.CreateNew)));

            if (choices.LaunchScene == LaunchSceneChoice.Existing)
            {
                _body.Add(ExistingScenePicker(choices));
            }
            if (choices.LaunchScene == LaunchSceneChoice.CreateNew)
            {
                _body.Add(NewScenePath(choices));
            }
        }

        private VisualElement ExistingScenePicker(SceneSystemSetupChoices _choices)
        {
            ObjectField scenePicker = new ObjectField("Scene");
            scenePicker.objectType = typeof(SceneAsset);
            scenePicker.allowSceneObjects = false;
            scenePicker.SetValueWithoutNotify(_choices.ExistingLaunchScene);
            scenePicker.tooltip = "The scene the game opens first.";
            scenePicker.style.marginTop = 6;
            scenePicker.RegisterValueChangedCallback(_change =>
            {
                _choices.ExistingLaunchScene = _change.newValue as SceneAsset;
                AnswerChanged();
            });
            return scenePicker;
        }

        private VisualElement NewScenePath(SceneSystemSetupChoices _choices)
        {
            VisualElement row = EditorUI.Row();
            row.style.marginTop = 6;
            TextField path = new TextField("Save as");
            path.value = _choices.NewLaunchScenePath;
            path.tooltip = "Where to save the new launch scene, inside Assets/.";
            path.style.flexGrow = 1;
            path.RegisterValueChangedCallback(_change =>
            {
                _choices.NewLaunchScenePath = _change.newValue;
                AnswerChanged();
            });
            row.Add(path);
            row.Add(EditorUI.Button("Choose…", "Pick where to save the launch scene.", () =>
            {
                string picked = LaunchSceneCreation.AskForPath(Path.GetDirectoryName(_choices.NewLaunchScenePath));
                if (!string.IsNullOrEmpty(picked))
                {
                    path.value = picked;
                }
            }));
            return row;
        }

        private void Pick(SceneSystemSetupChoices _choices, LaunchSceneChoice _choice)
        {
            _choices.LaunchScene = _choice;
            Redraw();
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            string line = SceneSystemSetup.LaunchSceneLine(_context.Choices);
            OnboardingPreview.Text(_preview, string.IsNullOrEmpty(line) ? "No launch scene: the game opens the start scene group first." : line);
        }
    }
}
