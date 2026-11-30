namespace AbstractPixel.GameManagement
{
    /// <summary>What a Toggle press does to a state, decided by <see cref="StateRequestRules.JudgeToggle"/>.</summary>
    internal enum ToggleOutcome
    {
        Enter,
        Leave,
        /// <summary>The state is active but another state is on top of it, so the press does nothing.</summary>
        Covered
    }
}
