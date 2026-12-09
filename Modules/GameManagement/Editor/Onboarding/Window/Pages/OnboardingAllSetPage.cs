using AbstractPixel.Core.Editor;
using System.Collections.Generic;
using UnityEngine.UIElements;
using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>"All set": one amber card for each menu still to be finished by hand, or one plain card when nothing is left.
    /// Also says what was renamed or skipped, since that is only known now.</summary>
    internal class OnboardingAllSetPage : OnboardingPage<OnboardingContext>
    {
        public override string Template
        {
            get { return "OnboardingAllSet"; }
        }

        public override string Title
        {
            get { return "All set"; }
        }

        public override string NextText
        {
            get { return "Finish"; }
        }

        // The menus are made; going back would only offer to make them again.
        public override bool BackAllowed
        {
            get { return false; }
        }

        public override void Wire(VisualElement _root, OnboardingContext _context)
        {
            VisualElement container = _root.Q<VisualElement>("allSetContainer");
            OnboardingResult result = _context.Result;
            container.Add(OnboardingTick.Create(string.Empty));
            if (result == null)
            {
                // A script reload gave the window back without what the run made. It is made, so say that and stop.
                container.Add(PlainCard("Game Management is set up. Open this setup again from the Tools menu to see what it made."));
                return;
            }
            if (result.ToDo.Count == 0)
            {
                bool madeMenus = _context.Choices.NewMenus().Count > 0;
                container.Add(PlainCard(madeMenus ? "Every menu you picked is copied from the library, so no menu needs work." : "No menu was picked, so only the Play state was made."));
            }
            foreach (OnboardingToDo item in result.ToDo)
            {
                container.Add(ToDoCard(item));
            }
            container.Add(StillYoursCard());
            if (_context.Choices.InputSource != InputSourceKind.None)
            {
                container.Add(PlainCard(OnboardingPlan.InputNote));
            }
            container.Add(PlainCard(OnboardingPlan.RankNote));
            string tmpWarning = OnboardingPlan.TextMeshProWarning(TextMeshProEssentials.AreMissing());
            if (tmpWarning != null && _context.Choices.NewMenus().Count > 0)
            {
                container.Add(TextMeshProWarningCard(tmpWarning));
            }
            foreach (string note in result.Renamed)
            {
                container.Add(OnboardingWarningRow.Create(note));
            }
            foreach (string note in result.Skipped)
            {
                container.Add(OnboardingWarningRow.Create(note));
            }
            AddPauseButton(container, _context);
        }

        // Only when Setup made a Pause state that has no key and the asset has no Pause action. Clicking adds the action, then fills the state.
        private static void AddPauseButton(VisualElement _container, OnboardingContext _context)
        {
            GameManagementSettings settings = _context.Result.Settings;
            StateSO pause = settings != null ? OnboardingStateMaker.FindListed(settings.Catalog, OnboardingMenuInfo.PauseStateName) : null;
            if (pause == null || pause.ToggleActions.Count > 0)
            {
                return;
            }
            _container.Add(OnboardingPauseButton.Create(OnboardingPauseAction.AssetOf(_context.Choices), _added => OnboardingPauseAction.FillToggle(pause, _added)));
        }

        private static VisualElement PlainCard(string _text)
        {
            VisualElement card = new VisualElement();
            card.AddToClassList("gm-card");
            card.AddToClassList("gm-card-flat");
            Label text = new Label(_text);
            text.AddToClassList("gm-note-text");
            card.Add(text);
            return card;
        }

        private static VisualElement StillYoursCard()
        {
            VisualElement card = new VisualElement();
            card.AddToClassList("gm-card");
            card.AddToClassList("gm-card-flat");
            Label heading = new Label("Still yours to do");
            heading.AddToClassList("gm-all-set-name");
            card.Add(heading);
            Label sub = new Label("No setup window can do these.");
            sub.AddToClassList("gm-note-text");
            card.Add(sub);
            AddSteps(card, OnboardingPlan.StillYoursSteps());
            return card;
        }

        // One numbered block per step: the number, the name in bold, then one short line.
        private static void AddSteps(VisualElement _parent, List<OnboardingStep> _steps)
        {
            for (int i = 0; i < _steps.Count; i++)
            {
                VisualElement block = new VisualElement();
                block.AddToClassList("gm-hand-step");
                Label number = new Label((i + 1) + ".");
                number.AddToClassList("gm-ready-index");
                block.Add(number);
                VisualElement words = new VisualElement();
                words.AddToClassList("gm-hand-step-words");
                Label name = new Label(_steps[i].Name);
                name.AddToClassList("gm-hand-step-name");
                words.Add(name);
                Label text = new Label(_steps[i].Text);
                text.AddToClassList("gm-note-text");
                words.Add(text);
                block.Add(words);
                _parent.Add(block);
            }
        }

        private static VisualElement TextMeshProWarningCard(string _heading)
        {
            VisualElement body;
            VisualElement row = OnboardingWarningRow.Create(out body);
            Label heading = new Label(_heading);
            heading.AddToClassList("gm-hand-step-name");
            body.Add(heading);
            AddSteps(body, OnboardingPlan.TextMeshProSteps());
            return row;
        }

        private static VisualElement ToDoCard(OnboardingToDo _item)
        {
            VisualElement card = new VisualElement();
            card.AddToClassList("gm-card");
            card.AddToClassList("gm-all-set-card");

            VisualElement tagRow = new VisualElement();
            tagRow.AddToClassList("gm-all-set-tag-row");
            VisualElement dot = new VisualElement();
            dot.AddToClassList("gm-all-set-tag-dot");
            tagRow.Add(dot);
            Label tag = new Label("TO DO");
            tag.AddToClassList("gm-all-set-tag");
            tagRow.Add(tag);
            card.Add(tagRow);

            Label name = new Label(_item.MenuName);
            name.AddToClassList("gm-all-set-name");
            name.style.whiteSpace = WhiteSpace.Normal;
            card.Add(name);
            Label text = new Label(_item.Text);
            text.AddToClassList("gm-note-text");
            card.Add(text);

            Button learnMore = GameManagementHelp.LearnMore(GameManagementDocTopics.OnboardingAllSet);
            learnMore.AddToClassList("gm-inline-link");
            card.Add(learnMore);
            return card;
        }
    }
}
