using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The same action twice in one list, or in both Toggle and Leave State input actions: found, described, and fixed by removing the extra one.</summary>
    public class StateOpenCloseDuplicatesTests
    {
        private StateSO state;
        private InputActionAsset asset;
        private InputActionReference pause;
        private InputActionReference back;

        [SetUp]
        public void SetUp()
        {
            state = ScriptableObject.CreateInstance<StateSO>();
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap map = asset.AddActionMap("UI");
            pause = InputActionReference.Create(map.AddAction("Pause"));
            back = InputActionReference.Create(map.AddAction("Back"));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(pause);
            Object.DestroyImmediate(back);
            Object.DestroyImmediate(asset);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void DifferentActionsAndEmptyRowsAreNotDuplicates()
        {
            state.ToggleActions.Add(pause);
            state.ToggleActions.Add(null);
            state.ToggleActions.Add(null);
            state.LeaveActions.Add(back);

            Assert.AreEqual(0, StateOpenCloseDuplicates.Find(state).Count);
        }

        [Test]
        public void TheSameActionTwiceInOneListIsFoundAndTheFixKeepsTheFirst()
        {
            state.LeaveActions.Add(back);
            state.LeaveActions.Add(back);

            System.Collections.Generic.List<string> found = StateOpenCloseDuplicates.Find(state);

            Assert.AreEqual(1, found.Count);
            StringAssert.Contains("Leave State input actions", found[0]);
            StringAssert.Contains("Back", found[0]);
            Assert.AreEqual(1, StateOpenCloseDuplicates.Fix(state));
            Assert.AreEqual(1, state.LeaveActions.Count);
            Assert.AreEqual(0, StateOpenCloseDuplicates.Find(state).Count);
        }

        [Test]
        public void TwoReferencesToTheSameActionCountAsOne()
        {
            InputActionReference second = InputActionReference.Create(pause.action);
            state.ToggleActions.Add(pause);
            state.ToggleActions.Add(second);

            Assert.AreEqual(1, StateOpenCloseDuplicates.Find(state).Count);
            Object.DestroyImmediate(second);
        }

        [Test]
        public void TheSameActionInToggleAndLeaveWithIsRemovedFromLeaveWith()
        {
            state.ToggleActions.Add(pause);
            state.LeaveActions.Add(pause);
            state.LeaveActions.Add(back);

            System.Collections.Generic.List<string> found = StateOpenCloseDuplicates.Find(state);

            Assert.AreEqual(1, found.Count);
            StringAssert.Contains("both", found[0]);
            StateOpenCloseDuplicates.Fix(state);
            CollectionAssert.AreEqual(new[] { pause }, state.ToggleActions);
            CollectionAssert.AreEqual(new[] { back }, state.LeaveActions);
        }
    }
}
