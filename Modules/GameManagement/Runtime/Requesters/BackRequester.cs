using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>Leaves its state on back or cancel, but only while that state is on top.</summary>
    [AddComponentMenu("Abstract Pixel/Game Management/Back Requester")]
    public class BackRequester : MonoBehaviour
    {
        [SerializeField] private StateSO state;
        [Tooltip("The back input. Give the action one binding per device (Backspace, Escape, the gamepad's East button) in the input actions asset.")]
        [SerializeField] private InputActionReference backAction;
        [Tooltip("States to leave as well when this one goes back. Empty: back returns to the state underneath (Settings goes back to Pause). Add Pause to go from Settings straight back to Play.")]
        [SerializeField] private List<StateSO> alsoLeave = new List<StateSO>();
        [Tooltip("Called after a back press or Back() leaves the state, for example to play a click sound.")]
        [SerializeField] private UnityEvent wentBack = new UnityEvent();

        /// <summary>Leaves the state if it is on top. Also callable from a Back button.</summary>
        public void Back()
        {
            if (StateRequestRules.Back(state, alsoLeave, this))
            {
                wentBack.Invoke();
            }
        }

        private void OnEnable()
        {
            if (backAction == null)
            {
                return;
            }
            if (backAction.action == null)
            {
                Debug.LogWarning($"[Game management] '{name}' has no input action: its Back Action points at an action that was deleted. Assign an action in its Back Action field.", this);
                return;
            }
            // An action from an asset that is not project-wide starts disabled; enable it so the key works.
            backAction.action.Enable();
            backAction.action.performed += HandlePerformed;
        }

        private void OnDisable()
        {
            if (backAction != null && backAction.action != null)
            {
                backAction.action.performed -= HandlePerformed;
            }
        }

        private void HandlePerformed(InputAction.CallbackContext _context)
        {
            HandlePress(_context.time);
        }

        /// <summary>One press goes back one step, so a press another Back already used is ignored.</summary>
        internal void HandlePress(double _pressTime)
        {
            if (BackPressLedger.WasHandled(_pressTime))
            {
                return;
            }
            if (StateRequestRules.Back(state, alsoLeave, this))
            {
                BackPressLedger.RecordHandled(_pressTime);
                wentBack.Invoke();
            }
        }
    }
}
