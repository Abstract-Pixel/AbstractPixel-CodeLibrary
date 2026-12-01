namespace AbstractPixel.GameManagement
{
    /// <summary>What happened to one Request or Leave call.</summary>
    public enum StateCallOutcome
    {
        /// <summary>The state was opened or closed.</summary>
        Applied,
        /// <summary>Nothing to do and nothing wrong: the state was already active (Request), or not active (Leave).</summary>
        Ignored,
        /// <summary>The rules said no. The reason is the text the journal shows.</summary>
        Refused,
        /// <summary>Refused for now because a higher state is active. The machine asks again when that state is gone.</summary>
        Waiting,
        /// <summary>The call was made while the machine runs another step (for example inside a Changed handler). It runs right after, and its answer is only in the journal.</summary>
        Queued
    }
}
