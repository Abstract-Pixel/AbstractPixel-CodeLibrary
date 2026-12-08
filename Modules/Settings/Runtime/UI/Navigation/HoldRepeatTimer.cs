using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Tells when a held menu direction should move one more row. The first repeat comes after FirstDelay seconds, then the
    /// gap between repeats shrinks from StartInterval to FastestInterval over SecondsToFastest, so a long hold moves faster.
    /// Has no Unity dependency so the rules can be tested without a scene.
    /// </summary>
    public class HoldRepeatTimer
    {
        public readonly float FirstDelay;
        public readonly float StartInterval;
        public readonly float FastestInterval;
        public readonly float SecondsToFastest;

        private bool isHeld = false;
        private float pressedAt = 0f;
        private float nextRepeatAt = 0f;

        public HoldRepeatTimer(float _firstDelay, float _startInterval, float _fastestInterval, float _secondsToFastest)
        {
            FirstDelay = _firstDelay;
            StartInterval = _startInterval;
            FastestInterval = _fastestInterval;
            SecondsToFastest = _secondsToFastest;
        }

        public bool IsHeld
        {
            get { return isHeld; }
        }

        public void Press(float _now)
        {
            isHeld = true;
            pressedAt = _now;
            nextRepeatAt = _now + FirstDelay;
        }

        public void Release()
        {
            isHeld = false;
        }

        /// <summary>True once each time a repeat is due. A slow frame gives one repeat, never a burst.</summary>
        public bool ConsumeRepeat(float _now)
        {
            if (isHeld == false || _now < nextRepeatAt)
            {
                return false;
            }

            nextRepeatAt = _now + IntervalAfterHolding(_now - pressedAt);
            return true;
        }

        /// <summary>The gap to the next repeat after the direction was held this long.</summary>
        public float IntervalAfterHolding(float _heldSeconds)
        {
            if (SecondsToFastest <= 0f)
            {
                return FastestInterval;
            }

            float progress = Math.Max(0f, Math.Min(1f, (_heldSeconds - FirstDelay) / SecondsToFastest));
            return StartInterval + (FastestInterval - StartInterval) * progress;
        }
    }
}
