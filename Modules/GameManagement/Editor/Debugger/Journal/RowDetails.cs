using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AbstractPixel.GameManagement.Debugging;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>What the footer shows for one record: its title, the effects it changed (only those) and the stack before and after.</summary>
    internal class RowDetails
    {
        public const string TimeName = "Time";
        public const string CursorName = "Cursor";
        public const string HudName = "HUD";
        public const string InputName = "Input";
        private const string NoEffectChanged = "No effect changed.";

        public string Title = string.Empty;

        /// <summary>Who asked, name first and then what kind of component it was.</summary>
        public string RequesterText = string.Empty;

        /// <summary>Why the machine turned the request down or what it noted, or empty.</summary>
        public string ReasonText = string.Empty;

        /// <summary>A plain sentence for when there is nothing to list, or null.</summary>
        public string Message;
        public readonly List<ChangeLine> Changes = new List<ChangeLine>();
        public readonly List<DebuggerStackEntry> StackBefore = new List<DebuggerStackEntry>();
        public readonly List<DebuggerStackEntry> StackAfter = new List<DebuggerStackEntry>();

        public static RowDetails NothingSelected()
        {
            return new RowDetails { Message = "Select a row to see what it changed." };
        }

        public static RowDetails From(TransitionRecord _record, GameStateCatalog _catalog)
        {
            RowDetails details = new RowDetails();
            string stateName = _record.State != null ? _record.State.name : "(no state)";
            string time = _record.Time.ToString("0.000", CultureInfo.InvariantCulture);
            details.Title = $"{_record.Kind} {stateName} at {time}";
            string requester = RequesterLabel.From(_record).Full;
            details.RequesterText = requester.Length == 0 ? "No requester was named." : requester;
            details.ReasonText = _record.Reason ?? string.Empty;
            bool repeatsTheMessage = string.Equals(details.ReasonText.TrimEnd('.'), NoEffectChanged.TrimEnd('.'), System.StringComparison.OrdinalIgnoreCase);
            if (repeatsTheMessage)
            {
                details.ReasonText = string.Empty;
            }
            details.ReadStack(_record.StackBefore, _catalog, details.StackBefore);
            details.ReadStack(_record.StackAfter, _catalog, details.StackAfter);
            details.ReadChanges(_record.EffectsBefore, _record.EffectsAfter);
            if (details.Changes.Count == 0)
            {
                details.Message = _record.Kind == TransitionKind.Refused
                    ? "Nothing changed: the request was refused."
                    : NoEffectChanged;
            }
            return details;
        }

        private void ReadStack(StateSO[] _stack, GameStateCatalog _catalog, List<DebuggerStackEntry> _into)
        {
            for (int i = 0; i < _stack.Length; i++)
            {
                StateSO state = _stack[i];
                _into.Add(new DebuggerStackEntry
                {
                    Name = state != null ? state.name : "(no state)",
                    Color = StateColors.IndexFor(state, _catalog),
                    IsTop = i == _stack.Length - 1,
                });
            }
        }

        private void ReadChanges(GameEffects _before, GameEffects _after)
        {
            if (_before.TimeScale != _after.TimeScale)
            {
                AddChange(TimeName, TimeText(_before.TimeScale), TimeText(_after.TimeScale));
            }
            if (_before.Cursor != _after.Cursor)
            {
                AddChange(CursorName, CursorText(_before.Cursor), CursorText(_after.Cursor));
            }
            if (_before.HudVisible != _after.HudVisible)
            {
                AddChange(HudName, HudText(_before.HudVisible), HudText(_after.HudVisible));
            }
            if (_before.MapsOn != null || _after.MapsOn != null || _before.MapsOff != null || _after.MapsOff != null)
            {
                ReadMapRules(_before, _after);
                return;
            }
            ReadInput(_before.InputMaps, _after.InputMaps);
        }

        // Map rules: show the state's own words and only the maps whose switch changed. Unlisted maps are never touched, so never shown.
        private void ReadMapRules(GameEffects _before, GameEffects _after)
        {
            List<string> on = MapNames(_after.MapsOn).Where(_name => !MapNames(_before.MapsOn).Contains(_name)).ToList();
            List<string> off = MapNames(_after.MapsOff).Where(_name => !MapNames(_before.MapsOff).Contains(_name)).ToList();
            string beforeText = RuleText(_before);
            string afterText = RuleText(_after);
            if (on.Count == 0 && off.Count == 0 && beforeText == afterText)
            {
                return;
            }

            Changes.Add(new ChangeLine { Name = InputName, Before = beforeText, After = afterText, MapsOff = off, MapsOn = on, RuleText = afterText });
        }

        private static string RuleText(GameEffects _effects)
        {
            return DebuggerSnapshot.InputTextOf(_effects);
        }

        private void AddChange(string _name, string _before, string _after)
        {
            Changes.Add(new ChangeLine { Name = _name, Before = _before, After = _after });
        }

        private void ReadInput(IReadOnlyList<InputActionMap> _before, IReadOnlyList<InputActionMap> _after)
        {
            List<string> beforeNames = MapNames(_before);
            List<string> afterNames = MapNames(_after);
            List<string> off = beforeNames.Where(_name => !afterNames.Contains(_name)).ToList();
            List<string> on = afterNames.Where(_name => !beforeNames.Contains(_name)).ToList();
            bool wasUnset = _before == null;
            bool isUnset = _after == null;
            if (off.Count == 0 && on.Count == 0 && wasUnset == isUnset)
            {
                return;
            }

            ChangeLine line = new ChangeLine
            {
                Name = InputName,
                Before = MapsText(_before, beforeNames),
                After = MapsText(_after, afterNames),
                MapsOff = off,
                MapsOn = on,
            };
            Changes.Add(line);
        }

        private static List<string> MapNames(IReadOnlyList<InputActionMap> _maps)
        {
            if (_maps == null)
            {
                return new List<string>();
            }
            return _maps.Where(_map => _map != null).Select(_map => _map.name).ToList();
        }

        private static string MapsText(IReadOnlyList<InputActionMap> _maps, List<string> _names)
        {
            if (_maps == null)
            {
                return DebuggerSnapshot.Unset;
            }
            return _names.Count == 0 ? "None" : string.Join(" + ", _names);
        }

        private static string TimeText(float? _timeScale)
        {
            return _timeScale.HasValue ? _timeScale.Value.ToString("0.##", CultureInfo.InvariantCulture) : DebuggerSnapshot.Unset;
        }

        private static string CursorText(GameCursorMode? _cursor)
        {
            return _cursor.HasValue ? DebuggerSnapshot.NameOf(_cursor.Value) : DebuggerSnapshot.Unset;
        }

        private static string HudText(bool? _hud)
        {
            if (!_hud.HasValue)
            {
                return DebuggerSnapshot.Unset;
            }
            return _hud.Value ? "Shown" : "Hidden";
        }
    }
}
