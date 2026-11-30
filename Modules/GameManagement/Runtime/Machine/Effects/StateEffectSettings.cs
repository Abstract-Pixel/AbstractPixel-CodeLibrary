using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>What a state controls: time scale, cursor, HUD and input maps. Each one can follow the parent.</summary>
    [Serializable]
    public class StateEffectSettings
    {
        public StateEffectSource TimeScaleSource = StateEffectSource.SameAsParent;
        [Range(0f, 1f)] public float TimeScale = 1f;
        [Tooltip("Realtime seconds to ease from the time scale at apply time to this one. 0 = instant.")]
        [Min(0f)] public float TimeScaleEaseSeconds = 0f;
        [Tooltip("Optional shape of the ease, 0 to 1 over its seconds. Empty = straight line (the old behaviour).")]
        public AnimationCurve TimeScaleEaseCurve = new AnimationCurve();

        public StateEffectSource CursorSource = StateEffectSource.SameAsParent;
        public GameCursorMode Cursor = GameCursorMode.Free;

        public StateEffectSource HudSource = StateEffectSource.SameAsParent;
        public bool HudVisible = false;

        public StateEffectSource InputSource = StateEffectSource.SameAsParent;
        [Tooltip("Drag one action from each input action map this state turns on. Every other map of the input source is turned off. This does not open or close the state: set Toggle with this action on the state for that.")]
        public List<InputActionReference> InputMaps = new List<InputActionReference>();

        // Editor only: one bit per effect whose Own value the developer picked, so switching to Own never writes over it.
        [HideInInspector, SerializeField] internal int PickedOwnValues;
    }
}
