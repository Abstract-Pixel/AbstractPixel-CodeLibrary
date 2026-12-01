using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>What the watchdog can see of the real game. Read only: there is nothing here that changes the game.</summary>
    public interface IWatchdogWorld
    {
        /// <summary>Unscaled realtime in seconds.</summary>
        float Now { get; }

        /// <summary>The current time scale.</summary>
        float TimeScale { get; }
        /// <summary>True when the cursor is shown.</summary>
        bool IsCursorVisible { get; }
        /// <summary>True when the cursor is locked to the window.</summary>
        bool IsCursorLocked { get; }
        /// <summary>True when the HUD is shown.</summary>
        bool IsHudVisible { get; }

        /// <summary>True while the time scale ease is running.</summary>
        bool IsEasing { get; }

        /// <summary>True from the first scene load or unload event until the frame after the active scene changed.</summary>
        bool IsSceneChanging { get; }

        /// <summary>A scene was loaded, unloaded or made active.</summary>
        event Action SceneEventHappened;

        /// <summary>The cursor the game should show for this mode on the device in use now (a controller hides it).</summary>
        void GetExpectedCursor(GameCursorMode _mode, out bool _isVisible, out bool _isLocked);

        /// <summary>Whether exactly the wanted maps are enabled, or null when the input source cannot be read.</summary>
        bool? AreOnlyTheseMapsEnabled(IReadOnlyList<InputActionMap> _wanted);

        /// <summary>Says in words which input maps are on now.</summary>
        string DescribeEnabledMaps();

        /// <summary>For a state with map rules: null when every map in _on is enabled and every map in _off is disabled, else the broken ones ("UI is off, Player is on"). Maps no rule lists are never checked.</summary>
        string DescribeBrokenMapRules(IReadOnlyList<InputActionMap> _on, IReadOnlyList<InputActionMap> _off);
    }
}
