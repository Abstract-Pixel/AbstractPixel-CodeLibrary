namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A labeled frame drawn behind the chips of a step-through, for a place such as a folder or a memory area. The label
    /// takes the frame's first row, so chips go in the rows below it. A frame never moves.
    /// </summary>
    public sealed class DocsStageZone
    {
        public string Label { get; }
        public int Column { get; }
        public int Row { get; }
        public int ColumnSpan { get; }
        public int RowSpan { get; }

        public DocsStageZone(string _label, int _column, int _row, int _columnSpan, int _rowSpan)
        {
            Label = _label;
            Column = _column;
            Row = _row;
            ColumnSpan = _columnSpan;
            RowSpan = _rowSpan;
        }
    }
}
