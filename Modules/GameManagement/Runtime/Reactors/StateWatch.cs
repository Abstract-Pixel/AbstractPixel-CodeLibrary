using System;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Tells a reactor when one state enters, applies its effects and leaves. Every reactor is built on it.</summary>
    /// <remarks>
    /// - Plain C#: a component makes one, calls <see cref="Bind"/> in OnEnable and <see cref="Unbind"/> in OnDisable.
    /// - <see cref="Bind"/> syncs at once: an already active state raises Entered, and Applied too when it is past its delay.
    /// </remarks>
    public class StateWatch
    {
        private readonly StateSO state;

        private readonly Component owner;

        /// <param name="_owner">The component that reacts. With no state it is named in a Console warning, since it would otherwise do nothing in silence.</param>
        public StateWatch(StateSO _state, Component _owner = null)
        {
            state = _state;
            owner = _owner;
        }

        /// <summary>The state became active.</summary>
        public event Action Entered;
        /// <summary>The state is active and has waited its delay.</summary>
        public event Action Applied;
        /// <summary>The state was closed.</summary>
        public event Action Left;
        /// <summary>The state is still active but another state is now on top of it (a sub-state such as Settings over Pause).</summary>
        public event Action Covered;
        /// <summary>The state is on top again after being covered.</summary>
        public event Action Uncovered;

        private bool isCovered;
        // Bind runs inside OnEnable, where a throwing handler would stop the whole component from enabling.
        // Later events come through the machine, which already guards its handlers.
        private bool isBinding;

        /// <summary>Starts listening. Call it in OnEnable. An active state raises Entered at once.</summary>
        public void Bind()
        {
            Unbind();
            if (state == null && owner != null)
            {
                Debug.LogWarning(RefusalText.ReactorHasNoState(owner.name, owner.GetType().Name), owner);
            }
            GameStates.Changed += HandleChanged;
            isBinding = true;
            try
            {
                Sync();
            }
            finally
            {
                isBinding = false;
            }
        }

        /// <summary>Stops listening. Call it in OnDisable.</summary>
        public void Unbind()
        {
            GameStates.Changed -= HandleChanged;
            isCovered = false;
        }

        private void Sync()
        {
            if (state == null || !GameStates.IsActive(state))
            {
                return;
            }
            Raise(Entered, "Entered");
            bool isApplied = GameStates.Top != state || !GameStates.Machine.IsInDelay;
            if (isApplied)
            {
                Raise(Applied, "Applied");
            }
            UpdateCovered();
        }

        private void UpdateCovered()
        {
            bool isNowCovered = state != null && GameStates.IsActive(state) && GameStates.Top != state;
            if (isNowCovered == isCovered)
            {
                return;
            }
            isCovered = isNowCovered;
            if (isCovered)
            {
                Raise(Covered, "Covered");
            }
            else if (GameStates.IsActive(state))
            {
                Raise(Uncovered, "Uncovered");
            }
        }

        private void Raise(Action _handlers, string _eventName)
        {
            if (_handlers == null)
            {
                return;
            }
            if (!isBinding)
            {
                _handlers();
                return;
            }
            foreach (Delegate handler in _handlers.GetInvocationList())
            {
                try
                {
                    ((Action)handler)();
                }
                catch (Exception exception)
                {
                    string owner = handler.Method.DeclaringType == null ? "unknown" : handler.Method.DeclaringType.Name;
                    Debug.LogError($"[Game management] A {_eventName} handler ({owner}.{handler.Method.Name}) threw an exception while its component was enabling. The component still enabled and the other handlers ran. Fix that handler. {exception}");
                }
            }
        }

        private void HandleChanged(TransitionRecord _record)
        {
            if (_record.State != state)
            {
                UpdateCovered();
                return;
            }
            switch (_record.Kind)
            {
                case TransitionKind.Entered:
                    Entered?.Invoke();
                    break;
                case TransitionKind.Applied:
                    Applied?.Invoke();
                    break;
                case TransitionKind.Left:
                    isCovered = false;
                    Left?.Invoke();
                    break;
            }
        }
    }
}
