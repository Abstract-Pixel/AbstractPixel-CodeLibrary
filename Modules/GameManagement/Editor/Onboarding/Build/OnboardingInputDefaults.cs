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

        /// <summary>The references to the actions of this asset. They are sub-assets of the asset file.</summary>
        internal static List<InputActionReference> ReferencesOf(InputActionAsset _asset)
        {
            List<InputActionReference> found = new List<InputActionReference>();
            string path = _asset != null ? AssetDatabase.GetAssetPath(_asset) : string.Empty;
            if (string.IsNullOrEmpty(path))
            {
                return found;
            }
            foreach (UnityEngine.Object loaded in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                InputActionReference reference = loaded as InputActionReference;
                if (reference != null && reference.action != null)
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
                AddAction(_state.LeaveActions, _state, "Leave State input actions", BackActionName, _references, _notes);
            }
            if (_stateName != OnboardingMenuInfo.SettingsStateName)
            {
                AddMapRules(_state, _stateName == OnboardingMenuInfo.PlayStateName, _asset);
            }
        }

        private static void AddAction(List<InputActionReference> _list, StateSO _state, string _listName, string _actionName, List<InputActionReference> _references, List<string> _notes)
        {
            foreach (InputActionReference reference in _references)
            {
                if (reference != null && reference.action != null && string.Equals(reference.action.name, _actionName, StringComparison.OrdinalIgnoreCase))
                {
                    _list.Add(reference);
                    return;
                }
            }
            _notes.Add("The input asset has no action named " + _actionName + ", so '" + _state.name + "' has no key in " + _listName
                + ". Add an " + _actionName + " action to the asset, then pick it under " + _listName + " in the state.");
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
