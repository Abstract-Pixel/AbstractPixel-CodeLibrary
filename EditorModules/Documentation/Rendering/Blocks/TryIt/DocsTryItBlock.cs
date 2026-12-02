using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The try-it block: lesson chips, a "Good way" and a "Common mistake" version, a Run button, a green or red result
    /// line, a small grey log and the file the run wrote. Three controls, no typing. It knows nothing about what a
    /// lesson does; <see cref="DocsTryItLesson"/> brings that.
    /// </summary>
    public static class DocsTryItBlock
    {
        public const string RunButtonClass = "docs-tryit-run";
        public const string VersionButtonClass = "docs-tryit-version";
        public const string ResultClass = "docs-tryit-result";

        public static VisualElement Create(IList<DocsTryItLesson> _lessons)
        {
            List<DocsChipChoice> choices = new List<DocsChipChoice>();
            foreach (DocsTryItLesson lesson in _lessons)
            {
                DocsTryItLesson picked = lesson;
                choices.Add(new DocsChipChoice(lesson.Title, _panel => FillLesson(_panel, picked)));
            }
            VisualElement block = DocsChipPanel.Create(choices);
            block.AddToClassList("docs-tryit");
            return block;
        }

        private static void FillLesson(VisualElement _panel, DocsTryItLesson _lesson)
        {
            bool isMistake = false;
            VisualElement versions = new VisualElement();
            versions.AddToClassList("docs-tryit-versions");
            Button goodButton = new Button();
            goodButton.text = "Good way";
            Button mistakeButton = new Button();
            mistakeButton.text = "Common mistake";
            goodButton.AddToClassList(VersionButtonClass);
            mistakeButton.AddToClassList(VersionButtonClass);
            versions.Add(goodButton);
            versions.Add(mistakeButton);
            _panel.Add(versions);

            Label description = new Label();
            description.AddToClassList("docs-text");
            _panel.Add(description);

            Button runButton = new Button();
            runButton.text = "Run";
            runButton.AddToClassList(RunButtonClass);
            _panel.Add(runButton);

            VisualElement outcomeArea = new VisualElement();
            _panel.Add(outcomeArea);

            Action showVersion = () =>
            {
                goodButton.EnableInClassList(DocsChipPanel.SelectedClass, !isMistake);
                mistakeButton.EnableInClassList(DocsChipPanel.SelectedClass, isMistake);
                description.text = isMistake ? _lesson.MistakeText : _lesson.GoodWayText;
                outcomeArea.Clear();
            };
            goodButton.clicked += () =>
            {
                isMistake = false;
                showVersion();
            };
            mistakeButton.clicked += () =>
            {
                isMistake = true;
                showVersion();
            };
            runButton.clicked += () => ShowOutcome(outcomeArea, _lesson.Execute(isMistake));
            showVersion();
        }

        private static void ShowOutcome(VisualElement _area, DocsTryItOutcome _outcome)
        {
            _area.Clear();
            Label result = new Label(_outcome.ResultLine);
            result.AddToClassList(ResultClass);
            result.AddToClassList(_outcome.Succeeded ? "docs-tryit-result-ok" : "docs-tryit-result-bad");
            _area.Add(result);
            if (_outcome.LogLines != null && _outcome.LogLines.Count > 0)
            {
                Label log = new Label(string.Join("\n", _outcome.LogLines));
                log.AddToClassList("docs-tryit-log");
                _area.Add(log);
            }
            if (_outcome.FileName != null)
            {
                Label fileName = new Label(_outcome.FileName);
                fileName.AddToClassList("docs-tryit-file-name");
                _area.Add(fileName);
                Label fileText = new Label(_outcome.FileText);
                fileText.AddToClassList("docs-tryit-file");
                _area.Add(fileText);
            }
        }
    }
}
