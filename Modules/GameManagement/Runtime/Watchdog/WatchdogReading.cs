namespace AbstractPixel.GameManagement
{
    /// <summary>What the game does and what the top state wants for one effect (cursor, HUD or input maps), as plain words.</summary>
    /// <remarks>A reading that is not watched (the state leaves that effect as "keep") never causes a warning.</remarks>
    public struct WatchdogReading
    {
        public bool IsWatched;
        public bool Matches;
        public string Observed;
        public string Wanted;
    }
}
