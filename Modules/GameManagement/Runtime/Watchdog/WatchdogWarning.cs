namespace AbstractPixel.GameManagement
{
    /// <summary>One watchdog warning: which rule fired and what differs, in plain words.</summary>
    public struct WatchdogWarning
    {
        public WatchdogRuleKind Rule;

        /// <summary>One line per effect that differs, such as "time scale is 0 but the state wants 1".</summary>
        public string[] Differences;
    }

    public enum WatchdogRuleKind
    {
        /// <summary>A state is on top and the game's real effects differ from what it wants.</summary>
        EffectsDiffer,
        /// <summary>No state is active and time stays at 0.</summary>
        StuckAtZero
    }
}
