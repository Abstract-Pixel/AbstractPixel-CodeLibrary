namespace AbstractPixel.GameManagement
{
    /// <summary>What a requester asks the machine to do with its state.</summary>
    public enum StateRequestKind
    {
        /// <summary>Open the state.</summary>
        Enter,
        /// <summary>Close the state.</summary>
        Leave,
        /// <summary>Open the state, or close it when it is on top.</summary>
        Toggle
    }
}
