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
                public const string ResultClass = "docs-tryit-result";

        public static VisualElement Create(IList<DocsTryItLesson> _lessons, DocsTypeColours _colours)
        {
            List<DocsChipChoice> choices = new List<DocsChipChoice>();
            foreach (DocsTryItLesson lesson in _lessons)
            {
                DocsTryItLesson picked = lesson;
                choices.Add(new DocsChipChoice(lesson.Title, _panel => FillLesson(_panel, picked, _colours)));
            }
            VisualElement block = DocsChipPanel.Create(choices, 0, true);
            block.AddToClassList("docs-tryit");
            return block;
        }

        private static void FillLesson(VisualElement _panel, DocsTryItLesson _lesson, DocsTypeColours _colours)
        {
            bool isMistake = false;
            DocsTabRow versions = null;
            VisualElement codeArea = new VisualElement();
            Action showVersion = null;
            versions = new DocsTabRow(new List<string> { "Good way", "Common mistake" }, _index =>
            {
                isMistake = _index == 1;
                showVersion();
            });
            versions.Root.AddToClassList("docs-tryit-versions");
            _panel.Add(versions.Root);

            Label description = new Label();
            description.AddToClassList("docs-text");
            _panel.Add(description);

            Button runButton = new Button();
            runButton.text = "Run";
            runButton.AddToClassList(RunButtonClass);

            _panel.Add(codeArea);
            _panel.Add(runButton);

            VisualElement outcomeArea = new VisualElement();
            _panel.Add(outcomeArea);

            showVersion = () =>
            {
                versions.Select(isMistake ? 1 : 0);
                description.text = isMistake ? _lesson.MistakeText : _lesson.GoodWayText;
                codeArea.Clear();
                string code = isMistake ? _lesson.MistakeCode : _lesson.GoodWayCode;
                if (!string.IsNullOrEmpty(code))
                {
                    codeArea.Add(DocsCodeBlock.CreateFromText(code, _lesson.Title + (isMistake ? ": common mistake" : ": good way"), false, _colours));
                }
                outcomeArea.Clear();
            };
            runButton.clicked += () => ShowOutcome(outcomeArea, _lesson.Execute(isMistake), _colours);
            showVersion();
        }

        private static void ShowOutcome(VisualElement _area, DocsTryItOutcome _outcome, DocsTypeColours _colours)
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
                _area.Add(DocsCodeBlock.CreateFromText(_outcome.FileText, _outcome.FileName, true, _colours));
            }
        }
    }
}
