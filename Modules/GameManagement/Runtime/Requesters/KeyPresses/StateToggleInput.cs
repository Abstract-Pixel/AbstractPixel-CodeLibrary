using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Listens to the "Toggle input actions" and "Leave State input actions" lists of every state in the catalog, so a key opens a state and a
    /// second press leaves it with no requester in the scene. A toggle sends the same request an Input Toggle Requester sends, so the
    /// rank rules and the watchdog are unchanged. A Leave press only closes a state that is on top.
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
            public StateRequestKind Kind;
            public double Time;
        }

        /// <summary>The maps of the toggle and leave actions in use. A state that switches maps keeps these on, or the key would stop working in it.</summary>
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
                if (state == null)
                {
                    continue;
                }
                ListenToAll(state, StateInputActions.TogglesOf(state), StateRequestKind.Toggle, "Toggle input actions");
                ListenToAll(state, StateInputActions.LeavesOf(state), StateRequestKind.Leave, "Leave State input actions");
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

        private void ListenToAll(StateSO _state, List<InputActionReference> _references, StateRequestKind _kind, string _listName)
        {
            foreach (InputActionReference reference in _references)
            {
                if (reference == null || !InputReferenceCheck.IsUsable(reference))
                {
                    Debug.LogWarning("[Game management] " + _state.name + " has a row in \"" + _listName + "\" that points at no input action, so that key does nothing. Drag an action into the row again, or remove the row.", _state);
                    continue;
                }
                Listen(_state, reference, _kind);
            }
        }

        private void Listen(StateSO _state, InputActionReference _reference, StateRequestKind _kind)
        {
            InputAction action = _reference.action;
            System.Action<InputAction.CallbackContext> handler = _context => AddPending(_state, _kind, _context.time);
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
            if (_state == null || StateInputActions.TogglesOf(_state).Count == 0)
            {
                return;
            }
            AddPending(_state, StateRequestKind.Toggle, _time);
        }

        internal void HandleLeavePress(StateSO _state, double _time)
        {
            if (_state == null || StateInputActions.LeavesOf(_state).Count == 0)
            {
                return;
            }
            AddPending(_state, StateRequestKind.Leave, _time);
        }

        private void AddPending(StateSO _state, StateRequestKind _kind, double _time)
        {
            pending.Add(new Press { State = _state, Kind = _kind, Time = _time });
        }

        /// <summary>
        /// Every waiting press is judged against the stack as it was when this update began, so one press that reaches two states
        /// (Play and Pause on the same key) never walks down the stack. One state acts at most once per press time.
        /// </summary>
        internal void ResolvePresses()
        {
            StateSO topBefore = GameStates.Top;
            bool[] wasActive = new bool[pending.Count];
            for (int i = 0; i < pending.Count; i++)
            {
                wasActive[i] = GameStates.IsActive(pending[i].State);
            }
            for (int i = 0; i < pending.Count; i++)
            {
                Press press = pending[i];
                if (press.Kind == StateRequestKind.Leave && topBefore != press.State)
                {
                    // A Leave press that cannot act must not use up the press: the same key can also be this state's Toggle key
                    // (Start opens Pause and, in the menu, resumes it), and that Toggle has to open the state.
                    continue;
                }
                if (BackPressLedger.WasHandled(press.Time) || !StateTogglePressLedger.TryClaim(press.State, press.Time))
                {
                    continue;
                }
                if (press.Kind == StateRequestKind.Leave)
                {
                    LeaveIfOnTop(press, topBefore);
                    continue;
                }
                StateRequestRules.SendToggle(press.State, "Toggle input actions on " + press.State.name, null, wasActive[i], topBefore);
            }
            pending.Clear();
        }

        private static void LeaveIfOnTop(Press _press, StateSO _topBefore)
        {
            if (_topBefore != _press.State)
            {
                return;
            }
            GameStates.Leave(_press.State, "Leave State input actions on " + _press.State.name, null);
            // The same press must not also close the state under it, for example Back closing Settings and then Pause.
            BackPressLedger.RecordHandled(_press.Time);
        }
    }
}
