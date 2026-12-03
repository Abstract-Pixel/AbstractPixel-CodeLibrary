namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>What every page of an onboarding window shares. A module derives from it to add its own choices.</summary>
    public class OnboardingContextBase
    {
        /// <summary>True when the module is already set up, so pages finished the first time are skipped.</summary>
        public bool RunAgain;

        /// <summary>A page sets this when something it shows makes Next unsafe, for example a folder outside Assets.</summary>
        public bool CanContinue = true;

        /// <summary>A page calls this after it changes CanContinue.</summary>
        public System.Action Changed;
    }
}
