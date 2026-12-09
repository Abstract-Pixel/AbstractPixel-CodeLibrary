using UnityEngine.UIElements;
using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Page 1: the four words the tool uses, and the "Don't show again" switch for this project.</summary>
    internal class OnboardingWelcomePage : OnboardingPage<OnboardingContext>
    {
        public override string Template
        {
            get { return "OnboardingWelcome"; }
        }

        public override string Title
        {
            get { return "Welcome"; }
        }

        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        public override bool LargeHeader
        {
            get { return true; }
        }

        public override void BuildPreview(VisualElement _preview, OnboardingContext _context)
        {
            OnboardingStepPreview.Welcome(_preview);
        }

        public override void Wire(VisualElement _root, OnboardingContext _context)
        {
            Toggle dontShow = new Toggle("Don't show again");
            dontShow.name = "dontShowAgain";
            dontShow.value = OnboardingAutoOpen.IsTurnedOff;
            dontShow.tooltip = "For this project. Project Settings > Abstract Pixel > Game Management can turn it back on.";
            dontShow.style.marginTop = 10;
            dontShow.RegisterValueChangedCallback(_change => OnboardingAutoOpen.IsTurnedOff = _change.newValue);
            System.Action refresh = () => dontShow.SetValueWithoutNotify(OnboardingAutoOpen.IsTurnedOff);
            dontShow.RegisterCallback<AttachToPanelEvent>(_event => OnboardingAutoOpen.TurnedOffChanged += refresh);
            dontShow.RegisterCallback<DetachFromPanelEvent>(_event => OnboardingAutoOpen.TurnedOffChanged -= refresh);
            _root.Q<VisualElement>(className: "gm-content-inner").Add(dontShow);
        }
    }
}
