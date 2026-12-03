using System;
using System.Collections.Generic;

namespace AbstractPixel.Settings.Tests
{
    // A Setting that writes each step it sees into a shared list, so a test can check the order of a change.
    [Serializable]
    public sealed class StepRecordingToggleSetting : BoolSetting
    {
        [NonSerialized] public List<string> Steps;

        protected override void Apply()
        {
            Steps?.Add("apply");
        }
    }
}
