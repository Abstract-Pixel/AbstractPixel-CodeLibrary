#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>Warn-only observer: compares the real game with what the top state wants and logs one warning when they differ for too long.</summary>
    /// <remarks>
    /// - Writes nothing: no state, no effect, no time scale. It reads the machine and an <see cref="IWatchdogWorld"/>.
    /// - Compiled only into the Editor and Development Builds, so a Release build pays nothing.
    /// - <see cref="GameStateDriver"/> calls <see cref="Step"/> each frame.
    /// - The wanted effects are worked out again only when the machine changes, never per frame.
    /// </remarks>
    public class GameWatchdog
    {
        private readonly GameStateMachine machine;
        private readonly GameManagementSettings settings;
        private readonly IWatchdogWorld world;
        private readonly WatchdogRule rule;
        private readonly System.Func<WatchdogFrame> readFrameWithText;
        private GameEffects wanted;
        private int textBuildCount;

        public GameWatchdog(GameStateMachine _machine, GameManagementSettings _settings, IWatchdogWorld _world)
        {
            machine = _machine;
            settings = _settings;
            world = _world;
            rule = new WatchdogRule();
            readFrameWithText = ReadFrameWithText;
        }

        /// <summary>How many times the watchdog built text. It stays 0 while the game matches what the state wants.</summary>
        internal int TextBuildCount
        {
            get { return textBuildCount; }
        }

        /// <summary>Starts watching the machine and the scene events.</summary>
        public void Start()
        {
            Stop();
            wanted = StateEffectResolver.Resolve(machine.Stack, settings.NoStateTimeScale, InputSourceFactory.ProjectAssetOf(settings));
            machine.Changed += HandleMachineChanged;
            world.SceneEventHappened += HandleSceneEvent;
        }

        /// <summary>Stops watching.</summary>
        public void Stop()
        {
            machine.Changed -= HandleMachineChanged;
            world.SceneEventHappened -= HandleSceneEvent;
        }

        /// <summary>Checks the game against the top state once. Call it every frame.</summary>
        public void Step()
        {
            if (!settings.WarnWhenEffectsDiffer)
            {
                rule.NoteEvent();
                return;
            }

            WatchdogWarning? warning = rule.Evaluate(ReadFrame(false), readFrameWithText);
            if (!warning.HasValue)
            {
                return;
            }

            StateSO top = machine.Top;
            string message = WatchdogMessage.Build(warning.Value, top != null ? top.name : null, rule.GraceSeconds);
            Debug.LogWarning(message, top);
        }

        private void HandleMachineChanged(TransitionRecord _record)
        {
            wanted = StateEffectResolver.Resolve(machine.Stack, settings.NoStateTimeScale, InputSourceFactory.ProjectAssetOf(settings));
            rule.NoteEvent();
        }

        private void HandleSceneEvent()
        {
            rule.NoteEvent();
        }

        private WatchdogFrame ReadFrameWithText()
        {
            return ReadFrame(true);
        }

        // Text (the cursor, HUD and map descriptions) is built only when a warning is about to fire, never on a matching frame.
        private WatchdogFrame ReadFrame(bool _withText)
        {
            if (_withText)
            {
                textBuildCount++;
            }
            WatchdogFrame frame = new WatchdogFrame
            {
                Now = world.Now,
                IsSettling = machine.IsInDelay || world.IsEasing || world.IsSceneChanging,
                HasTopState = machine.Top != null,
                ObservedTimeScale = world.TimeScale,
                WantedTimeScale = wanted.TimeScale,
            };
            if (frame.HasTopState)
            {
                frame.Cursor = ReadCursor(_withText);
                frame.Hud = ReadHud(_withText);
                frame.Maps = ReadMaps(_withText);
            }
            return frame;
        }

        private WatchdogReading ReadCursor(bool _withText)
        {
            if (!wanted.Cursor.HasValue)
            {
                return new WatchdogReading();
            }

            bool wantedVisible;
            bool wantedLocked;
            world.GetExpectedCursor(wanted.Cursor.Value, out wantedVisible, out wantedLocked);
            return new WatchdogReading
            {
                IsWatched = true,
                Matches = world.IsCursorVisible == wantedVisible && world.IsCursorLocked == wantedLocked,
                Observed = _withText ? DescribeCursor(world.IsCursorVisible, world.IsCursorLocked) : null,
                Wanted = _withText ? DescribeCursor(wantedVisible, wantedLocked) : null,
            };
        }

        private WatchdogReading ReadHud(bool _withText)
        {
            if (!wanted.HudVisible.HasValue)
            {
                return new WatchdogReading();
            }

            return new WatchdogReading
            {
                IsWatched = true,
                Matches = world.IsHudVisible == wanted.HudVisible.Value,
                Observed = _withText ? (world.IsHudVisible ? "shown" : "hidden") : null,
                Wanted = _withText ? (wanted.HudVisible.Value ? "shown" : "hidden") : null,
            };
        }

        private WatchdogReading ReadMaps(bool _withText)
        {
            if (wanted.MapsOn != null || wanted.MapsOff != null)
            {
                return ReadMapRules(_withText);
            }
            if (wanted.InputMaps == null)
            {
                return new WatchdogReading();
            }

            bool? isMatching = world.AreOnlyTheseMapsEnabled(wanted.InputMaps);
            if (!isMatching.HasValue)
            {
                return new WatchdogReading();
            }

            return new WatchdogReading
            {
                IsWatched = true,
                Matches = isMatching.Value,
                Observed = _withText ? world.DescribeEnabledMaps() : null,
                Wanted = _withText ? DescribeWantedMaps() : null,
            };
        }

        // Map rules: each map the state turns On must be enabled and each it turns Off disabled. A map no rule lists is never checked.
        private WatchdogReading ReadMapRules(bool _withText)
        {
            IReadOnlyList<InputActionMap> on = wanted.MapsOn ?? new InputActionMap[0];
            IReadOnlyList<InputActionMap> off = wanted.MapsOff ?? new InputActionMap[0];
            string broken = world.DescribeBrokenMapRules(on, off);
            return new WatchdogReading
            {
                IsWatched = true,
                Matches = broken == null,
                Observed = _withText ? broken : null,
                Wanted = _withText ? wanted.InputRuleText : null,
            };
        }

        private string DescribeWantedMaps()
        {
            string[] names = new string[wanted.InputMaps.Count];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = wanted.InputMaps[i] != null ? wanted.InputMaps[i].name : "none";
            }
            return names.Length == 0 ? "none" : string.Join("+", names);
        }

        private static string DescribeCursor(bool _isVisible, bool _isLocked)
        {
            return (_isVisible ? "visible" : "hidden") + " and " + (_isLocked ? "locked" : "free");
        }
    }
}
#endif
