namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// One step of an onboarding window: its UXML template and how the footer behaves on it. Pages for a module derive from
    /// <see cref="OnboardingPage{TContext}"/>, which adds the code that connects the page to the module's choices.
    /// </summary>
    public abstract class OnboardingPage
    {
        /// <summary>The page's UXML file name, without the extension, inside the window's page folder.</summary>
        public abstract string Template { get; }

        /// <summary>The name in the steps list on the left, for a window that shows one. Defaults to the template name.</summary>
        public virtual string Title
        {
            get { return Template; }
        }

        public virtual string NextText
        {
            get { return "Next"; }
        }

        public virtual bool BackAllowed
        {
            get { return true; }
        }

        /// <summary>False for a step a run again skips because it was finished the first time (it shows ticked and locked).</summary>
        public virtual bool ShownOnRunAgain
        {
            get { return true; }
        }

        /// <summary>True for a page that shows the module pill at its large size, such as a welcome page.</summary>
        public virtual bool LargeHeader
        {
            get { return false; }
        }
    }
}
