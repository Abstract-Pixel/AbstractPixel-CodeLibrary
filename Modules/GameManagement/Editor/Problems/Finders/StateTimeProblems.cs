namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Finds a state that stops time and has no key to leave it.</summary>
    internal static class StateTimeProblems
    {
        /// <summary>
        /// The warning for a state that sets its own time scale to 0 and has no Toggle or Leave action, or null.
        /// A menu button can still leave the state, and the state cannot see that, so this is a warning and never an error.
        /// </summary>
        public static StateProblem FindStuckTime(StateSO _state)
        {
            bool stopsTime = _state.Effects.TimeScaleSource == StateEffectSource.Own && _state.Effects.TimeScale <= 0f;
            if (!stopsTime || StateInputActions.TogglesOf(_state).Count > 0 || _state.LeaveActions.Count > 0)
            {
                return null;
            }
            return new StateProblem
            {
                Kind = StateProblemKind.TimeStopsForever,
                IsError = false,
                State = _state,
                Message = _state.name + " stops time (time scale 0) and has no key to leave it. If nothing else leaves it, the game stays frozen. "
                    + "Add a Leave action, or make sure a button in its menu asks to leave it.",
                FixLabel = null,
                FixTooltip = null
            };
        }
    }
}
