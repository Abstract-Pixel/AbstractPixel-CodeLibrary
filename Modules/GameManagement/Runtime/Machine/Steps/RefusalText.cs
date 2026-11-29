using System.Collections.Generic;
using System.Linq;

namespace AbstractPixel.GameManagement
{
    /// <summary>The text of each refusal: what went wrong, where to fix it and how. Plain C#.</summary>
    internal static class RefusalText
    {
        private const string SettingsPlace = "Project Settings > Abstract Pixel > Game Management";

        public static string NoState()
        {
            return "no state was given. Pass a state to Request, or assign one in the requester's Inspector.";
        }

        public static string NoCatalog()
        {
            return $"the Game Management settings have no state list. Assign a state catalog in {SettingsPlace}.";
        }

        public static string NotInCatalog(StateSO _state)
        {
            return $"{_state.name} is not in the state catalog. Add it to the state list in {SettingsPlace}.";
        }

        public static string InDelay(StateSO _top)
        {
            return $"{_top.name} is in its execution delay. Wait for it to end, call SkipDelay, or lower its Execution Delay on the state asset.";
        }

        public static string NeedsParentOnTop(StateSO _state)
        {
            IEnumerable<string> names = _state.Parents.Where(_parent => _parent != null).Select(_parent => _parent.name);
            string parents = string.Join(" or ", names);
            if (parents.Length == 0)
            {
                return $"{_state.name} is a sub-state, but its Parents list has no state assigned. Open the {_state.name} asset and assign its parent under Parents.";
            }
            return $"{_state.name} needs {parents} on top. Enter {parents} first, or change the Parents list on the {_state.name} asset.";
        }

        public static string LowerThanActive(StateSO _state, StateSO _main)
        {
            return $"{_main.name} is higher. Leave {_main.name} first, or move {_state.name} above it in the state list in {SettingsPlace}.";
        }
    }
}
