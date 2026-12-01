namespace AbstractPixel.GameManagement
{
    /// <summary>The answer to a Request or Leave call. Game code may ignore it.</summary>
    public struct StateCallResult
    {
        /// <summary>What happened.</summary>
        public StateCallOutcome Outcome { get; }

        /// <summary>The journal's reason for a Refused or Waiting call. Empty otherwise.</summary>
        public string Reason { get; }

        public StateCallResult(StateCallOutcome _outcome, string _reason = "")
        {
            Outcome = _outcome;
            Reason = _reason ?? string.Empty;
        }

        /// <summary>True when the call changed the stack.</summary>
        public bool WasApplied
        {
            get { return Outcome == StateCallOutcome.Applied; }
        }
    }
}
