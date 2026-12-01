using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>For UnityEvent buttons: drag it in and pick Enter, Leave or Toggle with the state as the argument.</summary>
    [AddComponentMenu("Abstract Pixel/Game Management/State Button Requester")]
    public class StateButtonRequester : MonoBehaviour
    {
        /// <summary>Asks to open the state. The rules can refuse it. Hook it to a Button click.</summary>
        public void Enter(StateSO _state)
        {
            StateRequestRules.Perform(_state, StateRequestKind.Enter, this);
        }

        /// <summary>Asks to close the state. The rules can refuse it. Hook it to a Button click.</summary>
        public void Leave(StateSO _state)
        {
            StateRequestRules.Perform(_state, StateRequestKind.Leave, this);
        }

        /// <summary>Opens the state, or closes it when it is on top.</summary>
        public void Toggle(StateSO _state)
        {
            StateRequestRules.Perform(_state, StateRequestKind.Toggle, this);
        }
    }
}
