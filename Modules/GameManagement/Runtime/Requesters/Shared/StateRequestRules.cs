namespace AbstractPixel.GameManagement
{
    /// <summary>The rules every state requester shares: what a kind of request does, and when a gate is open.</summary>
    public static class StateRequestRules
    {
        /// <summary>Sends the request to <see cref="GameStates"/>. Toggle leaves an active state and enters an inactive one.</summary>
        public static void Perform(StateSO _state, StateRequestKind _kind, string _requester)
        {
            Send(_state, _kind, _requester, null);
        }

        /// <summary>Same, from a component: its name goes in the journal and the debugger window can select it.</summary>
        public static void Perform(StateSO _state, StateRequestKind _kind, UnityEngine.Component _requester)
        {
            Send(_state, _kind, _requester.name, _requester);
        }

        private static void Send(StateSO _state, StateRequestKind _kind, string _requester, UnityEngine.Object _requesterObject)
        {
            if (_state == null)
            {
                UnityEngine.Debug.LogWarning($"[Game management] '{_requester}' has no state assigned, so its request was ignored. Assign a state in its inspector.");
                return;
            }
            bool shouldLeave = _kind == StateRequestKind.Leave
                || (_kind == StateRequestKind.Toggle && GameStates.IsActive(_state));
            if (shouldLeave)
            {
                GameStates.Leave(_state, _requester, _requesterObject);
                return;
            }
            GameStates.Request(_state, _requester, _requesterObject);
        }

        /// <summary>No gate means always open; otherwise the gate state must be active.</summary>
        /// <summary>Leaves the state when it is on top, then each of the extra states that is still active. Returns whether it acted.</summary>
        /// <remarks>
        /// - Empty extra list: back returns to whatever is under the state (Settings over Pause goes back to Pause).
        /// - Pause in the extra list: Settings goes straight back to Play.
        /// </remarks>
        public static bool Back(StateSO _state, System.Collections.Generic.IReadOnlyList<StateSO> _alsoLeave, string _requester)
        {
            return GoBack(_state, _alsoLeave, _requester, null);
        }

        /// <summary>Same, from a component: its name goes in the journal and the debugger window can select it.</summary>
        public static bool Back(StateSO _state, System.Collections.Generic.IReadOnlyList<StateSO> _alsoLeave, UnityEngine.Component _requester)
        {
            return GoBack(_state, _alsoLeave, _requester.name, _requester);
        }

        private static bool GoBack(StateSO _state, System.Collections.Generic.IReadOnlyList<StateSO> _alsoLeave, string _requester, UnityEngine.Object _requesterObject)
        {
            if (!IsOnTop(_state))
            {
                return false;
            }
            GameStates.Leave(_state, _requester, _requesterObject);
            if (_alsoLeave == null)
            {
                return true;
            }
            foreach (StateSO extraState in _alsoLeave)
            {
                if (extraState != null && GameStates.IsActive(extraState))
                {
                    GameStates.Leave(extraState, _requester, _requesterObject);
                }
            }
            return true;
        }

        public static bool IsGateOpen(StateSO _gate)
        {
            return _gate == null || GameStates.IsActive(_gate);
        }

        /// <summary>Back and cancel only close the state while it is the one on top, so a sub-state above it closes first.</summary>
        public static bool IsOnTop(StateSO _state)
        {
            return _state != null && GameStates.Top == _state;
        }
    }
}
