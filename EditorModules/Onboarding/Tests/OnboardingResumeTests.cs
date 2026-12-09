using NUnit.Framework;

namespace AbstractPixel.EditorModules.Onboarding.Tests
{
    /// <summary>Keeping the place through a script reload, and showing paths without cutting a slash.</summary>
    public class OnboardingResumeTests
    {
        [Test]
        public void ResumeState_SurvivesAJsonRoundTrip()
        {
            OnboardingResumeState state = new OnboardingResumeState();
            state.PageIndex = 4;
            state.ShowingWelcome = false;
            state.Choices = "{\"a\":1}";

            OnboardingResumeState back = OnboardingResumeState.FromJson(state.ToJson());

            Assert.AreEqual(4, back.PageIndex);
            Assert.IsFalse(back.ShowingWelcome);
            Assert.AreEqual("{\"a\":1}", back.Choices);
        }

        [TestCase("")]
        [TestCase("not json")]
        public void ResumeState_BadTextGivesNull(string _text)
        {
            Assert.IsNull(OnboardingResumeState.FromJson(_text));
        }

        [Test]
        public void JumpTo_GoesToThePageAndClampsTooBigNumbers()
        {
            OnboardingSteps steps = new OnboardingSteps(new System.Collections.Generic.List<OnboardingPage>
            {
                new TestOnboardingPage("A", false),
                new TestOnboardingPage("B", true),
                new TestOnboardingPage("C", true)
            }, false);

            steps.JumpTo(2);
            Assert.AreEqual("C", steps.Current.Template);
            Assert.AreEqual(2, steps.CurrentAllIndex);
            steps.JumpTo(99);
            Assert.AreEqual("C", steps.Current.Template);
        }

        [Test]
        public void SplitKeepingSlashes_KeepsEverySlash()
        {
            string[] parts = OnboardingPreview.SplitKeepingSlashes("Assets/ProjectServices/Settings/Settings Registry.asset");

            Assert.AreEqual(new[] { "Assets/", "ProjectServices/", "Settings/", "Settings Registry.asset" }, parts);
        }
    }
}
