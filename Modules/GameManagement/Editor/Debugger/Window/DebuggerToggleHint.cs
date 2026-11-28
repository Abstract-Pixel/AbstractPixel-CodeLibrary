using System.Collections.Generic;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The one sentence that says which input shows and hides the in-game debugger.</summary>
    internal static class DebuggerToggleHint
    {
        private const string WhereToSet = "Project Settings > Game Management > Debugger";

        /// <param name="_editorKey">The Editor shortcut's key (F8), or empty.</param>
        /// <param name="_actionBinding">What the configured action is bound to, or empty.</param>
        /// <param name="_actionName">The configured action's name, or empty when none is set.</param>
        public static string For(string _editorKey, string _actionBinding, string _actionName)
        {
            bool hasKey = !string.IsNullOrEmpty(_editorKey);
            bool hasAction = !string.IsNullOrEmpty(_actionName);
            if (!hasKey && !hasAction)
            {
                return $"No toggle input is set. Pick an action in {WhereToSet}.";
            }

            List<string> parts = new List<string>();
            if (hasKey)
            {
                parts.Add($"{_editorKey} in the Editor");
            }
            if (hasAction)
            {
                string binding = string.IsNullOrEmpty(_actionBinding) ? "unbound" : _actionBinding;
                parts.Add($"{binding} (action {_actionName})");
            }
            else
            {
                parts.Add($"no action set ({WhereToSet})");
            }
            return "Shows and hides the in-game debugger: " + string.Join(" · ", parts);
        }
    }
}
