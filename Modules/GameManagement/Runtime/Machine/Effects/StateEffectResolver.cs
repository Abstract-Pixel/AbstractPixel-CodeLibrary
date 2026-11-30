using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement
{
    /// <summary>Works out the wanted effects from a stack, top state first. Pure.</summary>
    public static class StateEffectResolver
    {
        public static GameEffects Resolve(IReadOnlyList<StateSO> _stack, NoStateTimeScale _noStateTime)
        {
            GameEffects wanted = new GameEffects();
            if (_stack.Count == 0)
            {
                if (_noStateTime == NoStateTimeScale.SetToOne)
                {
                    wanted.TimeScale = 1f;
                }
                return wanted;
            }

            StateEffectSettings timeOwner = FindOwner(_stack, _effects => _effects.TimeScaleSource);
            if (timeOwner != null)
            {
                wanted.TimeScale = timeOwner.TimeScale;
                wanted.TimeScaleEaseSeconds = timeOwner.TimeScaleEaseSeconds;
                wanted.TimeScaleEaseCurve = timeOwner.TimeScaleEaseCurve;
            }

            StateEffectSettings cursorOwner = FindOwner(_stack, _effects => _effects.CursorSource);
            if (cursorOwner != null)
            {
                wanted.Cursor = cursorOwner.Cursor;
            }

            StateEffectSettings hudOwner = FindOwner(_stack, _effects => _effects.HudSource);
            if (hudOwner != null)
            {
                wanted.HudVisible = hudOwner.HudVisible;
            }

            StateSO inputOwner = FindOwnerState(_stack, _effects => _effects.InputSource);
            if (inputOwner != null)
            {
                wanted.InputMaps = MapsOf(inputOwner);
            }
            return wanted;
        }

        /// <summary>"Keep" fields take the last applied value, so a state that keeps everything changes nothing.</summary>
        public static GameEffects WithKeptValues(GameEffects _wanted, GameEffects _last)
        {
            GameEffects result = _wanted;
            if (!result.TimeScale.HasValue)
            {
                result.TimeScale = _last.TimeScale;
                result.TimeScaleEaseSeconds = _last.TimeScaleEaseSeconds;
                result.TimeScaleEaseCurve = _last.TimeScaleEaseCurve;
            }
            result.Cursor = result.Cursor ?? _last.Cursor;
            result.HudVisible = result.HudVisible ?? _last.HudVisible;
            result.InputMaps = result.InputMaps ?? _last.InputMaps;
            return result;
        }

        // Each listed action stands for its map; a map listed twice is turned on once. An empty list is a choice
        // (all maps off). A list where no action can be used is a mistake, so it returns null, which means "keep".
        private static InputActionMap[] MapsOf(StateSO _owner)
        {
            List<InputActionReference> actions = _owner.Effects.InputMaps;
            List<InputActionMap> maps = new List<InputActionMap>();
            foreach (InputActionReference reference in actions)
            {
                if (InputReferenceCheck.IsUsable(reference) && !maps.Contains(reference.action.actionMap))
                {
                    maps.Add(reference.action.actionMap);
                }
            }
            if (maps.Count == 0 && actions.Count > 0)
            {
                InputReferenceCheck.WarnOnce(_owner);
                return null;
            }
            foreach (InputActionMap toggleMap in StateToggleInput.AlwaysOnMaps)
            {
                if (!maps.Contains(toggleMap))
                {
                    maps.Add(toggleMap);
                }
            }
            return maps.ToArray();
        }

        private static StateEffectSettings FindOwner(IReadOnlyList<StateSO> _stack, Func<StateEffectSettings, StateEffectSource> _sourceOf)
        {
            StateSO owner = FindOwnerState(_stack, _sourceOf);
            return owner != null ? owner.Effects : null;
        }

        private static StateSO FindOwnerState(IReadOnlyList<StateSO> _stack, Func<StateEffectSettings, StateEffectSource> _sourceOf)
        {
            for (int i = _stack.Count - 1; i >= 0; i--)
            {
                if (_sourceOf(_stack[i].Effects) == StateEffectSource.Own)
                {
                    return _stack[i];
                }
            }
            return null;
        }
    }
}
