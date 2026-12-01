using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>One header in the Saved Objects window: a save file, or a scene inside a Scene save file.</summary>
    internal sealed class SavedObjectGroup
    {
        public string Title;

        /// <summary>Every saved object under this header, including the ones under its children.</summary>
        public int Count;

        /// <summary>Saved objects that sit directly under this header.</summary>
        public List<SavedObjectEntry> Entries = new List<SavedObjectEntry>();

        /// <summary>One group per scene, for a Scene save file. Empty for every other save file.</summary>
        public List<SavedObjectGroup> Children = new List<SavedObjectGroup>();
    }
}
