using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Turns a state's input map rules into the maps to switch on and off.
    /// IRON RULE: Game Management never changes an input map the state did not list. There is no hidden "turn everything else off":
    /// if a map is disabled, the cause is a rule in the input group of a state, and the journal and the watchdog name it.
    /// </summary>
    internal static class InputMapRuleResolver
    {
        private static readonly HashSet<string> warned = new HashSet<string>();

        // Internal so a test can start with no warning already used up (the set survives between test runs when domain reload is off).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void ResetWarnings()
        {
            warned.Clear();
        }

        /// <summary>True when the state uses map rules (the switch is on, or it already has rules). Every other state keeps the legacy behaviour, so old assets read the same.</summary>
        internal static bool UsesRules(StateEffectSettings _effects)
        {
            return _effects.UseInputMapRules || _effects.InputMapRules.Count > 0;
        }

        /// <summary>The asset the rules work on, or null when there is none.</summary>
        internal static InputActionAsset AssetOf(StateEffectSettings _effects, InputActionAsset _projectAsset)
        {
            return _effects.InputAssetChoice == InputAssetChoice.Own ? _effects.OwnInputAsset : _projectAsset;
        }

        /// <summary>
        /// Fills MapsOn and MapsOff. With no rules both are empty, so nothing is touched. Without an asset they stay null,
        /// which means "keep the last rules" and logs one warning.
        /// </summary>
        internal static void Resolve(StateSO _owner, InputActionAsset _projectAsset, ref GameEffects _wanted)
        {
            StateEffectSettings effects = _owner.Effects;
            List<InputActionMap> on = new List<InputActionMap>();
            List<InputActionMap> off = new List<InputActionMap>();
            if (effects.InputMapRules.Count > 0)
            {
                InputActionAsset asset = AssetOf(effects, _projectAsset);
                if (asset == null)
                {
                    WarnOnce(_owner, "has input map rules, but no input asset to find the maps in. Set its input asset to Own and drag one in, or choose a project input asset in Setup.");
                    return;
                }
                foreach (InputMapRule rule in effects.InputMapRules)
                {
                    InputActionMap map = FindMap(asset, rule);
                    if (map == null)
                    {
                        WarnOnce(_owner, "has a rule for the map '" + rule.MapName + "', which is not in " + asset.name + " any more. That rule is skipped. Remove it or pick the map again.");
                        continue;
                    }
                    List<InputActionMap> target = rule.Switch == InputMapSwitch.On ? on : off;
                    target.Add(map);
                }
                // A toggle key must keep working, so its map is never turned off by a state.
                foreach (InputActionMap toggleMap in StateToggleInput.AlwaysOnMaps)
                {
                    off.Remove(toggleMap);
                    if (!on.Contains(toggleMap))
                    {
                        on.Add(toggleMap);
                    }
                }
            }
            _wanted.MapsOn = on.ToArray();
            _wanted.MapsOff = off.ToArray();
            _wanted.InputRuleText = Describe(_owner.name, on, off);
        }

        /// <summary>The words for the journal, the overlay and the watchdog: "Pause: UI on, Player off".</summary>
        internal static string Describe(string _stateName, IReadOnlyList<InputActionMap> _on, IReadOnlyList<InputActionMap> _off)
        {
            if (_on.Count == 0 && _off.Count == 0)
            {
                return _stateName + ": no input map rules";
            }
            List<string> parts = new List<string>();
            foreach (InputActionMap map in _on)
            {
                parts.Add(map.name + " on");
            }
            foreach (InputActionMap map in _off)
            {
                parts.Add(map.name + " off");
            }
            return _stateName + ": " + string.Join(", ", parts);
        }

        private static InputActionMap FindMap(InputActionAsset _asset, InputMapRule _rule)
        {
            InputActionMap map = string.IsNullOrEmpty(_rule.MapId) ? null : _asset.FindActionMap(_rule.MapId);
            if (map == null && !string.IsNullOrEmpty(_rule.MapName))
            {
                map = _asset.FindActionMap(_rule.MapName);
            }
            return map;
        }

        private static void WarnOnce(StateSO _state, string _text)
        {
            if (!warned.Add(_state.name + _text))
            {
                return;
            }
            Debug.LogWarning("[Game management] The state '" + _state.name + "' " + _text, _state);
        }
    }
}
