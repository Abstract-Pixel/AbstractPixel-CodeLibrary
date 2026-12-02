using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>The shared blocks (chip panel, try-it, step-through): their rules, with made-up content that names no module.</summary>
    public class DocsBlocksTests
    {
        // A button that is not in a window gets no pointer events, so the test calls what its click would call.
        private static void Click(Button _button)
        {
            FieldInfo clickedField = typeof(Clickable).GetField("clicked", BindingFlags.Instance | BindingFlags.NonPublic);
            Action clicked = (Action)clickedField.GetValue(_button.clickable);
            clicked.Invoke();
        }

        private static DocsTryItOutcome Outcome(bool _succeeded)
        {
            return new DocsTryItOutcome(_succeeded, _succeeded ? "worked" : "failed", new List<string> { "a log line" }, "file.txt", "text");
        }

        private static DocsStagePlace Place(string _id, int _column, int _row)
        {
            return new DocsStagePlace(_id, _id, _column, _row);
        }

        private static DocsStepThroughStep Step(params DocsStagePlace[] _places)
        {
            return new DocsStepThroughStep("title", "text", _places);
        }

        [Test]
        public void ALessonThatThrowsBecomesAFailedOutcome()
        {
            DocsTryItLesson lesson = new DocsTryItLesson("Broken", "good", "mistake", "", "", _isMistake => throw new InvalidOperationException("boom"));
            DocsTryItOutcome outcome = lesson.Execute(false);
            Assert.IsFalse(outcome.Succeeded);
            StringAssert.Contains("boom", outcome.LogLines[0]);
        }

        [Test]
        public void ALessonGetsTheVersionTheReaderPicked()
        {
            DocsTryItLesson lesson = new DocsTryItLesson("Lesson", "good", "mistake", "int good;", "int bad;", _isMistake => Outcome(!_isMistake));
            Assert.IsTrue(lesson.Execute(false).Succeeded);
            Assert.IsFalse(lesson.Execute(true).Succeeded);
        }

        [Test]
        public void PickingAChipFillsThePanelWithThatChip()
        {
            List<DocsChipChoice> choices = new List<DocsChipChoice>
            {
                new DocsChipChoice("One", _panel => _panel.Add(new Label("first"))),
                new DocsChipChoice("Two", _panel => _panel.Add(new Label("second")))
            };
            VisualElement root = DocsChipPanel.Create(choices);
            Assert.AreEqual("first", root.Q<Label>().text);
            Click(root.Query<Button>(className: DocsChipPanel.ChipClass).ToList()[1]);
            Assert.AreEqual("second", root.Q<Label>().text);
            Assert.AreEqual(1, root.Query<Button>(className: DocsChipPanel.SelectedClass).ToList().Count);
        }

        [Test]
        public void RunShowsAGreenOrRedResultForTheChosenVersion()
        {
            DocsTryItLesson lesson = new DocsTryItLesson("Lesson", "good", "mistake", "int good;", "int bad;", _isMistake => Outcome(!_isMistake));
            VisualElement block = DocsTryItBlock.Create(new List<DocsTryItLesson> { lesson }, new DocsTypeColours(new string[0]));
            Click(block.Q<Button>(className: DocsTryItBlock.RunButtonClass));
            Assert.IsNotNull(block.Q<Label>(className: "docs-tryit-result-ok"));
            Click(block.Query<Button>(className: DocsTabRow.TabClass).ToList()[2]);
            Assert.IsNull(block.Q<Label>(className: DocsTryItBlock.ResultClass), "Switching version clears the old result.");
            Click(block.Q<Button>(className: DocsTryItBlock.RunButtonClass));
            Assert.IsNotNull(block.Q<Label>(className: "docs-tryit-result-bad"));
        }

        [Test]
        public void TwoChipsInOneCellAreReported()
        {
            List<DocsStepThroughStep> steps = new List<DocsStepThroughStep> { Step(Place("a", 0, 0), Place("b", 0, 0)) };
            StringAssert.Contains("share the cell", DocsStepThroughLayout.FirstOverlap(steps));
        }

        [Test]
        public void ChipsThatCrossWhileSlidingAreReported()
        {
            List<DocsStepThroughStep> steps = new List<DocsStepThroughStep>
            {
                Step(Place("a", 0, 0), Place("b", 1, 0)),
                Step(Place("a", 1, 0), Place("b", 0, 0))
            };
            StringAssert.Contains("touch", DocsStepThroughLayout.FirstOverlap(steps));
        }

        [Test]
        public void ChipsThatMoveApartAreClean()
        {
            List<DocsStepThroughStep> steps = new List<DocsStepThroughStep>
            {
                Step(Place("a", 0, 0), Place("b", 2, 1)),
                Step(Place("a", 1, 0), Place("b", 2, 1))
            };
            Assert.IsNull(DocsStepThroughLayout.FirstOverlap(steps));
        }

        [Test]
        public void NextAndBackMoveThroughTheSteps()
        {
            List<DocsStepThroughStep> steps = new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("First", "one", new[] { Place("a", 0, 0) }),
                new DocsStepThroughStep("Second", "two", new[] { Place("a", 1, 0) })
            };
            VisualElement block = DocsStepThroughBlock.Create(steps);
            Assert.AreEqual("First", block.Q<Label>(className: "docs-stage-title").text);
            Click(block.Q<Button>(className: DocsStepThroughBlock.NextButtonClass));
            Assert.AreEqual("Second", block.Q<Label>(className: "docs-stage-title").text);
            Assert.IsFalse(block.Q<Button>(className: DocsStepThroughBlock.NextButtonClass).enabledSelf);
            Click(block.Q<Button>(className: DocsStepThroughBlock.BackButtonClass));
            Assert.AreEqual("First", block.Q<Label>(className: "docs-stage-title").text);
        }
    }
}
