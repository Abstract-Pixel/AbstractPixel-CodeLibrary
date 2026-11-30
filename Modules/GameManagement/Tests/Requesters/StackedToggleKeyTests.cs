using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>
    /// Which key does what when states are stacked: a Toggle press leaves a state only while it is on top, and a state with several
    /// toggle actions and a "Leave State input actions" list listens to all of them.
    /// </summary>
    public class StackedToggleKeyTests
    {
        private MachineTestRig rig;
        private InputActionAsset asset;
        private InputActionReference playKey;
        private InputActionReference pauseKey;
        private InputActionReference gamepadStart;
        private InputActionReference backKey;
        private StateToggleInput input;
        private readonly List<Object> created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            GameStates.Use(rig.Machine);
            BackPressLedger.ResetForNewPlaySession();
            StateTogglePressLedger.ResetForNewPlaySession();
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            created.Add(asset);
            InputActionMap map = asset.AddActionMap("Player");
            playKey = Reference(map.AddAction("PlayKey", InputActionType.Button, "<Keyboard>/p"));
            pauseKey = Reference(map.AddAction("PauseKey", InputActionType.Button, "<Keyboard>/escape"));
            gamepadStart = Reference(map.AddAction("Start", InputActionType.Button, "<Gamepad>/start"));
            backKey = Reference(map.AddAction("Back", InputActionType.Button, "<Keyboard>/backspace"));
            input = new StateToggleInput(new List<StateSO> { rig.Settings_, rig.Pause, rig.Play });
            StateRequestRules.Perform(rig.Play, StateRequestKind.Enter, "test");
        }

        [TearDown]
        public void TearDown()
        {
            input.Stop();
            foreach (Object item in created)
            {
                Object.DestroyImmediate(item);
            }
            created.Clear();
            GameStates.ResetForNewPlaySession();
            rig.Dispose();
        }

        private InputActionReference Reference(InputAction _action)
        {
            InputActionReference reference = InputActionReference.Create(_action);
            created.Add(reference);
            return reference;
        }

        private void PressToggle(StateSO _state, double _time)
        {
            input.HandlePress(_state, _time);
            input.ResolvePresses();
        }

        private void PressLeave(StateSO _state, double _time)
        {
            input.HandleLeavePress(_state, _time);
            input.ResolvePresses();
        }

        [Test]
        public void PlayKeyWhilePauseIsOnTopLeavesPlayAloneAndSaysWhy()
        {
            rig.Play.ToggleActions.Add(playKey);
            rig.Pause.ToggleActions.Add(pauseKey);
            PressToggle(rig.Pause, 1d);
            Assert.AreEqual(rig.Pause, rig.Machine.Top);

            LogAssert.Expect(LogType.Log, new System.Text.RegularExpressions.Regex("Play is active, but Pause is on top of it"));
            PressToggle(rig.Play, 2d);

            Assert.IsTrue(rig.Machine.IsActive(rig.Play), "Play stays under Pause");
            Assert.IsTrue(rig.Machine.IsActive(rig.Pause));
        }

        [Test]
        public void PauseKeyWhilePauseIsOnTopLeavesPause()
        {
            rig.Pause.ToggleActions.Add(pauseKey);
            PressToggle(rig.Pause, 1d);

            PressToggle(rig.Pause, 2d);

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause));
            Assert.IsTrue(rig.Machine.IsActive(rig.Play));
        }

        [Test]
        public void PlayKeyWhilePlayIsOnTopLeavesPlay()
        {
            rig.Play.ToggleActions.Add(playKey);

            PressToggle(rig.Play, 1d);

            Assert.IsFalse(rig.Machine.IsActive(rig.Play));
        }

        [Test]
        public void TwoDifferentKeysOnTwoStatesEachActOnlyWhileTheirStateIsOnTop()
        {
            rig.Play.ToggleActions.Add(playKey);
            rig.Pause.ToggleActions.Add(pauseKey);

            PressToggle(rig.Pause, 1d);
            LogAssert.Expect(LogType.Log, new System.Text.RegularExpressions.Regex("Play is active, but Pause is on top"));
            PressToggle(rig.Play, 2d);
            Assert.IsTrue(rig.Machine.IsActive(rig.Play), "the Play key did nothing while Pause was open");

            PressToggle(rig.Pause, 3d);
            Assert.IsFalse(rig.Machine.IsActive(rig.Pause));
            PressToggle(rig.Play, 4d);
            Assert.IsFalse(rig.Machine.IsActive(rig.Play), "with Pause closed the Play key leaves Play");
        }

        [Test]
        public void TheSameActionOnTwoStatesIsOnePressAndEachStateIsJudgedOnItsOwn()
        {
            rig.Play.ToggleActions.Add(pauseKey);
            rig.Pause.ToggleActions.Add(pauseKey);
            PressToggle(rig.Pause, 1d);
            Assert.AreEqual(rig.Pause, rig.Machine.Top);

            input.HandlePress(rig.Play, 2d);
            input.HandlePress(rig.Pause, 2d);
            LogAssert.Expect(LogType.Log, new System.Text.RegularExpressions.Regex("Play is active, but Pause is on top"));
            Assert.DoesNotThrow(() => input.ResolvePresses());

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "Pause was on top, so it left");
            Assert.IsTrue(rig.Machine.IsActive(rig.Play), "one press never walks down the stack: Play stays");
        }

        [Test]
        public void AToggleButtonOrRequesterOnPlayAlsoDoesNothingWhilePauseIsOnTop()
        {
            StateRequestRules.Perform(rig.Pause, StateRequestKind.Enter, "test");

            LogAssert.Expect(LogType.Log, new System.Text.RegularExpressions.Regex("button"));
            StateRequestRules.Perform(rig.Play, StateRequestKind.Toggle, "button");

            Assert.IsTrue(rig.Machine.IsActive(rig.Play));
        }

        [Test]
        public void EnteringStillWorksAsBefore()
        {
            StateRequestRules.Perform(rig.Play, StateRequestKind.Toggle, "button");
            Assert.IsFalse(rig.Machine.IsActive(rig.Play), "Play on top leaves");

            StateRequestRules.Perform(rig.Play, StateRequestKind.Toggle, "button");
            Assert.IsTrue(rig.Machine.IsActive(rig.Play), "inactive Play enters");
        }

        [Test]
        public void EitherToggleActionOfAStateOpensIt()
        {
            rig.Pause.ToggleActions.Add(pauseKey);
            rig.Pause.ToggleActions.Add(gamepadStart);
            input.Start();
            Assert.AreEqual(2, StateInputActions.TogglesOf(rig.Pause).Count);

            PressToggle(rig.Pause, 1d);
            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "the first action opens it");
            PressToggle(rig.Pause, 2d);
            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "the first action closes it");
        }

        [Test]
        public void TwoActionsOfOneStateOnTheSamePressTimeSendOneRequest()
        {
            rig.Pause.ToggleActions.Add(pauseKey);
            rig.Pause.ToggleActions.Add(gamepadStart);

            input.HandlePress(rig.Pause, 1d);
            input.HandlePress(rig.Pause, 1d);
            input.ResolvePresses();

            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "opened once, not opened and closed again");
        }

        [Test]
        public void ALeaveWithPressClosesTheStateOnlyWhileItIsOnTopAndNeverOpensIt()
        {
            rig.Pause.LeaveActions.Add(backKey);

            PressLeave(rig.Pause, 1d);
            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "a Leave press never opens a state");

            StateRequestRules.Perform(rig.Pause, StateRequestKind.Enter, "test");
            PressLeave(rig.Pause, 2d);
            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "Pause on top leaves");
        }

        [Test]
        public void OneBackPressClosesSettingsButNotPauseUnderIt()
        {
            rig.Pause.LeaveActions.Add(backKey);
            rig.Settings_.LeaveActions.Add(backKey);
            StateRequestRules.Perform(rig.Pause, StateRequestKind.Enter, "test");
            StateRequestRules.Perform(rig.Settings_, StateRequestKind.Enter, "test");
            Assert.AreEqual(rig.Settings_, rig.Machine.Top);

            input.HandleLeavePress(rig.Pause, 5d);
            input.HandleLeavePress(rig.Settings_, 5d);
            input.ResolvePresses();

            Assert.IsFalse(rig.Machine.IsActive(rig.Settings_));
            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "one press goes back one step");
        }

        [Test]
        public void AStateThatListsTheSameKeyInToggleAndLeaveActsOncePerPress()
        {
            rig.Pause.ToggleActions.Add(pauseKey);
            rig.Pause.LeaveActions.Add(pauseKey);
            PressToggle(rig.Pause, 1d);

            input.HandlePress(rig.Pause, 2d);
            input.HandleLeavePress(rig.Pause, 2d);
            input.ResolvePresses();

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause));
            Assert.IsTrue(rig.Machine.IsActive(rig.Play), "no second leave took Play away");
        }

        [Test]
        public void AStateSavedWithTheOldSingleActionStillHasItsKey()
        {
            rig.Pause.ToggleAction = pauseKey;

            Assert.AreEqual(1, StateInputActions.TogglesOf(rig.Pause).Count);
            PressToggle(rig.Pause, 1d);
            Assert.IsTrue(rig.Machine.IsActive(rig.Pause));
        }

        [Test]
        public void AnEmptyRowWarnsAndNamesTheStateAndTheList()
        {
            rig.Pause.LeaveActions.Add(null);

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Pause.*Leave State input actions"));
            input = new StateToggleInput(new List<StateSO> { rig.Pause });
            input.Start();
        }
    }
}
