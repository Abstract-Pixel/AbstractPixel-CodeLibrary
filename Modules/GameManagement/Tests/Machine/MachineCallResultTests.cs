using System.Linq;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 14-6: Request, Leave and LeaveTop say what happened, and the answer matches the journal.</summary>
    public class MachineCallResultTests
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
            GameStates.Use(null);
            rig.Dispose();
        }

        [Test]
        public void ARequestThatOpensTheStateIsApplied()
        {
            StateCallResult result = machine.Request(rig.Play, "test");

            Assert.AreEqual(StateCallOutcome.Applied, result.Outcome);
            Assert.IsTrue(machine.IsActive(rig.Play));
        }

        [Test]
        public void ARequestForAnActiveStateIsIgnored()
        {
            machine.Request(rig.Play, "test");

            Assert.AreEqual(StateCallOutcome.Ignored, machine.Request(rig.Play, "again").Outcome);
        }

        [Test]
        public void ARefusalCarriesTheJournalReason()
        {
            StateCallResult result = machine.Request(null, "test");

            Assert.AreEqual(StateCallOutcome.Refused, result.Outcome);
            Assert.AreEqual(rig.Records.Last().Reason, result.Reason);
        }

        [Test]
        public void ARequestHeldBackByAHigherStateIsWaitingWithTheJournalReason()
        {
            machine.Request(rig.GameOver, "test");

            StateCallResult result = machine.Request(rig.Play, "test");

            Assert.AreEqual(StateCallOutcome.Waiting, result.Outcome);
            Assert.AreEqual(rig.Records.Last().Reason, result.Reason);
            Assert.IsFalse(machine.IsActive(rig.Play));
        }

        [Test]
        public void ALeaveThatClosesTheStateIsAppliedAndOneForAnInactiveStateIsIgnored()
        {
            machine.Request(rig.Play, "test");

            Assert.AreEqual(StateCallOutcome.Applied, machine.Leave(rig.Play, "test").Outcome);
            Assert.AreEqual(StateCallOutcome.Ignored, machine.Leave(rig.Play, "test").Outcome);
        }

        [Test]
        public void ACallMadeWhileAStepRunsIsQueued()
        {
            StateCallResult inner = default(StateCallResult);
            machine.Changed += _record =>
            {
                if (_record.Kind == TransitionKind.Entered && _record.State == rig.Play)
                {
                    inner = machine.Request(rig.Pause, "inner");
                }
            };

            machine.Request(rig.Play, "test");

            Assert.AreEqual(StateCallOutcome.Queued, inner.Outcome);
        }

        [Test]
        public void LeaveTopClosesTheTopStateAndWithNothingActiveIsIgnored()
        {
            machine.Request(rig.Play, "test");
            machine.Request(rig.Pause, "test");

            Assert.AreEqual(StateCallOutcome.Applied, machine.LeaveTop("test").Outcome);
            Assert.AreEqual(rig.Play, machine.Top);

            machine.LeaveTop("test");
            int recordsBefore = rig.Records.Count;

            Assert.AreEqual(StateCallOutcome.Ignored, machine.LeaveTop("test").Outcome);
            Assert.AreEqual(recordsBefore, rig.Records.Count);
        }

        [Test]
        public void TheStaticCallsGiveTheSameAnswers()
        {
            GameStates.Use(machine);

            StateCallResult opened = GameStates.Request(rig.Play, "test");
            StateCallResult closed = GameStates.LeaveTop("test");

            Assert.IsTrue(opened.WasApplied);
            Assert.AreEqual(StateCallOutcome.Applied, closed.Outcome);
            Assert.AreEqual(StateCallOutcome.Ignored, GameStates.Leave(rig.Play, "test").Outcome);
        }
    }
}
