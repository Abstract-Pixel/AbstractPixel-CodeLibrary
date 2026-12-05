using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Editor
{
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    /// <summary>
    /// Adds a Pause action (Esc and gamepad Start) to the project's input asset, only when the developer clicks the button.
    /// The action goes into the map "GameManagement" (made when it is missing). Nothing else in the asset is changed.
    /// </summary>
    internal static class OnboardingPauseAction
    {
        internal const string ACTION_NAME = "Pause";
        internal const string MAP_NAME = "GameManagement";
        private static InputActionAsset lastEdited;
        private static bool listening;

        /// <summary>True when no action in the list is named Pause.</summary>
        internal static bool IsMissing(List<InputActionReference> _references)
        {
            foreach (InputActionReference reference in _references)
            {
                if (reference != null && reference.action != null && string.Equals(reference.action.name, ACTION_NAME, System.StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>The input asset the chosen input source points at, or null for None.</summary>
        internal static InputActionAsset AssetOf(OnboardingChoices _choices)
        {
            switch (_choices.InputSource)
            {
                case InputSourceKind.ProjectWideActions:
                    return InputSystem.actions;
                case InputSourceKind.ChosenAsset:
                    return _choices.InputActions;
                default:
                    return null;
            }
        }

        /// <summary>The words on the button.</summary>
        internal static string ButtonText(InputActionAsset _asset)
        {
            return "Add a Pause action (Esc and gamepad Start) to " + (_asset != null ? _asset.name : "the input asset");
        }

        /// <summary>Adds the action with Undo and returns its reference, or the one that is already there. Null when the asset is not a file in the project.</summary>
        internal static InputActionReference AddTo(InputActionAsset _asset)
        {
            string path = _asset != null ? AssetDatabase.GetAssetPath(_asset) : string.Empty;
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", System.StringComparison.Ordinal))
            {
                return null;
            }
            if (IsMissing(OnboardingInputDefaults.ReferencesOf(_asset)))
            {
                // Project-wide actions are switched on in the Editor, and the Input System refuses to edit a switched-on asset.
                bool wasOn = _asset.enabled;
                _asset.Disable();
                try
                {
                    AddPause(_asset);
                    Save(_asset, path);
                }
                finally
                {
                    if (wasOn)
                    {
                        _asset.Enable();
                    }
                }
                lastEdited = _asset;
                Listen();
            }
            foreach (InputActionReference reference in OnboardingInputDefaults.ReferencesOf(_asset))
            {
                if (reference.action.name == ACTION_NAME)
                {
                    return reference;
                }
            }
            return null;
        }

        /// <summary>Puts the action in the state's Toggle input actions once.</summary>
        internal static void FillToggle(StateSO _state, InputActionReference _action)
        {
            if (_state == null || _action == null || _state.ToggleActions.Contains(_action))
            {
                return;
            }
            Undo.RecordObject(_state, "Add Pause action to " + _state.name);
            _state.ToggleActions.Add(_action);
            EditorUtility.SetDirty(_state);
        }

        private static void AddPause(InputActionAsset _asset)
        {
            Undo.RegisterCompleteObjectUndo(_asset, "Add Pause action");
            InputActionMap map = _asset.FindActionMap(MAP_NAME, false) ?? _asset.AddActionMap(MAP_NAME);
            InputAction action = map.AddAction(ACTION_NAME, InputActionType.Button);
            action.AddBinding("<Keyboard>/escape");
            action.AddBinding("<Gamepad>/start");
        }

        private static void Save(InputActionAsset _asset, string _path)
        {
            File.WriteAllText(_path, _asset.ToJson());
            AssetDatabase.ImportAsset(_path, ImportAssetOptions.ForceSynchronousImport);
        }

        // Undo and Redo change the asset in memory; the file follows.
        private static void Listen()
        {
            if (listening)
            {
                return;
            }
            listening = true;
            Undo.undoRedoPerformed += () =>
            {
                string path = lastEdited != null ? AssetDatabase.GetAssetPath(lastEdited) : string.Empty;
                if (!string.IsNullOrEmpty(path))
                {
                    Save(lastEdited, path);
                }
            };
        }
    }
}
