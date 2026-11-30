using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Finds and removes input action references on a state that no longer point at an action.</summary>
    internal static class StateInputProblems
    {
        /// <summary>The problem for one state, or null when every listed action can be used (or none are listed).</summary>
        public static StateProblem Find(StateSO _state)
        {
            int firstBroken = -1;
            int usableCount = 0;
            for (int i = 0; i < _state.Effects.InputMaps.Count; i++)
            {
                if (InputReferenceCheck.IsUsable(_state.Effects.InputMaps[i]))
                {
                    usableCount++;
                }
                else if (firstBroken < 0)
                {
                    firstBroken = i;
                }
            }
            if (firstBroken < 0)
            {
                return null;
            }

            bool noneUsable = usableCount == 0;
            string consequence = noneUsable
                ? "none of its input actions can be used, so input maps stay as they were."
                : "that slot does nothing; the other actions still work.";
            return new StateProblem
            {
                Kind = StateProblemKind.BrokenInputAction,
                IsError = noneUsable,
                State = _state,
                Slot = firstBroken,
                Message = _state.name + " has an empty or deleted input action in slot " + (firstBroken + 1) + ": " + consequence,
                FixLabel = "Remove broken actions",
                FixTooltip = "Removes the empty and deleted input actions from " + _state.name
            };
        }

        /// <summary>
        /// The row for a state that has input map rules but no asset to find the maps in, or null. The machine ignores such rules
        /// and keeps the last ones, so this is a warning. The fix is a choice the developer makes, so the button opens the settings page.
        /// </summary>
        public static StateProblem FindNoAsset(StateSO _state, InputActionAsset _projectAsset)
        {
            if (_state.Effects.InputMapRules.Count == 0 || InputMapRuleResolver.AssetOf(_state.Effects, _projectAsset) != null)
            {
                return null;
            }
            string how = _state.Effects.InputAssetChoice == InputAssetChoice.Own
                ? "Drag an input asset into this state's Own input asset field, or switch it to the project default and choose a project input asset in Setup."
                : "Choose a project input asset in Setup, or set this state's input asset to Own and drag one in.";
            return new StateProblem
            {
                Kind = StateProblemKind.NoInputAsset,
                IsError = false,
                State = _state,
                Message = _state.name + " has input map rules, but no input asset to find the maps in, so the rules are ignored. " + how,
                FixLabel = "Open settings",
                FixTooltip = "Opens the Game Management settings page, where the project input asset is chosen"
            };
        }

        public static void RemoveBroken(StateSO _state)
        {
            _state.Effects.InputMaps.RemoveAll(_reference => !InputReferenceCheck.IsUsable(_reference));
        }
    }
}
