namespace AbstractPixel.Settings
{
    /// <summary>
    /// Counts real frames over a short window of unscaled time, so the number matches what the player gets even
    /// while the game is paused or slowed.
    /// </summary>
    internal sealed class FrameRateCounter
    {
        private const float WINDOW_SECONDS = 0.5f;

        private int framesInWindow;
        private float secondsInWindow;

        internal float FramesPerSecond { get; private set; }

        internal float FrameMilliseconds { get; private set; }

        /// <summary>Adds one frame. True when the window closed and the numbers changed.</summary>
        internal bool AddFrame(float unscaledDeltaTime)
        {
            framesInWindow++;
            secondsInWindow += unscaledDeltaTime;

            // A small margin: thirty frames of 1/60 s add up to a hair under 0.5 in floats.
            if (secondsInWindow < WINDOW_SECONDS - 0.0001f)
            {
                return false;
            }

            FramesPerSecond = framesInWindow / secondsInWindow;
            FrameMilliseconds = secondsInWindow / framesInWindow * 1000f;
            framesInWindow = 0;
            secondsInWindow = 0f;
            return true;
        }
    }
}
