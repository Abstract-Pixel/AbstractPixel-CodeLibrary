namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>What the game would see after every effect the sink received: the last value sent for each effect. A field never sent stays null.</summary>
    /// <remarks>This is the test's own model, so it does not trust the machine's own record of what it applied.</remarks>
    public class EffectWorld
    {
        private int appliedCountSeen;

        public float? TimeScale { get; private set; }
        public GameCursorMode? Cursor { get; private set; }
        public bool? HudVisible { get; private set; }

        /// <summary>Takes in every set of effects the sink received since the last call.</summary>
        public void Update(RecordingEffectSink _sink)
        {
            while (appliedCountSeen < _sink.Applied.Count)
            {
                GameEffects effects = _sink.Applied[appliedCountSeen];
                appliedCountSeen++;
                TimeScale = effects.TimeScale ?? TimeScale;
                Cursor = effects.Cursor ?? Cursor;
                HudVisible = effects.HudVisible ?? HudVisible;
            }
        }
    }
}
