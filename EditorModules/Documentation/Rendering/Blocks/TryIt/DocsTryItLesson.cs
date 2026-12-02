using System;
using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// One lesson of a try-it block: a good way and a common mistake, each with a short text and a run that really does
    /// it. The lesson's module supplies the run; the engine only shows what it returns.
    /// </summary>
    public sealed class DocsTryItLesson
    {
        public string Title { get; }
        public string GoodWayText { get; }
        public string MistakeText { get; }

        /// <summary>The C# the good way and the mistake show above Run. Empty means no code is shown.</summary>
        public string GoodWayCode { get; }
        public string MistakeCode { get; }
        private readonly Func<bool, DocsTryItOutcome> run;

        /// <param name="_run">Does the lesson for real. Its argument is true for the mistake version.</param>
        public DocsTryItLesson(string _title, string _goodWayText, string _mistakeText, string _goodWayCode, string _mistakeCode, Func<bool, DocsTryItOutcome> _run)
        {
            Title = _title;
            GoodWayText = _goodWayText;
            MistakeText = _mistakeText;
            GoodWayCode = _goodWayCode;
            MistakeCode = _mistakeCode;
            run = _run;
        }

        /// <summary>Runs the chosen version. A run that throws becomes a failed outcome, so one broken lesson never breaks the page.</summary>
        public DocsTryItOutcome Execute(bool _isMistake)
        {
            try
            {
                return run(_isMistake);
            }
            catch (Exception exception)
            {
                List<string> log = new List<string> { exception.GetType().Name + ": " + exception.Message };
                return new DocsTryItOutcome(false, "The lesson could not run. See the log below.", log, null, null);
            }
        }
    }
}
