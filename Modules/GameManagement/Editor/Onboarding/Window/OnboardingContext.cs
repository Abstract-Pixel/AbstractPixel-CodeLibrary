using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>What every page of the setup window shares: the choices and what the run made. Public only because the public window names it.</summary>
    public class OnboardingContext : OnboardingContextBase
    {
        internal OnboardingChoices Choices;
        internal OnboardingResult Result;
        internal bool PlayExists;
        /// <summary>The folder the settings are in, or will be in.</summary>
        internal string Folder;
    }
}
