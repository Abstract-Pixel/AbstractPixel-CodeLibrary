namespace AbstractPixel.Settings.Editor
{
    /// <summary>What one Create Settings run did: the Game Copy (new or found) and the Ultra line (null when Ultra was there).</summary>
    internal class CreateSettingsResult
    {
        internal readonly GameCopy Copy;
        internal readonly string UltraLine;

        internal CreateSettingsResult(GameCopy copy, string ultraLine)
        {
            Copy = copy;
            UltraLine = ultraLine;
        }
    }
}
