using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// Finds an action that is listed twice in one list, or in both Toggle and Leave State input actions, and removes the extra one.
    /// At runtime one press still acts once, so this is a tidy-up hint and never a block.
    /// </summary>
    internal static class StateOpenCloseDuplicates
    {
        private const string ToggleName = "Toggle input actions";
        private const string LeaveName = "Leave State input actions";

        /// <summary>One plain sentence per duplicate. Empty rows are never duplicates.</summary>
        internal static List<string> Find(StateSO _state)
        {
            List<string> found = new List<string>();
            AddRepeats(_state.ToggleActions, ToggleName, found);
            AddRepeats(_state.LeaveActions, LeaveName, found);
            List<InputActionReference> reported = new List<InputActionReference>();
            foreach (InputActionReference leave in _state.LeaveActions)
            {
                if (leave == null || ContainsSame(reported, leave) || !ContainsSame(_state.ToggleActions, leave))
                {
                    continue;
                }
                reported.Add(leave);
                found.Add("\"" + NameOf(leave) + "\" is in both Toggle input actions and Leave State input actions. Toggle already closes the state, so the Leave list can drop it.");
            }
            return found;
        }

        /// <summary>Removes later repeats in each list, then removes from Leave State input actions whatever Toggle already has. Returns how many rows went.</summary>
        internal static int Fix(StateSO _state)
        {
            Undo.RecordObject(_state, "Remove duplicate actions");
            int removed = RemoveRepeats(_state.ToggleActions);
            removed += RemoveRepeats(_state.LeaveActions);
            for (int i = _state.LeaveActions.Count - 1; i >= 0; i--)
            {
                if (_state.LeaveActions[i] != null && ContainsSame(_state.ToggleActions, _state.LeaveActions[i]))
                {
                    _state.LeaveActions.RemoveAt(i);
                    removed++;
                }
            }
            EditorUtility.SetDirty(_state);
            return removed;
        }

        private static void AddRepeats(List<InputActionReference> _list, string _listName, List<string> _found)
        {
            List<InputActionReference> seen = new List<InputActionReference>();
            List<InputActionReference> reported = new List<InputActionReference>();
            foreach (InputActionReference reference in _list)
            {
                if (reference == null)
                {
                    continue;
                }
                if (ContainsSame(seen, reference) && !ContainsSame(reported, reference))
                {
                    reported.Add(reference);
                    _found.Add("\"" + NameOf(reference) + "\" is listed more than once in " + _listName + ".");
                }
                seen.Add(reference);
            }
        }

        private static int RemoveRepeats(List<InputActionReference> _list)
        {
            int removed = 0;
            for (int i = _list.Count - 1; i >= 0; i--)
            {
                if (_list[i] == null)
                {
                    continue;
                }
                for (int earlier = 0; earlier < i; earlier++)
                {
                    if (IsSame(_list[earlier], _list[i]))
                    {
                        _list.RemoveAt(i);
                        removed++;
                        break;
                    }
                }
            }
            return removed;
        }

        private static bool ContainsSame(List<InputActionReference> _list, InputActionReference _reference)
        {
            foreach (InputActionReference other in _list)
            {
                if (IsSame(other, _reference))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsSame(InputActionReference _a, InputActionReference _b)
        {
            if (_a == null || _b == null)
            {
                return false;
            }
            return _a == _b || (_a.action != null && _a.action == _b.action);
        }

        private static string NameOf(InputActionReference _reference)
        {
            return _reference.action != null ? _reference.action.name : _reference.name;
        }
    }
}
