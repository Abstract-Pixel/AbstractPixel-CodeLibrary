using System.Linq;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-A: refusals say where and how to fix (F14), and a request refused by a higher state is tried again when that state leaves (F01).</summary>
    public class MachineRefusalTests
    {
        private const string SettingsPlace = "Project Settings > Abstract Pixel > Game Management";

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

        private string LastReason()
        {
            return rig.Records.Last().Reason;
        }

        private string StackNames()
        {
            return string.Join(",", machine.Stack.Select(_state => _state.name));
        }

        [Test]
        public void F14_NoStateNamesTheInspector()
        {
            machine.Request(null, "test");

            StringAssert.Contains("no state was given", LastReason());
            StringAssert.Contains("Inspector", LastReason());
        }

        [Test]
        public void F14_StateMissingFromTheCatalogNamesThePlaceAndTheFix()
        {
            StateSO stranger = rig.MakeState("Stranger", 1f);

            machine.Request(stranger);

            StringAssert.Contains("not in the state catalog", LastReason());
            StringAssert.Contains("Add it to the state list", LastReason());
            StringAssert.Contains(SettingsPlace, LastReason());
        }

        [Test]
        public void F14_NullCatalogSaysTheSettingsHaveNoStateList()
        {
            rig.Settings.Catalog = null;

            machine.Request(rig.Play);

            StringAssert.DoesNotContain("not in the state catalog", LastReason());
            StringAssert.Contains("no state list", LastReason());
            StringAssert.Contains(SettingsPlace, LastReason());
        }

        [Test]
        public void F14_RequestDuringADelayNamesTheWayOut()
        {
            rig.GameOver.StateExecutionDelay = 1f;
            machine.Request(rig.GameOver);

            machine.Request(rig.GameWin);

            StringAssert.Contains("execution delay", LastReason());
            StringAssert.Contains("SkipDelay", LastReason());
        }

        [Test]
        public void F14_WrongParentNamesTheParentsAndTheFix()
        {
            machine.Request(rig.Play);

            machine.Request(rig.Settings_);

            StringAssert.Contains("needs MainMenu or Pause on top", LastReason());
            StringAssert.Contains("Parents", LastReason());
        }

        [Test]
        public void F14_SubStateWithOnlyEmptyParentsDoesNotPrintAnEmptyName()
        {
            StateSO orphan = rig.MakeState("Orphan", 1f);
            orphan.Parents.Add(null);
            rig.Catalog.States.Add(orphan);

            machine.Request(orphan);

            StringAssert.DoesNotContain("needs  on top", LastReason());
            StringAssert.Contains("Parents", LastReason());
            StringAssert.Contains("Orphan", LastReason());
        }

        [Test]
        public void F14_LowerMainStateNamesTheHigherOneAndThePlaceToReorder()
        {
            machine.Request(rig.GameOver);

            machine.Request(rig.Play);

            StringAssert.Contains("GameOver is higher", LastReason());
            StringAssert.Contains(SettingsPlace, LastReason());
        }

        [Test]
        public void F01_RequestRefusedByAHigherStateIsEnteredWhenThatStateLeavesOnASceneChange()
        {
            rig.MainMenu.DisableStateOnSceneChange = true;
            machine.Request(rig.MainMenu);
            machine.Request(rig.Play, "level start");
            Assert.AreEqual("MainMenu", StackNames());

            machine.LeaveOnSceneChange();

            Assert.AreEqual("Play", StackNames());
            Assert.AreEqual("level start", rig.Records.Last(_record => _record.Kind == TransitionKind.Entered).Requester);
        }

        [Test]
        public void F01_RequestRefusedByAHigherStateIsEnteredWhenThatStateIsLeft()
        {
            machine.Request(rig.GameOver);
            machine.Request(rig.Play, "restart");

            machine.Leave(rig.GameOver);

            Assert.AreEqual("Play", StackNames());
        }

        [Test]
        public void F01_OnlyTheNewestRefusedRequestOfOneRequesterIsKept()
        {
            machine.Request(rig.GameOver);
            machine.Request(rig.Play, "same requester");
            machine.Request(rig.MainMenu, "same requester");

            machine.Leave(rig.GameOver);

            Assert.AreEqual("MainMenu", StackNames());
        }

        [Test]
        public void F01_RefusalForAnotherReasonIsNotKept()
        {
            rig.GameOver.StateExecutionDelay = 1f;
            machine.Request(rig.GameOver);
            machine.Request(rig.GameWin, "too early");

            rig.Clock.Advance(2.0);
            machine.Tick();
            machine.Leave(rig.GameOver);

            Assert.AreEqual(string.Empty, StackNames());
        }
    }
}
