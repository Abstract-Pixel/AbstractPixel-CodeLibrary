using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>One step of a step-through: a title, a sentence, and the chips that are on the stage in it. A chip not listed is hidden.</summary>
    public sealed class DocsStepThroughStep
    {
        public string Title { get; }
        public string Text { get; }
        public IReadOnlyList<DocsStagePlace> Places { get; }

        public DocsStepThroughStep(string _title, string _text, IReadOnlyList<DocsStagePlace> _places)
        {
            Title = _title;
            Text = _text;
            Places = _places;
        }
    }
}
