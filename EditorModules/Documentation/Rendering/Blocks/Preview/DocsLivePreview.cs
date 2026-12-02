namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>What a live preview shows for one choice: a sample of the real text, its size and the reason for the choice.</summary>
    public sealed class DocsLivePreview
    {
        public string SampleText { get; }
        public string SizeText { get; }
        public string ReasonText { get; }

        public DocsLivePreview(string _sampleText, string _sizeText, string _reasonText)
        {
            SampleText = _sampleText;
            SizeText = _sizeText;
            ReasonText = _reasonText;
        }
    }
}
