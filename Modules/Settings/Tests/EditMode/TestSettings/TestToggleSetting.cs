using System;

namespace AbstractPixel.Settings.Tests
{
    // A Setting that only stores its value, with a hook counter so tests can see when Apply runs.
    [Serializable]
    public sealed class TestToggleSetting : BoolSetting
    {
        public int ApplyCount { get; private set; }

        protected override void Apply()
        {
            ApplyCount++;
        }
    }
}
