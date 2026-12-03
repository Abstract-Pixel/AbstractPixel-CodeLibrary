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
        private OnboardingSteps steps;
        private TContext context;
        private OnboardingStepsRail rail;

        /// <summary>The name in the pill under the logo, for example "Game Management".</summary>
        protected abstract string ModuleName { get; }

        /// <summary>The folder that holds the page templates, ending in '/'.</summary>
        protected abstract string PageFolder { get; }

        /// <summary>The choices as the project is now. Set RunAgain when the module is already set up.</summary>
        protected abstract TContext CreateContext();

        /// <summary>Every page in order, including those a run again skips.</summary>
        protected abstract List<OnboardingPage<TContext>> CreatePages();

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
            if (position.width < 440 || position.height < 460)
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
            ShowPage();
        }

        private OnboardingPage<TContext> CurrentPage
        {
            get { return (OnboardingPage<TContext>)steps.Current; }
        }

        private void ShowPage()
        {
            rootVisualElement.Clear();
            OnboardingPage<TContext> page = CurrentPage;
            context.CanContinue = true;
            VisualElement pageHost = rootVisualElement;
            if (UseStepsRail)
            {
                rail = new OnboardingStepsRail(steps);
                rootVisualElement.style.flexDirection = FlexDirection.Row;
                rootVisualElement.Add(rail);
                pageHost = new VisualElement();
                pageHost.style.flexGrow = 1;
                pageHost.style.flexShrink = 1;
                pageHost.style.minWidth = 0;
                rootVisualElement.Add(pageHost);
            }
            OnboardingPageLoader.Load(pageHost, PageFolder, page.Template, ModuleName, page.LargeHeader);
            page.Wire(rootVisualElement, context);

            Label step = rootVisualElement.Q<Label>("stepLabel");
            if (step != null)
            {
                step.text = steps.ProgressText;
            }
            Button back = rootVisualElement.Q<Button>("backButton");
            Button next = rootVisualElement.Q<Button>("nextButton");
            next.text = page.NextText;
            back.clicked += GoBack;
            next.clicked += GoNext;
            RefreshFooter();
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
