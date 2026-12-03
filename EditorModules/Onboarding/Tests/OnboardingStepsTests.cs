using System.Collections.Generic;
using NUnit.Framework;

namespace AbstractPixel.EditorModules.Onboarding.Tests
{
    /// <summary>Step order, "Step N of M", Back and the run-again ticks.</summary>
    public class OnboardingStepsTests
    {
        private static List<OnboardingPage> WelcomeChooseDone()
        {
            List<OnboardingPage> pages = new List<OnboardingPage>();
            pages.Add(new TestOnboardingPage("Welcome", false));
            pages.Add(new TestOnboardingPage("Choose", true));
            pages.Add(new TestOnboardingPage("Done", true));
            return pages;
        }

        [Test]
        public void AFirstRunShowsEveryPageInOrder()
        {
            OnboardingSteps steps = new OnboardingSteps(WelcomeChooseDone(), false);

            Assert.AreEqual(3, steps.Count);
            Assert.AreEqual("Welcome", steps.Current.Template);
            Assert.AreEqual("Step 1 of 3", steps.ProgressText);
            Assert.IsFalse(steps.CanGoBack);
            Assert.IsTrue(steps.GoNext());
            Assert.AreEqual("Choose", steps.Current.Template);
            Assert.AreEqual("Step 2 of 3", steps.ProgressText);
            Assert.IsTrue(steps.CanGoBack);
        }

        [Test]
        public void GoNextOnTheLastPageSaysTheRunIsFinished()
        {
            OnboardingSteps steps = new OnboardingSteps(WelcomeChooseDone(), false);
            steps.GoNext();
            steps.GoNext();

            Assert.IsTrue(steps.IsLast);
            Assert.IsFalse(steps.GoNext());
            Assert.AreEqual("Done", steps.Current.Template);
        }

        [Test]
        public void BackIsRefusedOnAPageThatForbidsIt()
        {
            List<OnboardingPage> pages = WelcomeChooseDone();
            ((TestOnboardingPage)pages[2]).AllowBack = false;
            OnboardingSteps steps = new OnboardingSteps(pages, false);
            steps.GoNext();
            steps.GoNext();

            Assert.IsFalse(steps.CanGoBack);
            Assert.IsFalse(steps.GoBack());
            Assert.AreEqual("Done", steps.Current.Template);
        }

        [Test]
        public void ARunAgainSkipsFinishedPagesAndShowsThemTickedAndLocked()
        {
            List<OnboardingPage> pages = WelcomeChooseDone();
            OnboardingSteps steps = new OnboardingSteps(pages, true);

            Assert.AreEqual(2, steps.Count);
            Assert.AreEqual("Choose", steps.Current.Template);
            Assert.AreEqual("Step 1 of 2", steps.ProgressText);
            Assert.AreEqual(3, steps.All.Count);
            Assert.IsTrue(steps.IsLocked(pages[0]));
            Assert.IsTrue(steps.IsTicked(pages[0]));
            Assert.IsFalse(steps.IsLocked(pages[1]));
            Assert.IsFalse(steps.IsTicked(pages[1]));
        }

        [Test]
        public void PagesBehindTheCurrentOneAreTicked()
        {
            List<OnboardingPage> pages = WelcomeChooseDone();
            OnboardingSteps steps = new OnboardingSteps(pages, false);
            steps.GoNext();

            Assert.IsTrue(steps.IsTicked(pages[0]));
            Assert.IsFalse(steps.IsLocked(pages[0]));
            Assert.IsFalse(steps.IsTicked(pages[1]));
            Assert.IsFalse(steps.IsTicked(pages[2]));
        }
    }
}
