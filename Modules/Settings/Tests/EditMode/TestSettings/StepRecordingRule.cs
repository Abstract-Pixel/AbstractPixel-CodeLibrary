using System.Collections.Generic;

namespace AbstractPixel.Settings.Tests
{
    // A Dependency Rule that always allows its Setting and writes "rules" each time it is checked.
    public sealed class StepRecordingRule : ISettingDependencyRule
    {
        readonly List<string> steps;

        public StepRecordingRule(List<string> steps)
        {
            this.steps = steps;
        }

        public bool Evaluate()
        {
            steps.Add("rules");
            return true;
        }
    }
}
