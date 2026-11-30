using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F29: turning "Is sub-state" off removes the parents, so the Inspector says so and says Undo brings them back.</summary>
    public class SubStateOffNoteTests
    {
        private StateSO state;
        private StateInfoSection section;

        [SetUp]
        public void SetUp()
        {
            state = ScriptableObject.CreateInstance<StateSO>();
            section = new StateInfoSection(new SerializedObject(state), _ticked => { });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(state);
        }

        private Label FindNote()
        {
            return section.Query<Label>().Where(_label => _label.text.Contains("Undo")).First();
        }

        [Test]
        public void F29_NoNoteBeforeParentsAreRemoved()
        {
            section.Refresh(false);

            Label note = FindNote();
            Assert.IsTrue(note == null || note.resolvedStyle.display == DisplayStyle.None || note.style.display == DisplayStyle.None);
        }

        [Test]
        public void F29_NoteNamesTheRemovedParentsAndUndo()
        {
            section.NoteRemovedParents(2);
            section.Refresh(false);

            Label note = FindNote();
            Assert.IsNotNull(note);
            Assert.AreEqual(DisplayStyle.Flex, note.style.display.value);
            StringAssert.Contains("2 parents", note.text);
        }

        [Test]
        public void F29_NoteIsGoneOnceTheStateIsASubStateAgain()
        {
            section.NoteRemovedParents(1);
            section.Refresh(true);

            Assert.AreEqual(DisplayStyle.None, FindNote().style.display.value);
        }
    }
}
