using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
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
            StateActionRowsList list = new StateActionRowsList(data, nameof(StateSO.LeaveActions), "Leave State input actions", "No leave action. Click + to start.", () => { });

            Label note = list.Q<Label>(className: "si-list-empty");
            Assert.AreEqual(DisplayStyle.Flex, note.style.display.value);
            StringAssert.Contains("+", note.text);

            list.AddRow();

            Assert.AreEqual(1, state.LeaveActions.Count, "the + button adds one empty row");
            Assert.AreEqual(1, list.Query(className: "si-action-row").ToList().Count);
            HelpBox rowNote = list.Q<HelpBox>(className: "si-action-row-warning");
            Assert.AreEqual(DisplayStyle.Flex, rowNote.style.display.value);
            StringAssert.Contains("no action", rowNote.text);
            Assert.IsTrue(list.Q<ObjectField>().ClassListContains("si-action-row-missing"), "the empty field gets the amber outline");
        }

        [Test]
        public void TheGroupHasTheShortNameAndASentenceUnderIt()
        {
            SerializedObject data = new SerializedObject(state);
            StateOpenCloseGroup group = new StateOpenCloseGroup(data, () => { });

            Assert.AreEqual("Open and close", group.text);
            Assert.IsNotNull(group.Q<Label>(className: "si-inherited"));
        }

        [Test]
        public void EachListIsItsOwnFoldoutPanelWithACountAndNumberedRows()
        {
            state.ToggleActions.Add(pause);
            state.ToggleActions.Add(null);
            SerializedObject data = new SerializedObject(state);
            StateOpenCloseGroup group = new StateOpenCloseGroup(data, () => { });

            Assert.AreEqual(2, group.Query<StateListPanel>().ToList().Count, "one panel per list, each opens and closes alone");
            StateActionRowsList toggles = group.Query<StateActionRowsList>().ToList()[0];
            Assert.AreEqual("gm-state-ToggleActions", toggles.Q<Foldout>().viewDataKey);
            Assert.AreEqual(2, toggles.Q<IntegerField>(className: "si-count").value);
            System.Collections.Generic.List<Label> pills = toggles.Query<Label>(className: "si-rank").ToList();
            Assert.AreEqual(2, pills.Count);
            Assert.AreEqual("1", pills[0].text);
            Assert.AreEqual("2", pills[1].text);
        }

[Test]        public void EachListHasItsOwnHelpBoxAboveIt()        {            StateOpenCloseGroup group = new StateOpenCloseGroup(new SerializedObject(state), () => { });            System.Collections.Generic.List<VisualElement> order = group.Children().ToList();            int toggleHelp = order.FindIndex(_element => _element is ClosableHelpBox);            Assert.Greater(toggleHelp, -1);            Assert.IsInstanceOf<StateActionRowsList>(order[toggleHelp + 1]);            Assert.AreEqual("Toggle input actions", order[toggleHelp + 1].Q<Foldout>().text);            Assert.IsInstanceOf<ClosableHelpBox>(order[toggleHelp + 2]);            Assert.AreEqual("Leave State input actions", order[toggleHelp + 3].Q<Foldout>().text);            StringAssert.DoesNotContain("Leave", ToggleHelpText(order[toggleHelp]));        }        private static string ToggleHelpText(VisualElement _box)        {            return _box.Q<Label>().text;        }
        [Test]
        public void TheCountFollowsAddAndRemove()
        {
            SerializedObject data = new SerializedObject(state);
            StateActionRowsList list = new StateActionRowsList(data, nameof(StateSO.LeaveActions), "Leave State input actions", "none", () => { });

            list.AddRow();
            list.AddRow();

            Assert.AreEqual(2, list.Q<IntegerField>(className: "si-count").value);
        }

        [Test]
        public void ADuplicateActionShowsAHintWithAFixInTheGroup()
        {
            state.LeaveActions.Add(pause);
            state.LeaveActions.Add(pause);
            SerializedObject data = new SerializedObject(state);
            StateOpenCloseGroup group = new StateOpenCloseGroup(data, () => { });

            Assert.AreEqual(1, group.Query<HelpBox>(className: "si-duplicate-hint").ToList().Count);
            StateOpenCloseDuplicates.Fix(state);
            data.Update();
            group.Refresh();
            Assert.AreEqual(0, group.Query<HelpBox>(className: "si-duplicate-hint").ToList().Count);
        }
    }
}
