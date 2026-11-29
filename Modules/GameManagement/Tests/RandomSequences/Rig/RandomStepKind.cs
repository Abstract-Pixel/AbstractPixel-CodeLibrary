namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The kinds of step the generator picks from. Back leaves the top state, like a Back requester.</summary>
    public enum RandomStepKind
    {
        Request,
        Leave,
        Back,
        SkipDelay,
        SceneChange,
        AdvanceClock
    }
}
