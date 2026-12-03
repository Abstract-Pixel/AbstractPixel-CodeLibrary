using NUnit.Framework;

namespace AbstractPixel.EditorModules.Onboarding.Tests
{
    /// <summary>The "open once on first import" rule and the per-project "Don't show again" flag.</summary>
    public class OnboardingOpenOnceTests
    {
        private const string KeyPrefix = "AbstractPixel.EditorModules.Onboarding.Tests.";
        private OnboardingOpenOnce openOnce;

        [SetUp]
        public void SetUp()
        {
            openOnce = new OnboardingOpenOnce(KeyPrefix);
            openOnce.IsTurnedOff = false;
        }

        [TearDown]
        public void TearDown()
        {
            openOnce.IsTurnedOff = false;
        }

        [Test]
        public void OpensOnlyInANormalEditorSessionForAProjectWithoutSettings()
        {
            Assert.IsTrue(OnboardingOpenOnce.ShouldOpen(false, false, false, false, false, false));
            Assert.IsFalse(OnboardingOpenOnce.ShouldOpen(true, false, false, false, false, false), "batch mode");
            Assert.IsFalse(OnboardingOpenOnce.ShouldOpen(false, true, false, false, false, false), "Play mode");
            Assert.IsFalse(OnboardingOpenOnce.ShouldOpen(false, false, true, false, false, false), "tests running");
            Assert.IsFalse(OnboardingOpenOnce.ShouldOpen(false, false, false, true, false, false), "already shown this session");
            Assert.IsFalse(OnboardingOpenOnce.ShouldOpen(false, false, false, false, true, false), "turned off");
            Assert.IsFalse(OnboardingOpenOnce.ShouldOpen(false, false, false, false, false, true), "project has settings");
        }

        [Test]
        public void DontShowAgainIsRememberedAndRaisesChangedOncePerChange()
        {
            int changes = 0;
            System.Action count = () => changes++;
            openOnce.TurnedOffChanged += count;
            openOnce.IsTurnedOff = true;
            openOnce.IsTurnedOff = true;
            openOnce.TurnedOffChanged -= count;

            Assert.IsTrue(openOnce.IsTurnedOff);
            Assert.IsTrue(new OnboardingOpenOnce(KeyPrefix).IsTurnedOff);
            Assert.AreEqual(1, changes);
        }
    }
}
