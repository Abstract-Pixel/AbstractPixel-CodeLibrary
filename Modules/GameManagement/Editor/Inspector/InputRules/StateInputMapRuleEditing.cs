using System.Collections.Generic;
using UnityEditor;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The edits behind the input map list of a state: Leave, On or Off per map, and turning the old action list into rules.</summary>
    internal static class StateInputMapRuleEditing
    {
        /// <summary>True for a state that still uses the old action list: its listed maps on, every other map off.</summary>
        public static bool IsLegacy(StateEffectSettings _effects)
        {
            return _effects.InputSource == StateEffectSource.Own
                && !InputMapRuleResolver.UsesRules(_effects)
                && _effects.InputMaps.Count > 0;
        }

        /// <summary>The switch the state has for this map, or null for Leave (no rule: the map is left as it is).</summary>
        public static InputMapSwitch? SwitchOf(StateEffectSettings _effects, InputActionMap _map)
        {
            InputMapRule rule = Find(_effects, _map);
            return rule != null ? rule.Switch : (InputMapSwitch?)null;
        }

        /// <summary>Sets one map to On or Off, or to Leave (null) by removing its rule. Records Undo.</summary>
        public static void SetSwitch(StateSO _state, InputActionMap _map, InputMapSwitch? _switch)
        {
            Undo.RecordObject(_state, "Change input map rule");
            StateEffectSettings effects = _state.Effects;
            InputMapRule rule = Find(effects, _map);
            if (!_switch.HasValue)
            {
                effects.InputMapRules.Remove(rule);
            }
            else if (rule == null)
            {
                effects.InputMapRules.Add(new InputMapRule(_map.id.ToString(), _map.name, _switch.Value));
            }
            else
            {
                rule.Switch = _switch.Value;
                rule.MapName = _map.name;
            }
            // Once the developer edits rules, the old "only these maps on" list must never apply again.
            effects.UseInputMapRules = true;
            EditorUtility.SetDirty(_state);
        }

        /// <summary>
        /// Turns the old list into rules with the same meaning: On for each listed map, Off for every other map of the asset.
        /// With no asset only the On rules can be written, because the other maps are not known.
        /// </summary>
        public static void Convert(StateSO _state, InputActionAsset _asset)
        {
            Undo.RecordObject(_state, "Convert to map rules");
            StateEffectSettings effects = _state.Effects;
            List<InputActionMap> on = new List<InputActionMap>();
            foreach (InputActionReference reference in effects.InputMaps)
            {
                InputActionMap map = reference != null && reference.action != null ? reference.action.actionMap : null;
                if (map != null && !on.Contains(map))
                {
                    on.Add(map);
                }
            }

            effects.InputMapRules.Clear();
            foreach (InputActionMap map in on)
            {
                effects.InputMapRules.Add(new InputMapRule(map.id.ToString(), map.name, InputMapSwitch.On));
            }
            if (_asset != null)
            {
                foreach (InputActionMap map in _asset.actionMaps)
                {
                    if (!on.Contains(map))
                    {
                        effects.InputMapRules.Add(new InputMapRule(map.id.ToString(), map.name, InputMapSwitch.Off));
                    }
                }
            }
            effects.InputMaps.Clear();
            effects.UseInputMapRules = true;
            EditorUtility.SetDirty(_state);
        }

        private static InputMapRule Find(StateEffectSettings _effects, InputActionMap _map)
        {
            string id = _map.id.ToString();
            foreach (InputMapRule rule in _effects.InputMapRules)
            {
                bool sameId = !string.IsNullOrEmpty(rule.MapId) && rule.MapId == id;
                bool sameNameWithoutId = string.IsNullOrEmpty(rule.MapId) && rule.MapName == _map.name;
                if (sameId || sameNameWithoutId)
                {
                    return rule;
                }
            }
            return null;
        }
    }
}
