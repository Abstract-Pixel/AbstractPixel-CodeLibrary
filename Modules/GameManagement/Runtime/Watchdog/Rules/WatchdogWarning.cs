namespace AbstractPixel.GameManagement
{
    /// <summary>One watchdog warning: which rule fired and what differs, in plain words.</summary>
    public struct WatchdogWarning
    {
        /// <summary>Which rule found the difference.</summary>
        public WatchdogRuleKind Rule;

        /// <summary>One line per effect that differs, such as "time scale is 0 but the state wants 1".</summary>
        public string[] Differences;
    }
}
