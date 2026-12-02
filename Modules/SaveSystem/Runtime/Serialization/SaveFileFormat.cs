namespace AbstractPixel.SaveSystem
{
    /// <summary>How save file text is written: indented so a person can read it, or on one compact line.</summary>
    public enum SaveFileFormat
    {
        // 0 was "Auto" in older configs. It is not a choice any more; the config treats a stored 0 as the default for that setting.
        Readable = 1,
        Compact = 2,
    }
}
