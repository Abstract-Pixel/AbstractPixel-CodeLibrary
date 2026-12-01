namespace AbstractPixel.GameManagement
{
    /// <summary>What the game does and what the top state wants for one effect (cursor, HUD or input maps), as plain words.</summary>
    /// <remarks>A reading that is not watched (the state leaves that effect as "keep") never causes a warning.</remarks>
    public struct WatchdogReading
    {
        /// <summary>True when this effect is checked at all.</summary>
        public bool IsWatched;
        /// <summary>True when the game matches what the state wants.</summary>
        public bool Matches;
        /// <summary>What the game does, in words.</summary>
        public string Observed;
        /// <summary>What the state wants, in words.</summary>
        public string Wanted;
    }
}
