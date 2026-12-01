namespace AbstractPixel.GameManagement
{
    /// <summary>
    /// When a StateMenuReactor shows its content.
    /// </summary>
    public enum MenuRevealTiming
    {
        // As soon as the state registers (before its execution delay).
        /// <summary>Show the menu as soon as the state opens, before its delay.</summary>
        OnStateRegistered,
        // Once the state has waited its execution delay and applied its configurations.
        /// <summary>Show the menu after the state waited its delay and applied its effects.</summary>
        OnConfigurationsApplied
    }
}
