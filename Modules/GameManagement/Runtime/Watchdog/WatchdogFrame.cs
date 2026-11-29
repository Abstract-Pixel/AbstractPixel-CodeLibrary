namespace AbstractPixel.GameManagement
{
    /// <summary>Everything the watchdog rule needs for one frame. Plain values, no Unity types.</summary>
    public struct WatchdogFrame
    {
        /// <summary>Unscaled realtime in seconds.</summary>
        public float Now;

        /// <summary>True while an ease, an execution delay or a scene change is running. The rule stays silent then.</summary>
        public bool IsSettling;

        public bool HasTopState;
        public float ObservedTimeScale;

        /// <summary>The time scale the stack wants, or null when it leaves time alone.</summary>
        public float? WantedTimeScale;

        public WatchdogReading Cursor;
        public WatchdogReading Hud;
        public WatchdogReading Maps;
    }
}
