using System;
using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// Work another module adds to the end of a setup run, without the setup knowing that module. Each step returns one
    /// plain line for the last page, or null when it changed nothing.
    /// </summary>
    public static class OnboardingFinishSteps
    {
        private static readonly List<Func<string>> steps = new List<Func<string>>();

        public static void Add(Func<string> _step)
        {
            if (!steps.Contains(_step))
            {
                steps.Add(_step);
            }
        }

        /// <summary>Runs every step and gives the lines of those that changed something.</summary>
        public static List<string> RunAll()
        {
            List<string> lines = new List<string>();
            foreach (Func<string> step in steps)
            {
                string line = step();
                if (!string.IsNullOrEmpty(line))
                {
                    lines.Add(line);
                }
            }
            return lines;
        }
    }
}
