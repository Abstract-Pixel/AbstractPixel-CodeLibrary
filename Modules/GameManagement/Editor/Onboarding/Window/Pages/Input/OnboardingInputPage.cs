using UnityEditor.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>"Input": which input actions the states switch on and off. The dropdown's order is the order of <see cref="InputSourceKind"/>.</summary>
    internal class OnboardingInputPage : OnboardingPage<OnboardingContext>
    {
        public override string Template
        {
            get { return "OnboardingInput"; }
        }

        public override string Title
        {
            get { return "Input"; }
        }

        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        public override void BuildPreview(VisualElement _preview, OnboardingContext _context)
        {
            OnboardingStepPreview.Input(_preview, _context);
        }

        public override void Wire(VisualElement _root, OnboardingContext _context)
        {
            VisualElement helpHost = _root.Q<VisualElement>("inputHelpHost");
            helpHost.Add(new ShowHelpToggle());
            helpHost.Add(new ClosableHelpBox("gm-help-setup-input", "Which action maps each state switches on and off. None: states leave input alone (pick this if you do not use the Input System maps). Project-wide actions: use the actions asset set in Project Settings > Input System. Chosen asset: use an Input Actions asset you pick here."));
            OnboardingChoices choices = _context.Choices;
            VisualElement pauseRow = new VisualElement();
            _root.Q<VisualElement>("inputHelpHost").parent.Add(pauseRow);
            System.Action refreshPause = () =>
            {
                pauseRow.Clear();
                pauseRow.Add(OnboardingPauseButton.Create(OnboardingPauseAction.AssetOf(choices), _added => { }));
            };
            DropdownField dropdown = _root.Q<DropdownField>("inputSourceDropdown");
            ObjectField assetField = _root.Q<ObjectField>("inputasset-chosen");
            assetField.objectType = typeof(InputActionAsset);
            assetField.allowSceneObjects = false;
            assetField.SetValueWithoutNotify(choices.InputActions);
            dropdown.index = (int)choices.InputSource;
            Show(assetField, choices.InputSource, _context);
            refreshPause();
            dropdown.RegisterValueChangedCallback(_change =>
            {
                choices.InputSource = (InputSourceKind)dropdown.index;
                Show(assetField, choices.InputSource, _context);
                refreshPause();
            });
            assetField.RegisterValueChangedCallback(_change =>
            {
                choices.InputActions = _change.newValue as InputActionAsset;
                Show(assetField, choices.InputSource, _context);
                refreshPause();
            });
        }

        // Chosen asset with no asset picked would leave the machine with no input, so Next waits for one.
        private static void Show(ObjectField _assetField, InputSourceKind _source, OnboardingContext _context)
        {
            _assetField.EnableInClassList("gm-hidden", _source != InputSourceKind.ChosenAsset);
            _context.CanContinue = _source != InputSourceKind.ChosenAsset || _context.Choices.InputActions != null;
            _context.Changed?.Invoke();
        }
    }
}
