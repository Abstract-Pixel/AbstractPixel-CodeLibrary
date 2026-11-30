using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>Sends its request when an input action is pressed, for example the pause key toggling Pause while Play is active.</summary>
    [AddComponentMenu("Abstract Pixel/Game Management/Input Toggle Requester")]
    public class InputToggleRequester : StateRequesterBase
    {
        [SerializeField] private InputActionReference action;

        private double pendingPressTime;
        private bool hasPendingPress;

        private void Reset()
        {
            kind = StateRequestKind.Toggle;
        }

        private void OnEnable()
        {
            if (action == null || action.action == null)
            {
                Debug.LogWarning($"[Game management] '{name}' has no input action, so it never sends a request. Assign one in its Action field: drag an action (for example Pause) from your Input Actions asset in the Project window. See the README, \"The pause key\".", this);
                return;
            }
            // An action from an asset that is not project-wide starts disabled; enable it so the key works. Never disabled here, since other code may share it.
            action.action.Enable();
            action.action.performed += HandlePerformed;
            InputSystem.onAfterUpdate += ResolvePress;
        }

        private void OnDisable()
        {
            if (action != null && action.action != null)
            {
                action.action.performed -= HandlePerformed;
            }
            // Always removed: the action may have been deleted since OnEnable, and a handler left behind keeps a disabled object alive.
            InputSystem.onAfterUpdate -= ResolvePress;
            hasPendingPress = false;
        }

        private void HandlePerformed(InputAction.CallbackContext _context)
        {
            HandlePress(_context.time);
        }

        /// <summary>
        /// A toggle waits until the input update is done, so a Back requester on the same key can use the press first
        /// (see <see cref="BackPressLedger"/>). Any other kind acts at once.
        /// </summary>
        internal void HandlePress(double _pressTime)
        {
            if (kind != StateRequestKind.Toggle)
            {
                Fire();
                return;
            }
            pendingPressTime = _pressTime;
            hasPendingPress = true;
        }

        /// <summary>Sends the waiting toggle press unless a Back requester already used it.</summary>
        internal void ResolvePress()
        {
            if (!hasPendingPress)
            {
                return;
            }
            hasPendingPress = false;
            if (!BackPressLedger.WasHandled(pendingPressTime) && StateTogglePressLedger.TryClaim(state, pendingPressTime))
            {
                Fire();
            }
        }
    }
}
