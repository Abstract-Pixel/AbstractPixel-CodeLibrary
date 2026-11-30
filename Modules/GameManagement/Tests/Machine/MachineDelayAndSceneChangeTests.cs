using System.Linq;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The execution delay (a state keeps control while its effects wait) and leaving states on a scene change.</summary>
    public class MachineDelayAndSceneChangeTests
    {
        private MachineTestRig rig;
        private GameStateMachine machine;

        [SetUp]
        public void Build()
        {
            rig = new MachineTestRig();
            machine = rig.Machine;
        }

        [TearDown]
        public void CleanUp()
        {
            rig.Dispose();
        }


        // ---------- Execution delay (rule 2) ----------

        [Test]
        public void DelayedStateIsInControlAndRefusesOthers()
        {
            rig.GameOver.StateExecutionDelay = 1.4f;
            machine.Request(rig.Play);

            machine.Request(rig.GameOver);
            machine.Request(rig.GameWin);

            Assert.AreEqual(rig.GameOver, machine.Top);
            Assert.IsTrue(machine.IsInDelay);
            StringAssert.Contains("execution delay", rig.Records.Last().Reason);
        }

        [Test]
        public void StateThatChangesNoEffectStillRaisesApplied()
        {
            machine.Request(rig.MainMenu);
            rig.Sink.Applied.Clear();
            StateSO appliedState = null;
            machine.Applied += _state => appliedState = _state;

            machine.Request(rig.Settings_);

            Assert.AreEqual(rig.Settings_, appliedState, "menus that wait for Applied must still open");
            Assert.AreEqual(0, rig.Sink.Applied.Count, "nothing changed, so nothing is sent to the sink");
            TransitionRecord last = rig.Records[rig.Records.Count - 1];
            Assert.AreEqual(TransitionKind.Applied, last.Kind, "the state watch reads Applied from the journal record");
        }

        [Test]
        public void EffectsWaitForTheDelayAndApplyWhenItEnds()
        {
            rig.GameOver.StateExecutionDelay = 1.4f;
            machine.Request(rig.Play);
            rig.Sink.Applied.Clear();
            int appliedEvents = 0;
            machine.Applied += _state => appliedEvents++;

            machine.Request(rig.GameOver);
            rig.Clock.Advance(1.0);
            machine.Tick();
            Assert.AreEqual(0, rig.Sink.Applied.Count, "nothing applied during the delay");

            rig.Clock.Advance(0.5);
            machine.Tick();

            Assert.AreEqual(0f, rig.Sink.Last.TimeScale);
            Assert.AreEqual(1, appliedEvents);
            Assert.IsFalse(machine.IsInDelay);
        }

        [Test]
        public void SkipDelayAppliesAtOnce()
        {
            rig.GameOver.StateExecutionDelay = 1.4f;
            machine.Request(rig.Play);

            machine.Request(rig.GameOver);
            machine.SkipDelay();

            Assert.IsFalse(machine.IsInDelay);
            Assert.AreEqual(0f, rig.Sink.Last.TimeScale);
        }

        [Test]
        public void SceneChangeDuringTheDelayCancelsThePendingApply()
        {
            rig.GameOver.StateExecutionDelay = 1.4f;
            rig.GameOver.DisableStateOnSceneChange = true;
            machine.Request(rig.Play);
            machine.Request(rig.GameOver);
            rig.Sink.Applied.Clear();

            machine.LeaveOnSceneChange();
            rig.Clock.Advance(2.0);
            machine.Tick();

            Assert.IsNull(machine.Top);
            Assert.AreEqual(0, rig.Sink.Applied.Count);
        }

        // ---------- Scene change ----------

        [Test]
        public void SceneChangeLeavesOnlyStatesMarkedToLeave()
        {
            rig.Play.DisableStateOnSceneChange = true;
            rig.Pause.DisableStateOnSceneChange = true;
            machine.Request(rig.Play);
            machine.Request(rig.Pause);

            machine.LeaveOnSceneChange();
            Assert.IsNull(machine.Top);

            rig.MainMenu.DisableStateOnSceneChange = false;
            machine.Request(rig.MainMenu);
            machine.LeaveOnSceneChange();
            Assert.AreEqual(rig.MainMenu, machine.Top);
        }
    }
}
