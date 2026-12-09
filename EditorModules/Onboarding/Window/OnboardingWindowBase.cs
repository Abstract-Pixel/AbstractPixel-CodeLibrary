using AbstractPixel.Core.Editor.UI;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// Template Method: the onboarding window shell. It shows one page at a time with "Step N of M", Back and Next, skips the
    /// pages a run again does not need, and closes after the last page. A module gives its name, page folder, choices and
    /// pages. Each page's UXML holds the footer: a "backButton", a "stepLabel" and a "nextButton".
    /// </summary>
    public abstract class OnboardingWindowBase<TContext> : EditorWindow where TContext : OnboardingContextBase
    {
        // Top of the step circle on a page with the large header (the small header is set in OnboardingShared.uss).
        private const float LARGE_HEADER_CIRCLE_TOP = 55f;
        private const string SHARED_STYLE_PATH = "Packages/com.abstractpixel.library/EditorModules/Onboarding/Window/OnboardingShared.uss";

        private OnboardingSteps steps;
        private TContext context;
        private OnboardingStepsRail rail;
        private bool showingWelcome;

        /// <summary>The name in the pill under the logo, for example "Game Management".</summary>
        protected abstract string ModuleName { get; }

        /// <summary>The folder that holds the page templates, ending in '/'.</summary>
        protected abstract string PageFolder { get; }

        /// <summary>The choices as the project is now. Set RunAgain when the module is already set up.</summary>
        protected abstract TContext CreateContext();

        /// <summary>Every page in order, including those a run again skips.</summary>
        protected abstract List<OnboardingPage<TContext>> CreatePages();

        /// <summary>A welcome screen shown before step 1. The default is none, so a window only gets one when its module asks.</summary>
        protected virtual OnboardingWelcome CreateWelcome()
        {
            return null;
        }

        /// <summary>
        /// The module's "open by itself" switch. When a module gives one, its welcome screen shows the "Do not show again" tick,
        /// so the choice sits on the first screen and not in the middle of a step. The default is none.
        /// </summary>
        protected virtual OnboardingOpenOnce CreateOpenOnce()
        {
            return null;
        }

        /// <summary>The small icon in the module pill. The default is the shared gear.</summary>
        protected virtual VisualElement CreatePillIcon()
        {
            return null;
        }

        /// <summary>The colour of the module pill. The default is the shared blue.</summary>
        protected virtual Color? CreatePillAccent()
        {
            return null;
        }

        /// <summary>
        /// The colour for the page title, the step count, the current step marker and the main button. The default is
        /// none, so a window keeps the shared look unless its module asks.
        /// </summary>
        protected virtual Color? CreateWindowAccent()
        {
            return null;
        }

        /// <summary>
        /// The module's own choices as text, kept through a script reload. The default keeps none. Write only what a page needs
        /// again after a reload; what the project itself holds (files, settings) is read from the project.
        /// </summary>
        protected virtual string SaveChoices(TContext _context)
        {
            return string.Empty;
        }

        /// <summary>Puts back what <see cref="SaveChoices"/> wrote, after a script reload.</summary>
        protected virtual void RestoreChoices(TContext _context, string _choices)
        {
        }

        /// <summary>
        /// The setups this one is chained with, in order, for example this setup, then the Save System, then Game Management.
        /// The steps list shows them above the steps, joined by arrows, with a tick on each finished one. The default is no chain.
        /// </summary>
        protected virtual List<OnboardingChainLink> CreateChain(TContext _context)
        {
            return null;
        }

        /// <summary>True for a window with a steps list on the left (ticks for finished steps) and a live preview of what the page changes.</summary>
        protected virtual bool UseStepsRail
        {
            get { return false; }
        }

        /// <summary>Opens the window as a utility window, at a size that fits a page, starting over from the project as it is now.</summary>
        protected static void ShowWindow<TWindow>(string _title) where TWindow : OnboardingWindowBase<TContext>
        {
            // Opening from the menu starts over; only a script reload resumes (see OnboardingResumeState).
            OnboardingResumeState.Clear(typeof(TWindow).FullName);
            TWindow window = GetWindow<TWindow>(true, _title, true);
            window.minSize = new Vector2(window.UseStepsRail ? 460 : 300, 360);
            Rect position = window.position;
            if (window.UseStepsRail)
            {
                // A window with a steps list opens at a sensible size, never full screen.
                bool badSize = position.width < 700 || position.width > 950 || position.height < 520 || position.height > 760;
                if (badSize)
                {
                    window.position = new Rect(position.x, position.y, 820, 640);
                }
            }
            else if (position.width < 440 || position.height < 460)
            {
                window.position = new Rect(position.x, position.y, 620, 640);
            }
            window.Restart();
            window.Show();
        }

        private void CreateGUI()
        {
            Restart();
        }

        // Built again on every open, so a window left open from before shows the right pages for the project as it is now.
        internal void Restart()
        {
            context = CreateContext();
            context.Changed = RefreshFooter;
            List<OnboardingPage> pages = new List<OnboardingPage>(CreatePages());
            steps = new OnboardingSteps(pages, context.RunAgain);
            showingWelcome = CreateWelcome() != null;
            ResumeAfterReload();
            ShowPage();
        }

        // A script reload rebuilds the window; the saved place and choices put it back where it was.
        private void ResumeAfterReload()
        {
            OnboardingResumeState saved = OnboardingResumeState.Load(GetType().FullName);
            if (saved == null)
            {
                return;
            }
            steps.JumpTo(saved.PageIndex);
            showingWelcome = saved.ShowingWelcome;
            RestoreChoices(context, saved.Choices);
        }

        private void RememberPlace()
        {
            OnboardingResumeState state = new OnboardingResumeState();
            state.PageIndex = steps.CurrentAllIndex;
            state.ShowingWelcome = showingWelcome;
            state.Choices = SaveChoices(context);
            OnboardingResumeState.Save(GetType().FullName, state);
        }

        private void OnDestroy()
        {
            // Closed by the developer or finished: nothing to resume. A script reload does not call this.
            OnboardingResumeState.Clear(GetType().FullName);
        }

        private OnboardingPage<TContext> CurrentPage
        {
            get { return (OnboardingPage<TContext>)steps.Current; }
        }

        private void ShowPage()
        {
            rootVisualElement.Clear();
            rootVisualElement.style.flexDirection = FlexDirection.Column;
            rootVisualElement.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>(SHARED_STYLE_PATH));
            RememberPlace();
            if (showingWelcome)
            {
                rail = null;
                rootVisualElement.Add(CreateWelcomeScreen());
                OnboardingAccent.Apply(rootVisualElement, CreateWindowAccent());
                return;
            }
            OnboardingPage<TContext> page = CurrentPage;
            context.CanContinue = true;
            context.OnLastPage = steps.IsLast;
            VisualElement pageHost = UseStepsRail ? AddRailAndPageHost() : rootVisualElement;
            OnboardingPageLoader.Load(pageHost, PageFolder, page.Template, ModuleName, page.LargeHeader, CreatePillIcon(), CreatePillAccent());
            page.Wire(rootVisualElement, context);
            pageHost.Add(StepCircle(page.LargeHeader));

            Label step = rootVisualElement.Q<Label>("stepLabel");
            if (step != null)
            {
                // With a steps list the count matches the list, which also counts the steps a run again skips.
                step.text = UseStepsRail ? steps.ListProgressText : steps.ProgressText;
            }
            Button back = rootVisualElement.Q<Button>("backButton");
            Button next = rootVisualElement.Q<Button>("nextButton");
            next.text = page.NextText;
            back.clicked += GoBack;
            next.clicked += GoNext;
            OnboardingAccent.Apply(rootVisualElement, CreateWindowAccent());
            RefreshFooter();
        }

        private VisualElement CreateWelcomeScreen()
        {
            VisualElement pill = SystemPill.Create(ModuleName, true, CreatePillIcon(), CreatePillAccent());
            VisualElement screen = OnboardingWelcomeScreen.Build(CreateWelcome(), pill, StartSteps);
            OnboardingOpenOnce openOnce = CreateOpenOnce();
            if (openOnce != null)
            {
                screen.Add(OnboardingWelcomeScreen.DoNotShowAgain(openOnce, ModuleName));
            }
            return screen;
        }

        // The steps list sits on the left and the page fills the rest.
        private VisualElement AddRailAndPageHost()
        {
            rail = new OnboardingStepsRail(steps, CreateWindowAccent());
            rootVisualElement.style.flexDirection = FlexDirection.Row;
            rootVisualElement.Add(rail);
            rootVisualElement.Add(rail.CreateResizeHandle());
            ShowChainInRail();
            VisualElement pageHost = new VisualElement();
            pageHost.style.flexGrow = 1;
            pageHost.style.flexShrink = 1;
            pageHost.style.minWidth = 0;
            rootVisualElement.Add(pageHost);
            return pageHost;
        }

        // The step number as a circle in the window's accent, top left above the separator, like the steps list's marker.
        // The footer already says "Step N of M" in words, so the page shows only the number.
        private VisualElement StepCircle(bool _largeHeader)
        {
            int number = UseStepsRail ? steps.ListNumber : steps.ShownNumber;
            Label circle = new Label(number.ToString());
            circle.name = "stepCircle";
            circle.AddToClassList("ob-step-circle");
            if (_largeHeader)
            {
                // The big logo and pill make the header taller, so the circle moves down to stay centred on it.
                circle.style.top = LARGE_HEADER_CIRCLE_TOP;
            }
            circle.tooltip = UseStepsRail ? steps.ListProgressText : steps.ProgressText;
            Color? accent = CreateWindowAccent();
            if (accent.HasValue)
            {
                circle.style.backgroundColor = accent.Value;
            }
            return circle;
        }

        private void ShowChainInRail()
        {
            List<OnboardingChainLink> chain = CreateChain(context);
            if (chain != null && chain.Count > 0)
            {
                rail.ShowChain(chain, CreateWindowAccent());
            }
        }

        private void RefreshFooter()
        {
            RememberPlace();
            if (rail != null)
            {
                rail.PreviewHost.Clear();
                CurrentPage.BuildPreview(rail.PreviewHost, context);
                ShowChainInRail();
            }
            Button back = rootVisualElement.Q<Button>("backButton");
            Button next = rootVisualElement.Q<Button>("nextButton");
            if (back == null || next == null)
            {
                return;
            }
            back.SetEnabled(steps.CanGoBack);
            next.SetEnabled(context.CanContinue);
        }

        private void StartSteps()
        {
            showingWelcome = false;
            ShowPage();
        }

        internal void GoBack()
        {
            if (steps.GoBack())
            {
                ShowPage();
            }
        }

        internal void GoNext()
        {
            if (!CurrentPage.Leave(rootVisualElement, context))
            {
                return;
            }
            if (steps.GoNext())
            {
                ShowPage();
                return;
            }
            Close();
        }
    }
}
