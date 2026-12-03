using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>A page that reads and changes the module's choices, kept in <typeparamref name="TContext"/>.</summary>
    public abstract class OnboardingPage<TContext> : OnboardingPage where TContext : OnboardingContextBase
    {
        /// <summary>Connects the loaded page to the choices. Runs every time the page is shown.</summary>
        public virtual void Wire(VisualElement _root, TContext _context)
        {
        }

        /// <summary>Fills the live preview beside the steps list with what this step changes. Runs when the page shows and after every change.</summary>
        public virtual void BuildPreview(VisualElement _preview, TContext _context)
        {
        }

        /// <summary>Runs when Next is pressed. Return false to stay on the page (the page says why).</summary>
        public virtual bool Leave(VisualElement _root, TContext _context)
        {
            return true;
        }
    }
}
