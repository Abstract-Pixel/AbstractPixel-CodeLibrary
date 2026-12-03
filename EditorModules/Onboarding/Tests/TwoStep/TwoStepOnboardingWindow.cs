using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Onboarding.Tests
{
    /// <summary>The smallest onboarding on the framework: two pages, one template, no settings.</summary>
    internal class TwoStepOnboardingWindow : OnboardingWindowBase<OnboardingContextBase>
    {
        protected override string ModuleName
        {
            get { return "Two Step"; }
        }

        protected override string PageFolder
        {
            get { return "Packages/com.abstractpixel.library/EditorModules/Onboarding/Tests/TwoStep/"; }
        }

        protected override OnboardingContextBase CreateContext()
        {
            return new OnboardingContextBase();
        }

        protected override List<OnboardingPage<OnboardingContextBase>> CreatePages()
        {
            List<OnboardingPage<OnboardingContextBase>> pages = new List<OnboardingPage<OnboardingContextBase>>();
            pages.Add(new TwoStepPage());
            pages.Add(new TwoStepPage());
            return pages;
        }
    }
}
