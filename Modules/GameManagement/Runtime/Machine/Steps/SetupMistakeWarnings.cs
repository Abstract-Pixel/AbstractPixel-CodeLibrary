using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>
    /// A request that fails because of a mistake in the project's setup (no state, no catalog, a state missing from the list)
    /// is not normal play, so it goes to the Console as well as the journal. Once per reason, so a button pressed
    /// every frame cannot flood the Console. Normal refusals (rank, delay) are never warned here.
    /// </summary>
    internal class SetupMistakeWarnings
    {
        private readonly HashSet<string> warned = new HashSet<string>();

        public void Warn(StateSO _state, string _requester, string _reason)
        {
            string asked = _state == null ? "no state" : _state.name;
            if (warned.Add(_requester + asked + _reason))
            {
                UnityEngine.Debug.LogWarning($"[Game management] '{_requester}' asked for {asked}, but {_reason}", _state);
            }
        }
    }
}
