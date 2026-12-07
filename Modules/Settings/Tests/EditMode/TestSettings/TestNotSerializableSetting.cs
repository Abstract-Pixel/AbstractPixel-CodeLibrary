namespace AbstractPixel.Settings.Tests
{
    /// <summary>A game's own Setting written without [System.Serializable] (stranger round 2), which Unity cannot store.</summary>
    public sealed class TestNotSerializableSetting : BoolSetting
    {
        protected override void Apply()
        {
        }
    }
}
