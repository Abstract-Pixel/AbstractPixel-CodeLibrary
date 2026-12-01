namespace AbstractPixel.SaveSystem
{
    /// <summary>How save file text is written: indented so a person can read it, or on one compact line.</summary>
    public enum SaveFileFormat
    {
        Auto = 0, // Readable in the Editor and development builds, compact in release builds.
        AlwaysReadable = 1,
        AlwaysCompact = 2,
    }
}
