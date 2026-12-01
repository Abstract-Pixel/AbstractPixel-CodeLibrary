using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>One state of the game, for example Play, Pause or Main Menu. It holds the keys that open and close it and the effects it controls while it is on top.</summary>
    [CreateAssetMenu(fileName = "StateSO", menuName = "Abstract Pixel/Game Management/State")]
    public class StateSO : ScriptableObject
    {
        /// <summary>Seconds the state waits before it applies its effects.</summary>
        [Tooltip("The delay in seconds before the state is executed.")]
        public float StateExecutionDelay = 0f;
        /// <summary>On: the state closes when the active scene changes.</summary>
        [Tooltip("If true, the state leaves when the active scene changes.")]
        public bool DisableStateOnSceneChange = true;

        /// <summary>The states this sub-state may open over. Empty means a main state.</summary>
        [Tooltip("The states this sub-state may open over. Empty means a main state.")]
        public List<StateSO> Parents = new List<StateSO>();
        /// <summary>Pressing one of these actions opens this state, and pressing one again closes it. Empty means no key.</summary>
        [Tooltip("Pressing any of these actions opens this state, and pressing one again leaves it, with no requester in the scene. A press leaves only while this state is on top. Same rank rules as an Input Toggle Requester. Its action map stays on in every state that switches maps. Empty means no key.")]
        public List<InputActionReference> ToggleActions = new List<InputActionReference>();
        /// <summary>Pressing one of these actions closes this state while it is on top. They never open it.</summary>
        [Tooltip("Pressing any of these actions leaves this state while it is on top. They never open it, so a Back button can close Pause without ever opening it.")]
        public List<InputActionReference> LeaveActions = new List<InputActionReference>();
        // The old single action. Kept so a state saved before the list still has its key: StateInputActions.TogglesOf reads it,
        // and the inspector moves it into ToggleActions the first time the state is shown.
        /// <summary>The old single key. A state saved before the list keeps its key here.</summary>
        [HideInInspector]
        public InputActionReference ToggleAction;
        /// <summary>What this state controls while it is on top.</summary>
        [Tooltip("What this state controls while on top. Each effect can follow the parent.")]
        public StateEffectSettings Effects = new StateEffectSettings();
    }
}
