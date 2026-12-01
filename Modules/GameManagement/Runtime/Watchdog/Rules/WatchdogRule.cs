using System.Collections.Generic;

namespace AbstractPixel.GameManagement
{
    /// <summary>The watchdog's two rules, fed values each frame. Plain C#: tests need no Play mode. It only reads and answers.</summary>
    /// <remarks>
    /// - Rule A: a state is on top and the real time scale, cursor, HUD or input maps differ from what it wants.
    /// - Rule B: no state is active and time is 0.
    /// - Either one warns once the problem lasted longer than the grace period, then stays quiet until the game matched once.
    /// - A settling frame (ease, delay, scene change) and a noted event restart the grace timer.
    /// </remarks>
    public class WatchdogRule
    {
        /// <summary>The default grace period: 3 seconds.</summary>
        public const float DefaultGraceSeconds = 3f;
        /// <summary>How close the time scale must be to count as equal.</summary>
        public const float TimeTolerance = 0.01f;

        private readonly float graceSeconds;
        private float problemSince = -1f;
        private bool hasWarned;

        public WatchdogRule(float _graceSeconds = DefaultGraceSeconds)
        {
            graceSeconds = _graceSeconds;
        }

        /// <summary>How long a difference may last before a warning.</summary>
        public float GraceSeconds
        {
            get { return graceSeconds; }
        }

        /// <summary>A machine step or a scene event happened: the grace period starts again.</summary>
        public void NoteEvent()
        {
            problemSince = -1f;
        }

        /// <summary>Returns a warning the first frame a problem has lasted longer than the grace period, otherwise null.</summary>
        public WatchdogWarning? Evaluate(WatchdogFrame _frame)
        {
            return Evaluate(_frame, null);
        }

        /// <summary>Same, but the frame may carry no text. The text is only needed for a warning, so it is read then, with <paramref name="_readFrameWithText"/>.</summary>
        public WatchdogWarning? Evaluate(WatchdogFrame _frame, System.Func<WatchdogFrame> _readFrameWithText)
        {
            if (_frame.IsSettling)
            {
                problemSince = -1f;
                return null;
            }

            WatchdogRuleKind kind;
            bool hasProblem = FindProblem(_frame, out kind);
            if (!hasProblem)
            {
                problemSince = -1f;
                hasWarned = false;
                return null;
            }

            if (problemSince < 0f)
            {
                problemSince = _frame.Now;
            }
            if (hasWarned || _frame.Now - problemSince <= graceSeconds)
            {
                return null;
            }

            hasWarned = true;
            WatchdogFrame described = _readFrameWithText != null ? _readFrameWithText() : _frame;
            return new WatchdogWarning { Rule = kind, Differences = Describe(described, kind) };
        }

        private static bool FindProblem(WatchdogFrame _frame, out WatchdogRuleKind _kind)
        {
            if (_frame.HasTopState)
            {
                _kind = WatchdogRuleKind.EffectsDiffer;
                return TimeDiffers(_frame) || Differs(_frame.Cursor) || Differs(_frame.Hud) || Differs(_frame.Maps);
            }

            _kind = WatchdogRuleKind.StuckAtZero;
            return _frame.ObservedTimeScale <= TimeTolerance;
        }

        private static bool TimeDiffers(WatchdogFrame _frame)
        {
            return _frame.WantedTimeScale.HasValue
                && System.Math.Abs(_frame.ObservedTimeScale - _frame.WantedTimeScale.Value) > TimeTolerance;
        }

        private static bool Differs(WatchdogReading _reading)
        {
            return _reading.IsWatched && !_reading.Matches;
        }

        private static string[] Describe(WatchdogFrame _frame, WatchdogRuleKind _kind)
        {
            if (_kind == WatchdogRuleKind.StuckAtZero)
            {
                return new[] { "time scale is " + _frame.ObservedTimeScale + " and no state is active" };
            }

            List<string> lines = new List<string>();
            if (TimeDiffers(_frame))
            {
                lines.Add("time scale is " + _frame.ObservedTimeScale + " but the state wants " + _frame.WantedTimeScale.Value);
            }
            AddLine(lines, "cursor", _frame.Cursor);
            AddLine(lines, "HUD", _frame.Hud);
            AddLine(lines, "input maps", _frame.Maps);
            return lines.ToArray();
        }

        private static void AddLine(List<string> _lines, string _name, WatchdogReading _reading)
        {
            if (Differs(_reading))
            {
                _lines.Add(_name + " is " + _reading.Observed + " but the state wants " + _reading.Wanted);
            }
        }
    }
}
