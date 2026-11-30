using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The input a new state gets from Setup, so a developer who accepts the defaults edits nothing. Pause is toggled with its Pause
    /// action and left with Back. Settings is left with Back. Play switches Player on and UI off, every other menu the reverse.
    /// Only actions and maps the project's input asset really has are used, and the state uses the Project default asset.
    /// </summary>
    internal static class OnboardingInputDefaults
    {
        private const string PlayerMapName = "Player";
        private const string UiMapName = "UI";
        private const string PauseActionName = "Pause";
        private const string BackActionName = "Back";
        private const string CancelActionName = "Cancel";

        /// <summary>The references to the actions of this asset. They are sub-assets of the asset file.</summary>
        internal static List<InputActionReference> ReferencesOf(InputActionAsset _asset)
        {
            List<InputActionReference> found = new List<InputActionReference>();
            HashSet<System.Guid> seen = new HashSet<System.Guid>();
            string path = _asset != null ? AssetDatabase.GetAssetPath(_asset) : string.Empty;
            if (string.IsNullOrEmpty(path))
            {
                return found;
            }
            foreach (UnityEngine.Object loaded in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                InputActionReference reference = loaded as InputActionReference;
                // A reimport can leave an old and a new reference to the same action; one is enough.
                if (reference != null && reference.action != null && seen.Add(reference.action.id))
                {
                    found.Add(reference);
                }
            }
            return found;
        }

        /// <summary>Sets the open and close actions and the map rules. A missing action adds one note that names the fix.</summary>
        internal static void Apply(StateSO _state, string _stateName, InputActionAsset _asset, List<InputActionReference> _references, List<string> _notes)
        {
            if (_asset == null)
            {
                return;
            }
            if (_stateName == OnboardingMenuInfo.PauseStateName)
            {
                AddAction(_state.ToggleActions, _state, "Toggle input actions", PauseActionName, _references, _notes);
            }
            if (_stateName == OnboardingMenuInfo.PauseStateName || _stateName == OnboardingMenuInfo.SettingsStateName)
            {
                AddBack(_state, _references, _notes);
            }
            if (_stateName != OnboardingMenuInfo.SettingsStateName)
            {
                AddMapRules(_state, _stateName == OnboardingMenuInfo.PlayStateName, _asset);
            }
        }

        // Back is the action named Back. Unity's default asset has none, so the Cancel action of its UI map stands in.
        private static void AddBack(StateSO _state, List<InputActionReference> _references, List<string> _notes)
        {
            InputActionReference found = Find(_references, BackActionName, null);
            if (found == null)
            {
                found = Find(_references, CancelActionName, UiMapName);
            }
            if (found != null)
            {
                _state.LeaveActions.Add(found);
                return;
            }
            _notes.Add("'" + _state.name + "' has no key in Leave State input actions because the input asset has no Back action (or UI/Cancel). Add one to the asset, then pick it there in the state.");
        }

        private static void AddAction(List<InputActionReference> _list, StateSO _state, string _listName, string _actionName, List<InputActionReference> _references, List<string> _notes)
        {
            InputActionReference found = Find(_references, _actionName, null);
            if (found != null)
            {
                _list.Add(found);
                return;
            }
            _notes.Add("'" + _state.name + "' has no key in " + _listName + " because the input asset has no " + _actionName + " action. Add a " + _actionName + " action with the button on this page, or pick one in the state.");
        }

        private static InputActionReference Find(List<InputActionReference> _references, string _actionName, string _mapName)
        {
            foreach (InputActionReference reference in _references)
            {
                if (reference == null || reference.action == null || !string.Equals(reference.action.name, _actionName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (_mapName == null || (reference.action.actionMap != null && string.Equals(reference.action.actionMap.name, _mapName, StringComparison.OrdinalIgnoreCase)))
                {
                    return reference;
                }
            }
            return null;
        }

        // Own with no rules would switch every map off, so a state only becomes Own when at least one map is found.
        private static void AddMapRules(StateSO _state, bool _isPlay, InputActionAsset _asset)
        {
            StateEffectSettings effects = _state.Effects;
            int before = effects.InputMapRules.Count;
            AddRule(effects, _asset.FindActionMap(PlayerMapName, false), _isPlay ? InputMapSwitch.On : InputMapSwitch.Off);
            AddRule(effects, _asset.FindActionMap(UiMapName, false), _isPlay ? InputMapSwitch.Off : InputMapSwitch.On);
            if (effects.InputMapRules.Count == before)
            {
                return;
            }
            effects.InputSource = StateEffectSource.Own;
            effects.InputAssetChoice = InputAssetChoice.ProjectDefault;
            effects.UseInputMapRules = true;
            // The inspector must never replace this Own choice with a parent's value later.
            effects.PickedOwnValues |= 1 << (int)StateEffectKind.Input;
        }

        private static void AddRule(StateEffectSettings _effects, InputActionMap _map, InputMapSwitch _switch)
        {
            if (_map != null)
            {
                _effects.InputMapRules.Add(new InputMapRule(_map.id.ToString(), _map.name, _switch));
            }
        }
    }
}
