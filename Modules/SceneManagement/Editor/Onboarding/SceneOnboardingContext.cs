using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// What every page of the scene system setup window shares: the answers so far, the scene groups setup will move, and the
    /// settings asset once it exists. Public only because the public window names it.
    /// </summary>
    public class SceneOnboardingContext : OnboardingContextBase
    {
        internal readonly SceneSystemSetupChoices Choices = new SceneSystemSetupChoices();
        internal SceneGroupMigrationPlan MigrationPlan;

        /// <summary>The settings asset: found on a run again, made by the Ready step on a first run.</summary>
        internal SceneSystemSettings Settings;

        /// <summary>Why the last "Set up" press failed, shown on the Ready step. Empty when it worked or was not pressed.</summary>
        internal string SetupError = string.Empty;
    }
}
