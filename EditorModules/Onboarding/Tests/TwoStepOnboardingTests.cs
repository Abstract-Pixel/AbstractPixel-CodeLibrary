using NUnit.Framework;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding.Tests
{
    /// <summary>A two-step onboarding built on the framework shows its progress, moves on and closes on Finish.</summary>
    public class TwoStepOnboardingTests
    {
        private TwoStepOnboardingWindow window;

        [TearDown]
        public void TearDown()
        {
            if (window != null)
            {
                window.Close();
            }
        }

        [Test]
        public void TwoPagesShowProgressMoveOnAndFinishClosesTheWindow()
        {
            window = EditorWindow.GetWindow<TwoStepOnboardingWindow>(true, "Two Step", false);
            window.Restart();
            VisualElement root = window.rootVisualElement;

            Assert.AreEqual("Step 1 of 2", root.Q<Label>("stepLabel").text);
            Assert.IsFalse(root.Q<Button>("backButton").enabledSelf);
            Assert.AreEqual("Next", root.Q<Button>("nextButton").text);

            window.GoNext();
            Assert.AreEqual("Step 2 of 2", root.Q<Label>("stepLabel").text);
            Assert.IsTrue(root.Q<Button>("backButton").enabledSelf);

            window.GoNext();
            Assert.IsFalse(window != null, "Next on the last page closes the window.");
        }
    }
}
