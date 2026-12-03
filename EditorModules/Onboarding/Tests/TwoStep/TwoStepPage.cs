namespace AbstractPixel.EditorModules.Onboarding.Tests
{
    /// <summary>A page of the two-step onboarding: only its template.</summary>
    internal class TwoStepPage : OnboardingPage<OnboardingContextBase>
    {
        public override string Template
        {
            get { return "TwoStepPage"; }
        }
    }
}
