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

        /// <summary>True for a window with a steps list on the left (ticks for finished steps) and a live preview of what the page changes.</summary>
        protected virtual bool UseStepsRail
        {
            get { return false; }
        }

        /// <summary>Opens the window as a utility window, at a size that fits a page, starting over from the project as it is now.</summary>
        protected static void ShowWindow<TWindow>(string _title) where TWindow : OnboardingWindowBase<TContext>
        {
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
            ShowPage();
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
            if (showingWelcome)
            {
                rail = null;
                rootVisualElement.Add(CreateWelcomeScreen());
                OnboardingAccent.Apply(rootVisualElement, CreateWindowAccent());
                return;
            }
            OnboardingPage<TContext> page = CurrentPage;
            context.CanContinue = true;
            VisualElement pageHost = UseStepsRail ? AddRailAndPageHost() : rootVisualElement;
            OnboardingPageLoader.Load(pageHost, PageFolder, page.Template, ModuleName, page.LargeHeader, CreatePillIcon(), CreatePillAccent());
            page.Wire(rootVisualElement, context);
            ShowStepNumberAboveTitle();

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
            VisualElement pageHost = new VisualElement();
            pageHost.style.flexGrow = 1;
            pageHost.style.flexShrink = 1;
            pageHost.style.minWidth = 0;
            rootVisualElement.Add(pageHost);
            return pageHost;
        }

        // The big page shows its step number next to the title, matching the steps list.
        private void ShowStepNumberAboveTitle()
        {
            Label title = rootVisualElement.Q<Label>("pageTitle") ?? rootVisualElement.Q<Label>(className: "ob-page-title");
            if (title == null || title.parent == null)
            {
                return;
            }
            // A title that sits in a header row gets the number above the whole row.
            VisualElement anchor = title.parent.ClassListContains("ob-header-row") ? title.parent : title;
            Label header = new Label(UseStepsRail ? steps.ListProgressText : steps.ProgressText);
            header.name = "stepHeader";
            header.AddToClassList("ob-step-header");
            anchor.parent.Insert(anchor.parent.IndexOf(anchor), header);
        }

        private void RefreshFooter()
        {
            if (rail != null)
            {
                rail.PreviewHost.Clear();
                CurrentPage.BuildPreview(rail.PreviewHost, context);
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
