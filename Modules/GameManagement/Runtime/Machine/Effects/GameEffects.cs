using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>The effects the stack wants. A null field means "leave it as it is".</summary>
    public struct GameEffects : IEquatable<GameEffects>
    {
        /// <summary>The time scale the stack wants, or null to leave it as it is.</summary>
        public float? TimeScale;
        /// <summary>Real seconds the time scale takes to reach its new value. 0 means at once.</summary>
        public float TimeScaleEaseSeconds;
        /// <summary>The shape of the ease from the old time scale to the new one. Empty means a straight line.</summary>
        public UnityEngine.AnimationCurve TimeScaleEaseCurve;
        /// <summary>The cursor mode the stack wants, or null to leave the cursor as it is.</summary>
        public GameCursorMode? Cursor;
        /// <summary>True to show the HUD, false to hide it, null to leave it as it is.</summary>
        public bool? HudVisible;
        /// <summary>The legacy input list: only these maps on, every other map of the input source off.</summary>
        public IReadOnlyList<InputActionMap> InputMaps;
        /// <summary>The maps a state's input map rules turn on. Null together with MapsOff means "no rules, keep".</summary>
        public IReadOnlyList<InputActionMap> MapsOn;
        /// <summary>The input maps the input map rules turn off. Null together with MapsOn means no rules.</summary>
        public IReadOnlyList<InputActionMap> MapsOff;
        /// <summary>Which state set the rules and what it set, for the journal and the watchdog ("Pause: UI on, Player off").</summary>
        public string InputRuleText;

        /// <summary>True when every effect is the same in both values.</summary>
        public bool Equals(GameEffects _other)
        {
            return TimeScale == _other.TimeScale
                && TimeScaleEaseSeconds == _other.TimeScaleEaseSeconds
                && TimeScaleEaseCurve == _other.TimeScaleEaseCurve
                && Cursor == _other.Cursor
                && HudVisible == _other.HudVisible
                && SameMaps(InputMaps, _other.InputMaps)
                && SameMaps(MapsOn, _other.MapsOn)
                && SameMaps(MapsOff, _other.MapsOff);
        }

        /// <summary>True when every effect is the same in both values.</summary>
        public override bool Equals(object _other)
        {
            return _other is GameEffects effects && Equals(effects);
        }

        /// <summary>A hash code that matches Equals.</summary>
        public override int GetHashCode()
        {
            return (TimeScale, Cursor, HudVisible).GetHashCode();
        }

        /// <summary>The effects as one line of text, for logs and the debugger.</summary>
        public override string ToString()
        {
            string maps = InputMaps == null ? "keep" : string.Join("+", MapNames(InputMaps));
            if (MapsOn != null || MapsOff != null)
            {
                maps = InputRuleText ?? "rules";
            }
            return $"time {Show(TimeScale)}, cursor {Show(Cursor)}, HUD {Show(HudVisible)}, input {maps}";
        }

        private static string Show<T>(T? _value) where T : struct
        {
            return _value.HasValue ? _value.Value.ToString() : "keep";
        }

        private static IEnumerable<string> MapNames(IReadOnlyList<InputActionMap> _maps)
        {
            foreach (InputActionMap map in _maps)
            {
                yield return map != null ? map.name : "none";
            }
        }

        private static bool SameMaps(IReadOnlyList<InputActionMap> _first, IReadOnlyList<InputActionMap> _second)
        {
            if (_first == null || _second == null)
            {
                return _first == _second;
            }
            if (_first.Count != _second.Count)
            {
                return false;
            }
            for (int i = 0; i < _first.Count; i++)
            {
                if (_first[i] != _second[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
