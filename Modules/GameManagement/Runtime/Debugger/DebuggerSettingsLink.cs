using System;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Debugging
{
    /// <summary>Gives the overlay the game management settings and a key listener that follows them.</summary>
    /// <remarks>
    /// A player can load the settings after the overlay was made, so the overlay asks again when a scene loads and each time it
    /// is shown. A listener is replaced only when the settings or their toggle action really changed.
    /// </remarks>
    internal class DebuggerSettingsLink : IDisposable
    {
        private readonly Func<GameManagementSettings> find;
        private InputAction source;

        public GameManagementSettings Settings { get; private set; }

        /// <summary>Never null. It listens to nothing until the settings give a toggle action.</summary>
        public DebuggerToggleInput Toggle { get; private set; }

        public DebuggerSettingsLink(Func<GameManagementSettings> _find)
        {
            find = _find;
            Toggle = new DebuggerToggleInput(null);
            Refresh();
        }

        public void Refresh()
        {
            GameManagementSettings found = find();
            if (found == null)
            {
                return;
            }

            Settings = found;
            InputAction action = found.DebuggerToggleAction != null ? found.DebuggerToggleAction.action : null;
            if (action == source)
            {
                return;
            }
            source = action;
            Toggle.Dispose();
            Toggle = new DebuggerToggleInput(action);
        }

        public void Dispose()
        {
            Toggle.Dispose();
        }
    }
}
