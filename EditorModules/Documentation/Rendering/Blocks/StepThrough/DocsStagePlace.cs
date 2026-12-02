namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>Where one chip stands on the stage in one step, and how it looks there.</summary>
    public sealed class DocsStagePlace
    {
        /// <summary>The chip this is. The same id in two steps is the same chip, so it slides between them.</summary>
        public string ChipId { get; }
        public string Label { get; }
        public int Column { get; }
        public int Row { get; }

        /// <summary>Drawn dim, for something that is finished with.</summary>
        public bool IsGrey { get; set; }

        /// <summary>Drawn bright, for something that just reacted.</summary>
        public bool IsLit { get; set; }

        /// <summary>A bar inside the chip, 0 (empty) to 1 (full), or -1 for no bar.</summary>
        public float Fill { get; set; } = -1f;

        public DocsStagePlace(string _chipId, string _label, int _column, int _row)
        {
            ChipId = _chipId;
            Label = _label;
            Column = _column;
            Row = _row;
        }
    }
}
