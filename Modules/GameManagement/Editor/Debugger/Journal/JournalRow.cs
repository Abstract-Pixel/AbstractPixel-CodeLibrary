namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>One row of the window's list: a journal record and its number in the full, unfiltered journal.</summary>
    internal class JournalRow
    {
        /// <summary>1 is the newest record. The number stays the same while the list is filtered or reversed.</summary>
        public int Number;
        public TransitionRecord Record;
    }
}
