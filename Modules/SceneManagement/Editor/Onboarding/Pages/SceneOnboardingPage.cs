using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// Template Method: every scene system setup page shares one UXML shell (logo, pill, header, footer). A page gives its
    /// title, its one-line intro, the new words it explains, its "Learn more" topic, its body and what it changes for the
    /// preview. A page whose answer can't work yet returns why from <see cref="Problem"/>; Next stays off until it is empty.
    /// </summary>
    internal abstract class SceneOnboardingPage : OnboardingPage<SceneOnboardingContext>
    {
        private VisualElement shownRoot;
        private SceneOnboardingContext shownContext;

        protected abstract string Heading { get; }

        protected abstract string Intro { get; }

        protected abstract void BuildBody(VisualElement _body, SceneOnboardingContext _context);

        /// <summary>The guide section the page's "Learn more" opens, or null for none.</summary>
        protected abstract string Topic { get; }

        /// <summary>The words this step brings in, explained in the Terminology block. Later steps show them as tooltips.</summary>
        protected virtual string[] NewWords
        {
            get { return new string[0]; }
        }

        /// <summary>Why Next can't go on yet, said in the Next button's tooltip. Empty when the answer works.</summary>
        protected virtual string Problem(SceneOnboardingContext _context)
        {
            return string.Empty;
        }

        /// <summary>The Next button's words for the current answer, for example "Skip" when an optional step is left empty.</summary>
        protected virtual string NextTextFor(SceneOnboardingContext _context)
        {
            return "Next";
        }

        public override string Template
        {
            get { return "SceneOnboardingPage"; }
        }

        public override string Title
        {
            get { return Heading; }
        }

        public override string NextText
        {
            get { return shownContext == null ? "Next" : NextTextFor(shownContext); }
        }

        public override void Wire(VisualElement _root, SceneOnboardingContext _context)
        {
            shownRoot = _root;
            shownContext = _context;
            _root.Q<Label>("pageTitle").text = Heading;
            _root.Q<Label>("pageLine").text = Intro;
            FillBody();
        }

        /// <summary>Builds the body again after an answer changes what the page shows, such as a picked choice card.</summary>
        protected void Redraw()
        {
            FillBody();
            shownContext.Changed?.Invoke();
        }

        /// <summary>Call after an answer changes: Next, its words and the preview follow it.</summary>
        protected void AnswerChanged()
        {
            CheckAnswer();
            shownContext.Changed?.Invoke();
        }

        // The window reads CanContinue right after Wire and turns Next on or off from it.
        private void CheckAnswer()
        {
            string problem = Problem(shownContext);
            shownContext.CanContinue = string.IsNullOrEmpty(problem);
            Button next = shownRoot.Q<Button>("nextButton");
            if (next != null)
            {
                next.text = NextText;
                next.tooltip = problem;
            }
        }

        private void FillBody()
        {
            VisualElement body = shownRoot.Q<VisualElement>("pageBody");
            body.Clear();
            if (NewWords.Length > 0)
            {
                body.Add(SceneSystemUI.Terminology(NewWords));
            }
            string topic = Topic;
            if (topic != null)
            {
                Button learnMore = SceneSystemHelp.LearnMore(topic);
                learnMore.style.marginBottom = 8;
                body.Add(learnMore);
            }
            BuildBody(body, shownContext);
            CheckAnswer();
        }

        /// <summary>A choice card whose selected border and dot use the scene system's colour.</summary>
        protected static VisualElement Choice(string _title, string _line, bool _selected, bool _enabled, string _tooltip, System.Action _clicked)
        {
            return EditorUI.ChoiceCard(_title, _line, _selected, _enabled, _tooltip, _clicked, SceneSystemBranding.Accent);
        }

        /// <summary>A must-read hint in the shared note box.</summary>
        protected static VisualElement Note(string _text)
        {
            return OnboardingNote.Create(_text);
        }
    }
}
