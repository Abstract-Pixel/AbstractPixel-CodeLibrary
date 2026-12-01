using System.Text;

namespace AbstractPixel.GameManagement
{
    /// <summary>Turns a <see cref="WatchdogWarning"/> into the one message the developer reads.</summary>
    public static class WatchdogMessage
    {
        /// <summary>Builds the warning text for the console.</summary>
        /// <param name="_topStateName">The state on top, or null when no state is active.</param>
        public static string Build(WatchdogWarning _warning, string _topStateName, float _graceSeconds)
        {
            StringBuilder message = new StringBuilder("[Game management] ");
            if (_warning.Rule == WatchdogRuleKind.StuckAtZero)
            {
                message.Append("Time looks stuck for more than " + _graceSeconds + " s: ");
            }
            else
            {
                message.Append("The game differs from state '" + _topStateName + "' for more than " + _graceSeconds + " s: ");
            }
            message.Append(string.Join("; ", _warning.Differences));
            message.Append(". ");
            if (_warning.Rule == WatchdogRuleKind.StuckAtZero)
            {
                message.Append("Fix: find the script that sets Time.timeScale to 0 and make it restore time, or request a state that sets time.");
            }
            else
            {
                message.Append("Fix: find the script that writes this value and remove it, or let the state own it (the state asset is pinged by this message).");
            }
            message.Append(" Turn these warnings off with 'Warn when effects differ' in the Game Management settings.");
            return message.ToString();
        }
    }
}
