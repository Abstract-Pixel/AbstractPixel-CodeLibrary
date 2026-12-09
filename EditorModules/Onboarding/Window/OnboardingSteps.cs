using System.Collections.Generic;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// Which page is showing and where Back and Next go. A run again leaves out the pages finished the first time; they
    /// stay in <see cref="All"/>, ticked and locked, for a steps list that shows every step.
    /// </summary>
    public class OnboardingSteps
    {
        private readonly List<OnboardingPage> all;
        private readonly List<OnboardingPage> shown;
        private readonly bool runAgain;
        private int currentIndex;

        public OnboardingSteps(List<OnboardingPage> _pages, bool _runAgain)
        {
            all = _pages;
            runAgain = _runAgain;
            shown = new List<OnboardingPage>();
            foreach (OnboardingPage page in _pages)
            {
                if (!IsLocked(page))
                {
                    shown.Add(page);
                }
            }
        }

        /// <summary>Every page, including those a run again skips.</summary>
        public IReadOnlyList<OnboardingPage> All
        {
            get { return all; }
        }

        /// <summary>How many pages this run shows.</summary>
        public int Count
        {
            get { return shown.Count; }
        }

        public OnboardingPage Current
        {
            get { return shown[currentIndex]; }
        }

        public bool IsLast
        {
            get { return currentIndex == shown.Count - 1; }
        }

        public string ProgressText
        {
            get { return "Step " + (currentIndex + 1) + " of " + shown.Count; }
        }

        /// <summary>"Step N of M" counted over every page, as a steps list shows them.</summary>
        public string ListProgressText
        {
            get { return "Step " + (all.IndexOf(Current) + 1) + " of " + all.Count; }
        }

        /// <summary>The current step's place in the steps list, from 1.</summary>
        public int ListNumber
        {
            get { return all.IndexOf(Current) + 1; }
        }

        /// <summary>The current step's place among the steps shown in this run, from 1.</summary>
        public int ShownNumber
        {
            get { return currentIndex + 1; }
        }

        public bool CanGoBack
        {
            get { return currentIndex > 0 && Current.BackAllowed; }
        }

        /// <summary>Moves to the next page. False on the last page: the run is finished.</summary>
        public bool GoNext()
        {
            if (IsLast)
            {
                return false;
            }
            currentIndex++;
            return true;
        }

        /// <summary>The current page's place in <see cref="All"/>, from 0.</summary>
        public int CurrentAllIndex
        {
            get { return all.IndexOf(Current); }
        }

        /// <summary>
        /// Shows the page at this place in <see cref="All"/>. A page this run skips, or a place out of range, goes to the nearest
        /// page that is shown.
        /// </summary>
        public void JumpTo(int _allIndex)
        {
            int wanted = System.Math.Max(0, System.Math.Min(_allIndex, all.Count - 1));
            for (int index = wanted; index < all.Count; index++)
            {
                int shownIndex = shown.IndexOf(all[index]);
                if (shownIndex >= 0)
                {
                    currentIndex = shownIndex;
                    return;
                }
            }
            currentIndex = shown.Count - 1;
        }

        public bool GoBack()
        {
            if (!CanGoBack)
            {
                return false;
            }
            currentIndex--;
            return true;
        }

        /// <summary>A page finished in an earlier run: shown ticked, and it cannot be opened again.</summary>
        public bool IsLocked(OnboardingPage _page)
        {
            return runAgain && !_page.ShownOnRunAgain;
        }

        /// <summary>A page that is finished: locked from an earlier run, or behind the current page.</summary>
        public bool IsTicked(OnboardingPage _page)
        {
            int index = shown.IndexOf(_page);
            return IsLocked(_page) || (index >= 0 && index < currentIndex);
        }
    }
}
