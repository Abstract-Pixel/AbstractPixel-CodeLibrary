using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// Step 4, optional: the scene shown while one place closes and the next opens. Scene groups still choose when to show
    /// it. A run again skips it.
    /// </summary>
    internal sealed class SceneLoadingScenePage : SceneOnboardingPage
    {
        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "Loading Scene"; }
        }

        protected override string Intro
        {
            get { return "Optional: a scene shown while the next place loads."; }
        }

        protected override string Topic
        {
            get { return SceneSystemDocTopics.SetupLoadingScene; }
        }

        protected override string[] NewWords
        {
            get { return SceneSystemTerms.WordsPerStep[4]; }
        }

        protected override string Problem(SceneOnboardingContext _context)
        {
            return SceneSystemSetup.LoadingSceneProblem(_context.Choices);
        }

        protected override string NextTextFor(SceneOnboardingContext _context)
        {
            return _context.Choices.LoadingScene == LoadingSceneChoice.None ? "Skip" : "Next";
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            SceneSystemSetupChoices choices = _context.Choices;
            bool readyMadeExists = SceneSystemSetup.LibraryLoadingSceneExists();
            string readyMadeLine = readyMadeExists ? "Setup copies a loading scene with a progress bar for you to restyle." : "Not in this project.";
            string readyMadeTooltip = SceneSystemTerms.WithTerms("Setup copies the library's loading scene next to the settings and makes it the default loading scene. The library's original stays untouched.", SceneSystemTerms.SceneGroup);
            _body.Add(EditorUI.ChoiceCard("Ready-made loading scene", readyMadeLine, choices.LoadingScene == LoadingSceneChoice.ReadyMade, readyMadeExists,
                readyMadeTooltip, () => Pick(choices, LoadingSceneChoice.ReadyMade)));
            _body.Add(EditorUI.ChoiceCard("Use a scene I have", "The scene you pick shows while the next place loads.", choices.LoadingScene == LoadingSceneChoice.Existing, true,
                "It becomes the default loading scene and goes where new scenes go, so it loads in a build.", () => Pick(choices, LoadingSceneChoice.Existing)));
            _body.Add(EditorUI.ChoiceCard("No loading scene", "Scene changes show only the screen effect, such as a fade.", choices.LoadingScene == LoadingSceneChoice.None, true,
                "You can add one later in Project Settings > Abstract Pixel > Scene System > Loading scenes.", () => Pick(choices, LoadingSceneChoice.None)));

            if (choices.LoadingScene == LoadingSceneChoice.Existing)
            {
                _body.Add(ExistingScenePicker(choices));
            }
        }

        private VisualElement ExistingScenePicker(SceneSystemSetupChoices _choices)
        {
            ObjectField scenePicker = new ObjectField("Scene");
            scenePicker.objectType = typeof(SceneAsset);
            scenePicker.allowSceneObjects = false;
            scenePicker.SetValueWithoutNotify(_choices.ExistingLoadingScene);
            scenePicker.tooltip = "The scene shown while the next place loads.";
            scenePicker.style.marginTop = 6;
            scenePicker.RegisterValueChangedCallback(_change =>
            {
                _choices.ExistingLoadingScene = _change.newValue as SceneAsset;
                AnswerChanged();
            });
            return scenePicker;
        }

        private void Pick(SceneSystemSetupChoices _choices, LoadingSceneChoice _choice)
        {
            _choices.LoadingScene = _choice;
            Redraw();
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            string line = SceneSystemSetup.LoadingSceneLine(_context.Choices);
            OnboardingPreview.Text(_preview, string.IsNullOrEmpty(line) ? "No loading scene: scene changes show only the screen effect." : line);
        }
    }
}
