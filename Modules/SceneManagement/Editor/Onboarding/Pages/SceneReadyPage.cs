using System.Collections.Generic;
using AbstractPixel.Core.Editor;
using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>
    /// Step 7: what setup will make, then "Set up" makes it. A failed run stays on this page and says why. A run again skips
    /// it, because the project is set up already.
    /// </summary>
    internal sealed class SceneReadyPage : SceneOnboardingPage
    {
        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        public override string NextText
        {
            get { return "Set up"; }
        }

        protected override string Heading
        {
            get { return "Ready"; }
        }

        protected override string Intro
        {
            get { return "This is what setup will make."; }
        }

        protected override string Topic
        {
            get { return SceneSystemDocTopics.SetupReady; }
        }

        protected override string Problem(SceneOnboardingContext _context)
        {
            return SceneSystemSetup.BlockingProblem(_context.Choices);
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            SceneSystemSetupChoices choices = _context.Choices;
            bool hasFade = SceneSystemSetup.LibraryFadeExists();
            VisualElement box = OnboardingBox.Create("Setup will make");
            foreach (string line in WillMakeLines(choices, hasFade))
            {
                box.Add(Check(line));
            }
            box.tooltip = string.Join("\n", SceneSystemSetup.WillCreate(choices, hasFade, AddressableScenes.IsInstalled));
            _body.Add(box);

            string migrationHint = SceneSystemSetup.MigrationHint(_context.MigrationPlan);
            if (!string.IsNullOrEmpty(migrationHint))
            {
                _body.Add(Note(migrationHint));
            }
            string blocking = string.IsNullOrEmpty(_context.SetupError) ? Problem(_context) : _context.SetupError;
            if (!string.IsNullOrEmpty(blocking))
            {
                HelpBox problem = new HelpBox(blocking, HelpBoxMessageType.Warning);
                problem.style.marginTop = 8;
                _body.Add(problem);
            }
        }

        public override bool Leave(VisualElement _root, SceneOnboardingContext _context)
        {
            SceneSystemSettings settings = SceneSystemSetup.Run(_context.Choices, out string error);
            if (settings == null)
            {
                _context.SetupError = error;
                Redraw();
                return false;
            }
            _context.SetupError = string.Empty;
            _context.Settings = settings;
            return true;
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, "Press Set up to make it all. Back changes an answer first.");
        }

        private static List<string> WillMakeLines(SceneSystemSetupChoices _choices, bool _hasFade)
        {
            List<string> lines = new List<string>();
            lines.Add("Settings in " + SceneSystemSetup.NormalizeFolder(_choices.Folder));
            lines.AddRange(SceneSystemSetup.SceneSetLines(_choices, _hasFade));
            lines.Add("New scenes go to " + SceneNewScenesPage.PlaceName(_choices));
            AddIfAny(lines, SceneSystemSetup.LaunchSceneLine(_choices));
            AddIfAny(lines, SceneSystemSetup.LoadingSceneLine(_choices));
            return lines;
        }

        private static void AddIfAny(List<string> _lines, string _line)
        {
            if (!string.IsNullOrEmpty(_line))
            {
                _lines.Add(_line);
            }
        }

        private static VisualElement Check(string _text)
        {
            VisualElement row = EditorUI.StatusRow(EditorUI.Green, _text, string.Empty);
            row.style.marginTop = 4;
            row.style.marginBottom = 4;
            return row;
        }
    }
}
