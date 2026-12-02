using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>What one run of a try-it lesson produced: a verdict, a short log and the file the run wrote.</summary>
    public sealed class DocsTryItOutcome
    {
        public bool Succeeded { get; }
        public string ResultLine { get; }
        public IReadOnlyList<string> LogLines { get; }

        /// <summary>The file the run wrote, or null when it wrote none.</summary>
        public string FileName { get; }
        public string FileText { get; }

        public DocsTryItOutcome(bool _succeeded, string _resultLine, IReadOnlyList<string> _logLines, string _fileName, string _fileText)
        {
            Succeeded = _succeeded;
            ResultLine = _resultLine;
            LogLines = _logLines;
            FileName = _fileName;
            FileText = _fileText;
        }
    }
}
