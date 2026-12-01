
namespace AbstractPixel.SaveSystem
{
    /// <summary>Whether the save system opens a game profile for you at startup (AutoSetUp) or waits for your own game profile list screen (Manual).</summary>
    public enum SaveStartupPolicy
    {
        Manual = 0, // Save system will not automatically load or save data. You must call the appropriate methods to load and save data.
        AutoSetUp = 1, // Creates a new profile if no profile exists, and  loads the most recently used profile if it exists.
    }
}
