using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// The text of an optional welcome screen shown before step 1: the logo, the module pill, one line that says what the setup
    /// gives the developer, and a Start button. A module returns one from CreateWelcome to turn the screen on.
    /// </summary>
    public sealed class OnboardingWelcome
    {
        public OnboardingWelcome(string _line)
        {
            Line = _line;
        }

        /// <summary>One line: what the developer gets from this setup.</summary>
        public string Line { get; private set; }
    }
}
