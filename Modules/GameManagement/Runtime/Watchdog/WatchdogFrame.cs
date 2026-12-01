namespace AbstractPixel.GameManagement
{
    /// <summary>Everything the watchdog rule needs for one frame. Plain values, no Unity types.</summary>
    public struct WatchdogFrame
    {
        /// <summary>Unscaled realtime in seconds.</summary>
        public float Now;

        /// <summary>True while an ease, an execution delay or a scene change is running. The rule stays silent then.</summary>
        public bool IsSettling;

        /// <summary>True when a state is on top.</summary>
        public bool HasTopState;
        /// <summary>The time scale the game has now.</summary>
        public float ObservedTimeScale;

        /// <summary>The time scale the stack wants, or null when it leaves time alone.</summary>
        public float? WantedTimeScale;

        /// <summary>What the cursor does and what the state wants.</summary>
        public WatchdogReading Cursor;
        /// <summary>What the HUD does and what the state wants.</summary>
        public WatchdogReading Hud;
        /// <summary>What the input maps do and what the state wants.</summary>
        public WatchdogReading Maps;
    }
}
