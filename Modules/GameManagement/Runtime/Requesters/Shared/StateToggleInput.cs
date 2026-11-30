using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>
    /// Listens to the "Toggle with this action" of every state in the catalog, so a key opens a state and a second press leaves it
    /// with no requester in the scene. It sends the same request an Input Toggle Requester sends, so the rank rules and the watchdog are unchanged.
    /// </summary>
    internal sealed class StateToggleInput
    {
        private struct Entry
        {
            public InputAction Action;
            public System.Action<InputAction.CallbackContext> Handler;
        }

        private struct Press
        {
            public StateSO State;
            public double Time;
        }

        /// <summary>The maps of the toggle actions in use. A state that switches maps keeps these on, or the key would stop working in it.</summary>
        internal static readonly List<InputActionMap> AlwaysOnMaps = new List<InputActionMap>();

        private readonly List<StateSO> states;
        private readonly List<Entry> entries = new List<Entry>();
        private readonly List<Press> pending = new List<Press>();
        private bool isRunning;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForNewPlaySession()
        {
            AlwaysOnMaps.Clear();
        }

        public StateToggleInput(IEnumerable<StateSO> _states)
        {
            states = new List<StateSO>(_states);
        }

        public void Start()
        {
            Stop();
            foreach (StateSO state in states)
            {
                if (state == null || state.ToggleAction == null)
                {
                    continue;
                }
                if (!InputReferenceCheck.IsUsable(state.ToggleAction))
                {
                    Debug.LogWarning("[Game management] " + state.name + " has a \"Toggle with this action\" that points at no input action, so its key does nothing. Drag an action into it again, or clear it.", state);
                    continue;
                }
                Listen(state);
            }
            if (entries.Count > 0)
            {
                InputSystem.onAfterUpdate += ResolvePresses;
                isRunning = true;
            }
        }

        public void Stop()
        {
            foreach (Entry entry in entries)
            {
                entry.Action.performed -= entry.Handler;
                AlwaysOnMaps.Remove(entry.Action.actionMap);
            }
            entries.Clear();
            pending.Clear();
            if (isRunning)
            {
                InputSystem.onAfterUpdate -= ResolvePresses;
                isRunning = false;
            }
        }

        private void Listen(StateSO _state)
        {
            InputAction action = _state.ToggleAction.action;
            System.Action<InputAction.CallbackContext> handler = _context => HandlePress(_state, _context.time);
            // Enabled here because an action from an asset that is not project-wide starts disabled.
            action.Enable();
            action.performed += handler;
            if (!AlwaysOnMaps.Contains(action.actionMap))
            {
                AlwaysOnMaps.Add(action.actionMap);
            }
            entries.Add(new Entry { Action = action, Handler = handler });
        }

        /// <summary>A press waits until the input update is done, so a Back requester on the same key can use it first.</summary>
        internal void HandlePress(StateSO _state, double _time)
        {
            if (_state == null || _state.ToggleAction == null)
            {
                return;
            }
            pending.Add(new Press { State = _state, Time = _time });
        }

        internal void ResolvePresses()
        {
            for (int i = 0; i < pending.Count; i++)
            {
                Press press = pending[i];
                if (!BackPressLedger.WasHandled(press.Time) && StateTogglePressLedger.TryClaim(press.State, press.Time))
                {
                    StateRequestRules.Perform(press.State, StateRequestKind.Toggle, "Toggle with this action on " + press.State.name);
                }
            }
            pending.Clear();
        }
    }
}
