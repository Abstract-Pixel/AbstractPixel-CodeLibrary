namespace AbstractPixel.Settings.Editor
{
    /// <summary>How one Setting row is drawn: outlined as a search match, and opened or closed.</summary>
    internal readonly struct RowLook
    {
        public bool IsSearchMatch { get; }
        public bool IsOpen { get; }

        public RowLook(bool isSearchMatch, bool isOpen)
        {
            IsSearchMatch = isSearchMatch;
            IsOpen = isOpen;
        }
    }
}
