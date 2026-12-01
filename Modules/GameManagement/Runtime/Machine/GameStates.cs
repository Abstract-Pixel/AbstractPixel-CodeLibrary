using System;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>The game's state machine, reachable from anywhere. Daily calls: Request, Leave, IsActive, Top, Changed.</summary>
    /// <remarks>
    /// - Builds its machine from the project's settings on first use, or uses the one given to <see cref="Use"/>.
    /// - The built machine applies effects through the Unity sink, and <see cref="GameStateDriver"/> runs it each frame.
    /// - A machine given to <see cref="Use"/> is driven the same way, and each use checks the driver still exists.
    /// - Resets at the start of every Play session, so Enter Play Mode without a domain reload starts clean.
    /// </remarks>
    public static class GameStates
    {
        private static GameStateMachine machine;

        /// <summary>Every step of the machine, refusals included. Handlers move to a new machine on <see cref="Use"/>.</summary>
        public static event Action<TransitionRecord> Changed;

        /// <summary>True when a machine already exists. Reading it never creates one.</summary>
        public static bool HasMachine
        {
            get { return machine != null; }
        }

        /// <summary>The machine, built from the project settings on first use. Null with a warning when no settings asset exists.</summary>
        public static GameStateMachine Machine
        {
            get
            {
                if (machine == null)
                {
                    GameManagementSettings settings = GameManagementSettingsSource.Find();
                    if (settings == null)
                    {
                        Debug.LogWarning(RefusalText.NoSettings());
                        return null;
                    }
                    Use(GameStateDriver.CreateMachine(settings));
                }
                GameStateDriver.KeepDriving(machine);
                return machine;
            }
        }

        /// <summary>The state on top of the stack, or null when no state is active.</summary>
        public static StateSO Top
        {
            get { return Machine?.Top; }
        }

        /// <summary>Uses this machine instead of building one from the settings. Mostly for tests.</summary>
        public static void Use(GameStateMachine _machine)
        {
            if (machine != null)
            {
                machine.Changed -= RaiseChanged;
            }
            machine = _machine;
            if (machine != null)
            {
                machine.Changed += RaiseChanged;
                GameStateDriver.KeepDriving(machine);
            }
        }

        /// <summary>Asks to open the state. Pass a short requester name for the journal, and optionally the object that asked (the Editor holds it weakly, a player build never stores it).</summary>
        /// <returns>What happened: applied, ignored, refused, waiting for a higher state to leave, or queued. Ignored too when there are no settings (a warning says so).</returns>
        public static StateCallResult Request(StateSO _state, string _requester = "", UnityEngine.Object _requesterObject = null)
        {
            return Machine == null ? new StateCallResult(StateCallOutcome.Ignored) : machine.Request(_state, _requester, _requesterObject);
        }

        /// <summary>Asks to close the state. Pass a short requester name for the journal, and optionally the object that asked.</summary>
        /// <returns>What happened. Leaving a state that is not active is ignored.</returns>
        public static StateCallResult Leave(StateSO _state, string _requester = "", UnityEngine.Object _requesterObject = null)
        {
            return Machine == null ? new StateCallResult(StateCallOutcome.Ignored) : machine.Leave(_state, _requester, _requesterObject);
        }

        /// <summary>Asks to close the state on top, whatever it is. Ignored when no state is active.</summary>
        public static StateCallResult LeaveTop(string _requester = "", UnityEngine.Object _requesterObject = null)
        {
            return Machine == null ? new StateCallResult(StateCallOutcome.Ignored) : machine.LeaveTop(_requester, _requesterObject);
        }

        /// <summary>True when the state is active, on top or not.</summary>
        public static bool IsActive(StateSO _state)
        {
            return Machine != null && machine.IsActive(_state);
        }

        /// <summary>Forgets the machine at the start of every Play session. It runs by itself; game code never calls it.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetForNewPlaySession()
        {
            Use(null);
            Changed = null;
        }

        private static void RaiseChanged(TransitionRecord _record)
        {
            Changed?.Invoke(_record);
        }
    }
}
