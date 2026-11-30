using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>A game the test controls by hand: every value the watchdog reads is a field.</summary>
    public class FakeWatchdogWorld : IWatchdogWorld
    {
        public float Now { get; set; }
        public float TimeScale { get; set; } = 1f;
        public bool IsCursorVisible { get; set; }
        public bool IsCursorLocked { get; set; } = true;
        public bool IsHudVisible { get; set; } = true;
        public bool IsEasing { get; set; }
        public bool IsSceneChanging { get; set; }

        public event Action SceneEventHappened;

        public void RaiseSceneEvent()
        {
            SceneEventHappened?.Invoke();
        }

        public void GetExpectedCursor(GameCursorMode _mode, out bool _isVisible, out bool _isLocked)
        {
            _isVisible = CursorModeRule.IsVisible(_mode);
            _isLocked = CursorModeRule.IsLocked(_mode);
        }

        /// <summary>What the test says is wrong with the map rules, or null when the rules are kept.</summary>
        public string MapRuleBreaks { get; set; }

        public string DescribeBrokenMapRules(IReadOnlyList<InputActionMap> _on, IReadOnlyList<InputActionMap> _off)
        {
            return MapRuleBreaks;
        }

        public bool? AreOnlyTheseMapsEnabled(IReadOnlyList<InputActionMap> _wanted)
        {
            return null;
        }

        public string DescribeEnabledMaps()
        {
            return "unknown";
        }
    }
}
