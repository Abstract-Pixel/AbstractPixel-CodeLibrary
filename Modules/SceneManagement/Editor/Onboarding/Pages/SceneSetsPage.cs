using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// Step 5: "Set up your scene sets now?" Yes lists the scene sets to make, one card each; Not now makes the Default Scene
    /// Set with a new Managers scene. A run again skips it.
    /// </summary>
    internal sealed class SceneSetsPage : SceneOnboardingPage
    {
        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "Scene Sets"; }
        }

        protected override string Intro
        {
            get { return "Set up your scene sets now?"; }
        }

        protected override string Topic
        {
            get { return SceneSystemDocTopics.SetupSceneSets; }
        }

        protected override string[] NewWords
        {
            get { return SceneSystemTerms.WordsPerStep[5]; }
        }

        protected override string Problem(SceneOnboardingContext _context)
        {
            return SceneSystemSetup.SceneSetsProblem(_context.Choices);
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            SceneSystemSetupChoices choices = _context.Choices;
            string fade = SceneSystemSetup.LibraryFadeExists() ? ", holding a copy of the fade" : string.Empty;
            _body.Add(EditorUI.ChoiceCard("Yes", "Pick the manager and shared scenes for each scene set now.", choices.SetUpSceneSetsNow, true,
                SceneSystemTerms.WithTerms("The first scene set is the default one. You can change every scene set later on the Scene System page.", SceneSystemTerms.SceneGroup), () => Pick(choices, true)));
            _body.Add(EditorUI.ChoiceCard("Not now", "Setup makes the Default Scene Set with a new Managers scene" + fade + ".", !choices.SetUpSceneSetsNow, true,
                "Add scenes to it later on the Scene System page, in Scene sets.", () => Pick(choices, false)));
            if (!choices.SetUpSceneSetsNow)
            {
                return;
            }

            SceneSetDraftCard cards = new SceneSetDraftCard(choices, Redraw, AnswerChanged);
            VisualElement list = new VisualElement();
            list.style.marginTop = 4;
            for (int index = 0; index < choices.SceneSets.Count; index++)
            {
                list.Add(cards.Create(index));
            }
            Button addSet = EditorUI.Button("Add another scene set", "Adds an empty scene set. Scene groups pick their scene set on the Scene System page.", () =>
            {
                choices.SceneSets.Add(SceneSetDraft.Another(choices.SceneSets));
                Redraw();
            });
            addSet.style.alignSelf = Align.FlexStart;
            addSet.style.marginTop = 2;
            list.Add(addSet);
            _body.Add(list);
        }

        private void Pick(SceneSystemSetupChoices _choices, bool _now)
        {
            _choices.SetUpSceneSetsNow = _now;
            Redraw();
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, "Makes:");
            foreach (string line in SceneSystemSetup.SceneSetLines(_context.Choices, SceneSystemSetup.LibraryFadeExists()))
            {
                OnboardingPreview.Text(_preview, line);
            }
        }
    }
}
