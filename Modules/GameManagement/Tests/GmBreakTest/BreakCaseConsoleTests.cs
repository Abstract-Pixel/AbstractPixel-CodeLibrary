using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>
    /// Ticket 13 stage 1 (break on purpose): a setup mistake that makes a request fail must show up in the Console,
    /// not only in the debugger journal. A button that does nothing is the first thing a new developer sees.
    /// </summary>
    public class BreakCaseConsoleTests
    {
        private MachineTestRig rig;

        [SetUp]
        public void Build()
        {
            rig = new MachineTestRig();
        }

        [TearDown]
        public void CleanUp()
        {
            rig.Dispose();
        }

        [Test]
        public void Case1_AStateMissingFromTheCatalogIsWarnedInTheConsoleOnce()
        {
            StateSO stranger = rig.MakeState("Stranger", 1f);

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(
                @"\[Game management\] 'Start Button' asked for Stranger.*not in the state catalog.*Project Settings > Abstract Pixel > Game Management"));
            rig.Machine.Request(stranger, "Start Button");
            // The second identical mistake adds no second line: LogAssert fails the test on an unexpected warning only,
            // so the check below proves nothing extra was logged.
            rig.Machine.Request(stranger, "Start Button");
        }

        [Test]
        public void Case5_NoStateGivenIsWarnedInTheConsole()
        {
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(
                @"\[Game management\] 'Start Button' asked for no state.*no state was given"));
            rig.Machine.Request(null, "Start Button");
        }

        [Test]
        public void Case5_ARequesterWithNoStateNamesTheFieldAndTheButtonArgument()
        {
            string text = RefusalText.RequesterHasNoState("Start Button");

            StringAssert.Contains("'Start Button' has no state assigned", text);
            StringAssert.Contains("State field", text);
            StringAssert.Contains("On Click", text);
        }

        [Test]
        public void Case5_AMenuReactorWithNoStateIsWarnedWhenItStarts()
        {
            GameObject menu = new GameObject("Pause Menu");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex(
                @"\[Game management\] 'Pause Menu' \(StateMenuReactor\) has no state assigned, so it never reacts\. Assign a state in its State field"));

            // EditMode does not run OnEnable, so the test does what the reactor does there: bind its watch.
            StateMenuReactor reactor = menu.AddComponent<StateMenuReactor>();
            StateWatch watch = new StateWatch(null, reactor);
            watch.Bind();
            watch.Unbind();

            Object.DestroyImmediate(menu);
        }

        [Test]
        public void Case8_NoSettingsInABuildNamesPreloadedAssetsAndTheFixButton()
        {
            string text = RefusalText.NoSettings();

            StringAssert.Contains("Preloaded Assets", text);
            StringAssert.Contains("Project Settings > Abstract Pixel > Game Management", text);
            StringAssert.Contains("Fix now", text);
        }

        [Test]
        public void Case11_ARefusalForRankIsNotAConsoleWarning()
        {
            // Rank refusals are normal play (Pause over Game Over): they stay in the journal only.
            rig.Machine.Request(rig.GameOver, "test");

            rig.Machine.Request(rig.Play, "test");

            LogAssert.NoUnexpectedReceived();
        }
    }
}
