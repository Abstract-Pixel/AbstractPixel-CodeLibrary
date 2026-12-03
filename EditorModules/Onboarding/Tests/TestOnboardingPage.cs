namespace AbstractPixel.EditorModules.Onboarding.Tests
{
    /// <summary>A page with only a name, for the step tests.</summary>
    internal class TestOnboardingPage : OnboardingPage
    {
        private readonly string template;
        private readonly bool shownOnRunAgain;
        internal bool AllowBack = true;

        internal TestOnboardingPage(string _template, bool _shownOnRunAgain)
        {
            template = _template;
            shownOnRunAgain = _shownOnRunAgain;
        }

        public override string Template
        {
            get { return template; }
        }

        public override bool ShownOnRunAgain
        {
            get { return shownOnRunAgain; }
        }

        public override bool BackAllowed
        {
            get { return AllowBack; }
        }
    }
}
