namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Finds a Next State Requester that leaves a state and goes to the same state.</summary>
    internal static class NextStateRuleProblems
    {
        /// <summary>The words for the Problems row, or null when the two fields are fine. Runtime behaviour does not change.</summary>
        public static string Find(StateSO _whenLeaves, StateSO _goTo)
        {
            if (_whenLeaves == null || _whenLeaves != _goTo)
            {
                return null;
            }
            return "When " + _whenLeaves.name + " leaves, this asks for " + _whenLeaves.name + " again, so it opens right back up. "
                + "Pick another state in Go To.";
        }
    }
}
