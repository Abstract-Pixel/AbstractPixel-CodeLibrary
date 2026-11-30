using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The "Open and close" group: two lists of actions, the old single action moved into the list, rows that add and remove.</summary>
    public class StateOpenCloseGroupTests
    {
        private StateSO state;
        private InputActionAsset asset;
        private InputActionReference pause;

        [SetUp]
        public void SetUp()
        {
            state = ScriptableObject.CreateInstance<StateSO>();
            state.name = "Pause";
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            pause = InputActionReference.Create(asset.AddActionMap("Player").AddAction("Pause"));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(pause);
            Object.DestroyImmediate(asset);
            Object.DestroyImmediate(state);
        }

        [Test]
        public void TheOldSingleActionMovesIntoTheListSoSavedStatesKeepTheirKey()
        {
            state.ToggleAction = pause;

            bool moved = StateOpenCloseGroup.MoveOldAction(state);

            Assert.IsTrue(moved);
            CollectionAssert.AreEqual(new[] { pause }, state.ToggleActions);
            Assert.IsNull(state.ToggleAction);
            Assert.IsFalse(StateOpenCloseGroup.MoveOldAction(state), "a second call changes nothing");
        }

        [Test]
        public void AnOldActionAlreadyInTheListIsNotAddedTwice()
        {
            state.ToggleActions.Add(pause);
            state.ToggleAction = pause;

            StateOpenCloseGroup.MoveOldAction(state);

            Assert.AreEqual(1, state.ToggleActions.Count);
        }

        [Test]
        public void AnEmptyListSaysSoAndNamesTheFixAndAddingARowShowsARowThatSaysItIsEmpty()
        {
            SerializedObject data = new SerializedObject(state);
            StateActionRowsList list = new StateActionRowsList(data, nameof(StateSO.LeaveActions), "Leave with", "No leave action. Click Add action to start.", () => { });

            Label note = list.Q<Label>(className: "si-inherited");
            Assert.AreEqual(DisplayStyle.Flex, note.style.display.value);
            StringAssert.Contains("Add action", note.text);

            list.AddRow();

            Assert.AreEqual(1, state.LeaveActions.Count, "the Add action button adds one empty row");
            Assert.AreEqual(1, list.Query(className: "si-action-row").ToList().Count);
            Label rowNote = list.Q<Label>(className: "si-action-row-empty");
            Assert.AreEqual(DisplayStyle.Flex, rowNote.style.display.value);
            StringAssert.Contains("no action", rowNote.text);
        }

        [Test]
        public void TheGroupHasTheShortNameAndASentenceUnderIt()
        {
            SerializedObject data = new SerializedObject(state);
            StateOpenCloseGroup group = new StateOpenCloseGroup(data, () => { });

            Assert.AreEqual("Open and close", group.text);
            Assert.IsNotNull(group.Q<Label>(className: "si-inherited"));
        }
    }
}
