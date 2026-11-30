using System;
using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>
    /// Requests refused only because a higher main state was active. Each is tried again once that state is gone.
    /// </summary>
    /// <remarks>
    /// - One request is kept per requester: a newer refused request from the same requester replaces the older one.
    /// - A request with no name and no object cannot be told apart from others, so it is kept once per state.
    /// - This is how a level's Play request survives the Start state that is still up while the scene loads.
    /// </remarks>
    internal class PendingRequests
    {
        private struct Entry
        {
            public MachineStep Step;
            public StateSO BlockedBy;
        }

        private readonly List<Entry> entries = new List<Entry>();

        public int Count
        {
            get { return entries.Count; }
        }

        public void Keep(MachineStep _step, StateSO _blockedBy)
        {
            entries.RemoveAll(_entry => SameRequester(_entry.Step, _step));
            entries.Add(new Entry { Step = _step, BlockedBy = _blockedBy });
        }

        /// <summary>Removes and returns, oldest first, the requests whose blocking state is no longer active.</summary>
        public List<MachineStep> TakeReady(Func<StateSO, bool> _isActive)
        {
            List<MachineStep> ready = new List<MachineStep>();
            for (int i = 0; i < entries.Count; i++)
            {
                if (_isActive(entries[i].BlockedBy))
                {
                    continue;
                }
                ready.Add(entries[i].Step);
                entries.RemoveAt(i);
                i--;
            }
            return ready;
        }

        public void Clear()
        {
            entries.Clear();
        }

        private static bool SameRequester(MachineStep _first, MachineStep _second)
        {
            // A reference check, not Unity's null check: a destroyed requester object still identifies its request.
            bool hasFirstObject = (object)_first.RequesterObject != null;
            bool hasSecondObject = (object)_second.RequesterObject != null;
            if (hasFirstObject || hasSecondObject)
            {
                return ReferenceEquals(_first.RequesterObject, _second.RequesterObject);
            }
            if (string.IsNullOrEmpty(_first.Requester) || string.IsNullOrEmpty(_second.Requester))
            {
                // No name to tell requesters apart, so only a request for the same state replaces the older one.
                return string.IsNullOrEmpty(_first.Requester) && string.IsNullOrEmpty(_second.Requester) && _first.State == _second.State;
            }
            return _first.Requester == _second.Requester;
        }
    }
}
