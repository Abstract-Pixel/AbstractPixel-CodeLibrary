namespace AbstractPixel.Settings.Editor
{
    /// <summary>One line of card 1: a green or yellow dot and its text.</summary>
    internal readonly struct SetupStatusLine
    {
        internal readonly bool IsFine;
        internal readonly string Text;

        internal SetupStatusLine(bool isFine, string text)
        {
            IsFine = isFine;
            Text = text;
        }
    }
}
