using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-A: the driver is made again when it was destroyed (F07), a machine given to Use is driven (F08), and an input source set early is kept (F13).</summary>
    public class DriverRecoveryTests
    {
        private MachineTestRig rig;

        [SetUp]
        public void SetUp()
        {
            GameStateDriver.ResetForTests();
            GameStateDriver.DriveOutsidePlayMode = true;
            rig = new MachineTestRig();
        }

        [TearDown]
        public void TearDown()
        {
            GameStates.ResetForNewPlaySession();
            GameStateDriver.DestroyForTests();
            GameStateDriver.DriveOutsidePlayMode = false;
            GameStateDriver.ResetForTests();
            GameCursorController.StopUsingMachineCursor();
            GameHud.ResetForNewPlaySession();
            rig.Dispose();
        }

        [Test]
        public void F07_DestroyedDriverIsMadeAgainAndTheDelayEnds()
        {
            GameStates.Use(rig.Machine);
            Assert.IsNotNull(GameStateDriver.Current, "Use must start a driver.");
            Object.DestroyImmediate(GameStateDriver.Current.gameObject);
            rig.GameOver.StateExecutionDelay = 1.4f;

            GameStates.Request(rig.Play);
            GameStates.Request(rig.GameOver);
            Assert.IsTrue(rig.Machine.IsInDelay);
            rig.Clock.Advance(2.0);
            Assert.IsNotNull(GameStateDriver.Current, "The request made a new driver.");
            GameStateDriver.Current.Step(0f);

            Assert.IsFalse(rig.Machine.IsInDelay);
        }

        [Test]
        public void F08_MachineGivenToUseIsTickedSoItsDelayEnds()
        {
            GameStates.Use(rig.Machine);
            rig.GameOver.StateExecutionDelay = 1.4f;
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.GameOver);
            rig.Clock.Advance(2.0);

            GameStateDriver.Current.Step(0f);

            Assert.IsFalse(rig.Machine.IsInDelay);
        }

        [Test]
        public void F08_MachineGivenToUseLeavesStatesOnASceneChange()
        {
            rig.MainMenu.DisableStateOnSceneChange = true;
            GameStates.Use(rig.Machine);
            rig.Machine.Request(rig.MainMenu);

            GameStateDriver.Current.HandleSceneChanged();

            Assert.IsFalse(rig.Machine.IsActive(rig.MainMenu));
        }

        [Test]
        public void F08_AnOlderMachineIsNoLongerDriven()
        {
            MachineTestRig second = new MachineTestRig();
            try
            {
                GameStates.Use(rig.Machine);
                GameStates.Use(second.Machine);
                rig.GameOver.StateExecutionDelay = 1f;
                second.GameOver.StateExecutionDelay = 1f;
                rig.Machine.Request(rig.GameOver);
                second.Machine.Request(second.GameOver);
                rig.Clock.Advance(2.0);
                second.Clock.Advance(2.0);

                GameStateDriver.Current.Step(0f);

                Assert.IsTrue(rig.Machine.IsInDelay, "The old machine has no driver any more.");
                Assert.IsFalse(second.Machine.IsInDelay);
            }
            finally
            {
                second.Dispose();
            }
        }

        [Test]
        public void F13_InputSourceGivenBeforeTheMachineExistsIsUsedByTheMachineBuiltLater()
        {
            InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputAction action = asset.AddActionMap("Gameplay").AddAction("Move");
            InputActionReference reference = InputActionReference.Create(action);
            rig.Play.Effects.InputSource = StateEffectSource.Own;
            rig.Play.Effects.InputMaps.Add(reference);
            RecordingInputSource source = new RecordingInputSource();

            GameStateDriver.UseInputSource(source);
            GameStateMachine machine = GameStateDriver.CreateMachine(rig.Settings);
            machine.Request(rig.Play);

            Assert.AreEqual(1, source.Calls.Count);
            Object.DestroyImmediate(reference);
            Object.DestroyImmediate(asset);
        }
    }
}
