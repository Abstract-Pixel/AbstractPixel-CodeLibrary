using System.Collections.Generic;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>What one setup run did: the parts it added (their labels) and what it had to skip.</summary>
    internal class SceneSetupResult
    {
        internal List<string> Added { get; } = new List<string>();
        internal List<string> Skipped { get; } = new List<string>();
    }
}
