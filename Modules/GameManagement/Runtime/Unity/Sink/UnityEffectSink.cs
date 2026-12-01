using System;
using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>Applies the machine's effects to the game: time scale (eased in realtime), cursor, HUD and input maps.</summary>
    /// <remarks>
    /// - Time eases from its value at apply time, so a script that set 0.6 just before Game Over eases from 0.6.
    /// - The cursor goes through <see cref="GameCursorController"/>, which still hides it while a controller is used.
    /// - With no input source the input maps are left alone.
    /// - Each step runs even when an earlier one threw. The failures are thrown together at the end, so the machine can log them once and send every effect again next time.
    /// - <see cref="GameStateDriver"/> calls <see cref="Step"/> each frame with unscaled time.
    /// </remarks>
    public class UnityEffectSink : IGameEffectSink
    {
        private readonly ITimeScaleTarget timeScale;
        private readonly TimeScaleEase ease = new TimeScaleEase();

        public UnityEffectSink(ITimeScaleTarget _timeScale, IInputSource _inputSource)
        {
            timeScale = _timeScale;
            InputSource = _inputSource;
        }

        /// <summary>The input source in use, or null to leave input alone.</summary>
        public IInputSource InputSource { get; set; }

        /// <summary>True while a time scale ease is running.</summary>
        internal bool IsEasing
        {
            get { return ease.IsRunning; }
        }

        /// <summary>Applies the effects that have a value to the time scale, cursor, HUD and input maps. Null fields stay as they are. If a step throws, the other steps still run and the errors come back together in one AggregateException.</summary>
        public void Apply(GameEffects _effects)
        {
            List<Exception> failures = new List<Exception>();
            RunStep(ApplyTimeScale, _effects, failures);
            RunStep(ApplyCursor, _effects, failures);
            RunStep(ApplyHud, _effects, failures);
            RunStep(ApplyInputMaps, _effects, failures);
            RunStep(ApplyInputMapRules, _effects, failures);
            if (failures.Count > 0)
            {
                throw new AggregateException("An effect step threw. The other steps ran.", failures);
            }
        }

        /// <summary>Moves a running ease on by unscaled seconds.</summary>
        public void Step(float _unscaledSeconds)
        {
            if (ease.IsRunning)
            {
                timeScale.TimeScale = ease.Step(_unscaledSeconds);
            }
        }

        private static void RunStep(Action<GameEffects> _step, GameEffects _effects, List<Exception> _failures)
        {
            try
            {
                _step(_effects);
            }
            catch (Exception exception)
            {
                _failures.Add(exception);
            }
        }

        private void ApplyTimeScale(GameEffects _effects)
        {
            if (!_effects.TimeScale.HasValue)
            {
                return;
            }
            ease.Start(timeScale.TimeScale, _effects.TimeScale.Value, _effects.TimeScaleEaseSeconds, _effects.TimeScaleEaseCurve);
            if (_effects.TimeScaleEaseSeconds <= 0f)
            {
                timeScale.TimeScale = ease.Step(0f);
            }
        }

        private void ApplyCursor(GameEffects _effects)
        {
            if (_effects.Cursor.HasValue)
            {
                GameCursorController.UseMachineCursor(_effects.Cursor.Value);
            }
        }

        private void ApplyHud(GameEffects _effects)
        {
            if (_effects.HudVisible.HasValue)
            {
                GameHud.SetVisible(_effects.HudVisible.Value);
            }
        }

        // Acts on the maps themselves, so it needs no input source. Maps that are in neither list are never touched.
        private static void ApplyInputMapRules(GameEffects _effects)
        {
            if (_effects.MapsOn != null)
            {
                foreach (UnityEngine.InputSystem.InputActionMap map in _effects.MapsOn)
                {
                    map.Enable();
                }
            }
            if (_effects.MapsOff != null)
            {
                foreach (UnityEngine.InputSystem.InputActionMap map in _effects.MapsOff)
                {
                    map.Disable();
                }
            }
        }

        private void ApplyInputMaps(GameEffects _effects)
        {
            if (_effects.InputMaps != null && InputSource != null)
            {
                InputSource.EnableOnly(_effects.InputMaps);
            }
        }
    }
}
