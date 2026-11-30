using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The "Toggle input actions" setting on a state: the key opens and leaves the state with no requester in the scene.</summary>
    public class StateToggleInputTests
    {
        private MachineTestRig rig;
        private InputActionAsset asset;
        private InputActionReference pauseReference;
        private StateToggleInput toggleInput;
        private readonly List<Object> created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
            GameStates.Use(rig.Machine);
            BackPressLedger.ResetForNewPlaySession();
            StateTogglePressLedger.ResetForNewPlaySession();
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap map = asset.AddActionMap("Player");
            map.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            pauseReference = InputActionReference.Create(map.FindAction("Pause"));
            created.Add(asset);
            created.Add(pauseReference);
            rig.Pause.ToggleAction = pauseReference;
            toggleInput = new StateToggleInput(new List<StateSO> { rig.Pause, rig.Play });
            StateRequestRules.Perform(rig.Play, StateRequestKind.Enter, "test");
        }

        [TearDown]
        public void TearDown()
        {
            toggleInput.Stop();
            foreach (Object item in created)
            {
                Object.DestroyImmediate(item);
            }
            created.Clear();
            GameStates.ResetForNewPlaySession();
            rig.Dispose();
        }

        private void Press(double _time)
        {
            toggleInput.HandlePress(rig.Pause, _time);
            toggleInput.ResolvePresses();
        }

        [Test]
        public void APressOpensTheStateAndASecondPressLeavesIt()
        {
            Press(1d);
            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "the first press opens Pause");

            Press(2d);
            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "the second press leaves Pause");
        }

        [Test]
        public void ARankedStateStillRefusesAndTheKeyDoesNotForceItOpen()
        {
            StateRequestRules.Perform(rig.GameOver, StateRequestKind.Enter, "test");

            Press(1d);

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "Game Over outranks Pause, so the key is refused as before");
        }

        [Test]
        public void AStateWithoutAToggleActionIsNotListenedTo()
        {
            toggleInput.HandlePress(rig.Play, 1d);
            toggleInput.ResolvePresses();

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause));
        }

        [Test]
        public void ARequesterOnTheSameKeyAndTheStateTogglePressOnceTogether()
        {
            GameObject host = new GameObject("PauseKey");
            created.Add(host);
            InputToggleRequester requester = host.AddComponent<InputToggleRequester>();
            UnityEditor.SerializedObject serialized = new UnityEditor.SerializedObject(requester);
            serialized.FindProperty("state").objectReferenceValue = rig.Pause;
            serialized.FindProperty("kind").enumValueIndex = (int)StateRequestKind.Toggle;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            requester.HandlePress(5d);
            toggleInput.HandlePress(rig.Pause, 5d);
            requester.ResolvePress();
            toggleInput.ResolvePresses();

            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "one press, one request: Pause opened once and was not closed again");
        }

        [Test]
        public void ALeavePressOnTheSameKeyDoesNotStopTheToggleFromOpeningTheState()
        {
            rig.Pause.LeaveActions = new List<InputActionReference> { pauseReference };

            toggleInput.HandleLeavePress(rig.Pause, 1d);
            toggleInput.HandlePress(rig.Pause, 1d);
            toggleInput.ResolvePresses();

            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "Start is both the Toggle key and a Leave key of Pause: with Pause closed the press opens it");
        }

        [Test]
        public void ALeavePressAndAToggleOnTheSameKeyCloseTheOpenStateOnce()
        {
            rig.Pause.LeaveActions = new List<InputActionReference> { pauseReference };
            Press(1d);

            toggleInput.HandleLeavePress(rig.Pause, 2d);
            toggleInput.HandlePress(rig.Pause, 2d);
            toggleInput.ResolvePresses();

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "with Pause open the same press closes it once and does not open it again");
        }

        [Test]
        public void AToggleBeforeALeaveOnTheSameKeyStillClosesTheOpenStateOnce()
        {
            rig.Pause.LeaveActions = new List<InputActionReference> { pauseReference };
            Press(1d);

            toggleInput.HandlePress(rig.Pause, 2d);
            toggleInput.HandleLeavePress(rig.Pause, 2d);
            toggleInput.ResolvePresses();

            Assert.IsFalse(rig.Machine.IsActive(rig.Pause), "the order of the two presses does not matter: the open state closes once");
        }

        [Test]
        public void ALeaveAndAToggleOnTheSameKeyLeaveAStateThatIsCoveredAlone()
        {
            rig.Pause.LeaveActions = new List<InputActionReference> { pauseReference };
            Press(1d);
            StateRequestRules.Perform(rig.Settings_, StateRequestKind.Enter, "test");

            toggleInput.HandleLeavePress(rig.Pause, 3d);
            toggleInput.HandlePress(rig.Pause, 3d);
            toggleInput.ResolvePresses();

            Assert.IsTrue(rig.Machine.IsActive(rig.Pause), "Settings covers Pause, so a press meant for Pause does nothing to it");
            Assert.IsTrue(rig.Machine.IsActive(rig.Settings_), "and it does not close Settings either");
        }

        [Test]
        public void TheMapOfAToggleActionIsKeptOnInEveryStateThatOwnsInput()
        {
            toggleInput.Start();
            rig.Play.Effects.InputSource = StateEffectSource.Own;
            rig.Play.Effects.InputMaps = new List<InputActionReference>();
            List<StateSO> stack = new List<StateSO> { rig.Play };

            GameEffects effects = StateEffectResolver.Resolve(stack, NoStateTimeScale.KeepLast);

            CollectionAssert.Contains(effects.InputMaps, asset.FindActionMap("Player"), "Play lists no action, but the pause key must still work there");
        }

        [Test]
        public void ABrokenToggleActionWarnsAndNamesTheState()
        {
            InputActionReference broken = ScriptableObject.CreateInstance<InputActionReference>();
            created.Add(broken);
            rig.Play.ToggleAction = broken;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Play.*Toggle input actions"));
            new StateToggleInput(new List<StateSO> { rig.Play }).Start();
        }
    }
}
