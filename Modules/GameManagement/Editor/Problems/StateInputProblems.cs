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

        public static void RemoveBroken(StateSO _state)
        {
            _state.Effects.InputMaps.RemoveAll(_reference => !InputReferenceCheck.IsUsable(_reference));
        }
    }
}
