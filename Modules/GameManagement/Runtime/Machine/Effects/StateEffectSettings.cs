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
        /// <summary>Whether the time scale follows the parent or this state sets it.</summary>
        public StateEffectSource TimeScaleSource = StateEffectSource.SameAsParent;
        /// <summary>The time scale when this state sets its own.</summary>
        [Range(0f, 1f)] public float TimeScale = 1f;
        /// <summary>Real seconds to ease to this time scale. 0 means at once.</summary>
        [Tooltip("Realtime seconds to ease from the time scale at apply time to this one. 0 = instant.")]
        [Min(0f)] public float TimeScaleEaseSeconds = 0f;
        /// <summary>The shape of the time scale ease. Empty means a straight line.</summary>
        [Tooltip("Optional shape of the ease, 0 to 1 over its seconds. Empty = straight line (the old behaviour).")]
        public AnimationCurve TimeScaleEaseCurve = new AnimationCurve();

        /// <summary>Whether the cursor follows the parent or this state sets it.</summary>
        public StateEffectSource CursorSource = StateEffectSource.SameAsParent;
        /// <summary>The cursor mode when this state sets its own.</summary>
        public GameCursorMode Cursor = GameCursorMode.Free;

        /// <summary>Whether the HUD follows the parent or this state sets it.</summary>
        public StateEffectSource HudSource = StateEffectSource.SameAsParent;
        /// <summary>Show the HUD when this state sets its own.</summary>
        public bool HudVisible = false;

        /// <summary>Whether the input maps follow the parent or this state sets them.</summary>
        public StateEffectSource InputSource = StateEffectSource.SameAsParent;
        /// <summary>The legacy list: only the maps of these actions stay on.</summary>
        [Tooltip("Drag one action from each input action map this state turns on. Every other map of the input source is turned off. This does not open or close the state: set Toggle input actions in the Open and close group of the state for that.")]
        public List<InputActionReference> InputMaps = new List<InputActionReference>();

        /// <summary>On: use the input map rules. Off: use the legacy list.</summary>
        [Tooltip("On: this state uses the input map rules below, and maps it does not list are left alone. Off: it uses the legacy list above (only those maps on, every other map off). Old states read as off.")]
        public bool UseInputMapRules = false;
        /// <summary>Which input asset the input map rules work on.</summary>
        [Tooltip("Which input asset the input map rules below work on. Project default is the asset chosen in Setup.")]
        public InputAssetChoice InputAssetChoice = InputAssetChoice.ProjectDefault;
        /// <summary>The input asset used when the choice is Own.</summary>
        [Tooltip("The input asset used when the choice is Own.")]
        public InputActionAsset OwnInputAsset;
        /// <summary>The maps this state turns on or off while it is on top.</summary>
        [Tooltip("The maps this state turns on or off while it is on top. A map that is not listed is left as it was.")]
        public List<InputMapRule> InputMapRules = new List<InputMapRule>();

        // Editor only: one bit per effect whose Own value the developer picked, so switching to Own never writes over it.
        [HideInInspector, SerializeField] internal int PickedOwnValues;
    }
}
