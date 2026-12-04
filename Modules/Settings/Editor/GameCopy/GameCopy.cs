using System;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Where the Game Copy lives: the game's own Registry and settings menu, copied from the library.</summary>
    [Serializable]
    internal class GameCopy
    {
        internal string RegistryPath;
        internal string MenuPath;
        /// <summary>True when Create Settings found a copy already made and made nothing new.</summary>
        internal bool WasAlreadyThere;
        /// <summary>True when game management's onboarding made this copy (through the Settings screen hook).</summary>
        internal bool MadeByGameManagement;
    }
}
