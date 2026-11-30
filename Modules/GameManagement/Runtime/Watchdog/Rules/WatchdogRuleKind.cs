namespace AbstractPixel.GameManagement
{
    /// <summary>Which watchdog rule fired.</summary>
    public enum WatchdogRuleKind
    {
        /// <summary>A state is on top and the game's real effects differ from what it wants.</summary>
        EffectsDiffer,
        /// <summary>No state is active and time stays at 0.</summary>
        StuckAtZero
    }
}
