using AbstractPixel.Core.Editor;
using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>Step 2: where new scenes go so they load in a build, Build Settings or Addressables. A run again skips it.</summary>
    internal sealed class SceneNewScenesPage : SceneOnboardingPage
    {
        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "New Scenes"; }
        }

        protected override string Intro
        {
            get { return "Where scenes go so they load in a build."; }
        }

        protected override string Topic
        {
            get { return SceneSystemDocTopics.SetupNewScenes; }
        }

        protected override string[] NewWords
        {
            get { return SceneSystemTerms.WordsPerStep[2]; }
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            SceneSystemSetupChoices choices = _context.Choices;
            bool addressablesInstalled = AddressableScenes.IsInstalled;
            _body.Add(EditorUI.ChoiceCard("Build Settings", "New scenes are added to the build's scene list.", !choices.NewScenesAreAddressable, true,
                "Scenes are added to File > Build Profiles > Scene List. Simple, and right for most games.", () => PickPlace(choices, false)));
            string addressablesLine = addressablesInstalled ? "New scenes get an Addressables entry and load on demand." : "Needs the Addressables package.";
            string addressablesTooltip = addressablesInstalled ? "Scenes get an entry in Addressables' default group instead of a place in the scene list." : SceneMoves.NeedsAddressablesTooltip;
            _body.Add(EditorUI.ChoiceCard("Addressables", addressablesLine, choices.NewScenesAreAddressable, addressablesInstalled,
                addressablesTooltip, () => PickPlace(choices, true)));
        }

        private void PickPlace(SceneSystemSetupChoices _choices, bool _addressables)
        {
            _choices.NewScenesAreAddressable = _addressables;
            Redraw();
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, "New scenes go to:");
            OnboardingPreview.Text(_preview, PlaceName(_context.Choices));
        }

        internal static string PlaceName(SceneSystemSetupChoices _choices)
        {
            return _choices.NewScenesAreAddressable && AddressableScenes.IsInstalled ? "Addressables" : "Build Settings";
        }
    }
}
