using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-A F09: after a script reload during Play the stack is lost, so the world is set to what an empty stack wants and one message says so.</summary>
    public class ReloadRecoveryTests
    {
        private MachineTestRig rig;
        private GameObject host;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(host);
            rig.Dispose();
        }

        [Test]
        public void F09_RecoverySetsTheWorldToWhatAnEmptyStackWantsAndSaysTheStackWasLost()
        {
            rig.Settings.NoStateTimeScale = NoStateTimeScale.SetToOne;
            LogAssert.Expect(LogType.Warning, new Regex("script reload.*stack was lost.*Request"));

            GameStateReloadRecovery.Run(rig.Sink, rig.Settings);

            Assert.AreEqual(1, rig.Sink.Applied.Count);
            Assert.AreEqual(1f, rig.Sink.Last.TimeScale);
        }

        [Test]
        public void F09_RecoveryWithKeepLastLeavesTimeAloneButStillSaysTheStackWasLost()
        {
            rig.Settings.NoStateTimeScale = NoStateTimeScale.KeepLast;
            LogAssert.Expect(LogType.Warning, new Regex("stack was lost"));

            GameStateReloadRecovery.Run(rig.Sink, rig.Settings);

            Assert.IsNull(rig.Sink.Last.TimeScale);
        }

        [Test]
        public void F09_ADriverCopiedAsAReloadWouldCopyItKnowsItLostItsMachine()
        {
            host = new GameObject("Driver before reload");
            GameStateDriver driver = host.AddComponent<GameStateDriver>();
            driver.Drive(rig.Machine, new UnityEffectSink(new FieldTimeScaleTarget(), null));
            Assert.IsFalse(driver.LostItsMachine);

            // A reload keeps what Unity serializes and drops plain fields; instantiating a copy does the same.
            GameObject copy = Object.Instantiate(host);
            try
            {
                Assert.IsTrue(copy.GetComponent<GameStateDriver>().LostItsMachine);
            }
            finally
            {
                Object.DestroyImmediate(copy);
            }
        }

        [Test]
        public void F09_ADriverThatLostItsMachineLogsTheLossAndGoesAwayWhenAnotherDriverAlreadyRuns()
        {
            GameStateDriver.ResetForTests();
            GameStateDriver.DriveOutsidePlayMode = true;
            try
            {
                GameStates.Use(rig.Machine);
                GameStateDriver runningDriver = GameStateDriver.Current;
                host = new GameObject("Driver before reload");
                GameStateDriver old = host.AddComponent<GameStateDriver>();
                old.Drive(rig.Machine, new UnityEffectSink(new FieldTimeScaleTarget(), null));
                GameObject copy = Object.Instantiate(host);
                LogAssert.Expect(LogType.Warning, new Regex("stack was lost"));

                copy.GetComponent<GameStateDriver>().RecoverFromReload();

                Assert.IsTrue(copy == null, "The extra driver removes itself.");
                Assert.AreEqual(runningDriver, GameStateDriver.Current);
            }
            finally
            {
                GameStates.ResetForNewPlaySession();
                GameStateDriver.DestroyForTests();
                GameStateDriver.DriveOutsidePlayMode = false;
                GameStateDriver.ResetForTests();
                GameCursorController.StopUsingMachineCursor();
                GameHud.ResetForNewPlaySession();
            }
        }

        [Test]
        public void F09_ADriverThatNeverDroveAMachineDoesNotLookReloaded()
        {
            host = new GameObject("New driver");
            GameStateDriver driver = host.AddComponent<GameStateDriver>();

            Assert.IsFalse(driver.LostItsMachine);
        }
    }
}
