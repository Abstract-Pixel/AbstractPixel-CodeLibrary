using System.Collections.Generic;
using System.Linq;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>The words of the Ready and All set pages, worked out from the choices alone so they can be tested.</summary>
    public static class OnboardingPlan
    {
        /// <summary>Names of the states this run makes, in the order of the list: Play first when it is new, then the menus.</summary>
        public static List<string> NewStateNames(OnboardingChoices _choices, bool _playExists)
        {
            List<string> names = new List<string>();
            if (!_playExists)
            {
                names.Add(OnboardingMenuInfo.PlayStateName);
            }
            foreach (OnboardingMenuChoice menu in _choices.NewMenus())
            {
                names.Add(OnboardingMenuInfo.StateName(menu.Kind));
            }
            if (_choices.MakesSettingsMenu)
            {
                names.Add(OnboardingMenuInfo.SettingsStateName);
            }
            return names;
        }

        /// <summary>The numbered points of the Ready page.</summary>
        public static List<string> ReadyLines(OnboardingChoices _choices, bool _playExists)
        {
            List<string> lines = new List<string>();
            lines.Add(SettingsLine(_choices));
            lines.Add(StatesLine(_choices, _playExists));
            lines.AddRange(MenuLines(_choices));
            return lines;
        }

        /// <summary>Where the settings asset goes, or that the run adds to the one already there.</summary>
        public static string SettingsLine(OnboardingChoices _choices)
        {
            return _choices.SettingsExist ? "Adds to the settings you already have" : "Settings asset in " + OnboardingChoices.CleanFolder(_choices.SettingsFolder);
        }

        /// <summary>How many states this run adds to the state list, and which.</summary>
        public static string StatesLine(OnboardingChoices _choices, bool _playExists)
        {
            List<string> states = NewStateNames(_choices, _playExists);
            return states.Count + " new " + (states.Count == 1 ? "state" : "states") + " in the state list: " + (states.Count == 0 ? "none" : string.Join(", ", states));
        }

        /// <summary>What happens to each menu: copied from the library, the Settings screen, and the menus the developer makes alone.</summary>
        public static List<string> MenuLines(OnboardingChoices _choices)
        {
            List<string> lines = new List<string>();
            List<string> copied = _choices.NewMenus().FindAll(_menu => !_menu.UseOwnMenu).Select(_menu => OnboardingMenuInfo.DisplayName(_menu.Kind)).ToList();
            if (copied.Count > 0)
            {
                lines.Add(JoinWithAnd(copied) + (copied.Count == 1 ? " menu" : " menus") + ", copied from the library");
            }
            if (_choices.MakesSettingsMenu)
            {
                List<string> parents = _choices.SettingsParents().Select(_menu => OnboardingMenuInfo.DisplayName(_menu.Kind)).ToList();
                string opening = "opening over " + JoinWithAnd(parents);
                lines.Add(_choices.UseOwnSettingsMenu ? "Settings menu: " + OwnLine(_choices.OwnSettingsPrefab != null) + ". It opens over " + JoinWithAnd(parents) : SettingsCopyLine(_choices, opening));
            }
            else if (_choices.SettingsStateExists && _choices.SettingsParents().Count > 0)
            {
                List<string> parents = _choices.SettingsParents().Select(_menu => OnboardingMenuInfo.DisplayName(_menu.Kind)).ToList();
                lines.Add("Your Settings state also opens over " + JoinWithAnd(parents));
            }
            foreach (OnboardingMenuChoice menu in _choices.NewMenus().FindAll(_menu => _menu.UseOwnMenu))
            {
                lines.Add(OnboardingMenuInfo.DisplayName(menu.Kind) + ": " + OwnLine(menu.OwnPrefab != null));
            }
            return lines;
        }

        /// <summary>What the chosen input source means for the new states, in one line.</summary>
        public static string InputLine(OnboardingChoices _choices)
        {
            switch (_choices.InputSource)
            {
                case InputSourceKind.ProjectWideActions:
                    return "The new states switch the project-wide input actions on and off.";
                case InputSourceKind.ChosenAsset:
                    return _choices.InputActions != null
                        ? "The new states switch the actions in " + _choices.InputActions.name + " on and off."
                        : "Pick an Input Actions asset: the new states need one.";
                default:
                    return "The new states leave input alone.";
            }
        }

        // Says what this run does with the Settings menu and what the Settings module's Create Settings will still do.
        private static string SettingsCopyLine(OnboardingChoices _choices, string _opening)
        {
            if (!string.IsNullOrEmpty(_choices.ExistingSettingsMenuPath))
            {
                return "Settings menu: your existing one (" + _choices.ExistingSettingsMenuPath + "), " + _opening + ". Nothing new is copied";
            }
            if (_choices.SettingsModuleFound)
            {
                return "Settings menu, copied from the Settings module, " + _opening + ". Create Settings will find it and not copy it again";
            }
            return "Settings menu, copied from the library, " + _opening;
        }

        private static string OwnLine(bool _hasPrefab)
        {
            return _hasPrefab ? "your prefab gets a menu reactor on its root" : "only the state, you make the menu";
        }

        /// <summary>One entry for each menu that was set to "Use my own": what is left to do by hand.</summary>
        public static List<OnboardingToDo> ToDoItems(OnboardingChoices _choices)
        {
            List<OnboardingToDo> items = new List<OnboardingToDo>();
            foreach (OnboardingMenuChoice menu in _choices.NewMenus().FindAll(_menu => _menu.UseOwnMenu))
            {
                items.Add(ToDoFor(OnboardingMenuInfo.DisplayName(menu.Kind), menu.OwnPrefab != null));
            }
            if (_choices.MakesSettingsMenu && _choices.UseOwnSettingsMenu)
            {
                items.Add(ToDoFor(OnboardingMenuInfo.SettingsStateName, _choices.OwnSettingsPrefab != null));
            }
            return items;
        }

        /// <summary>What the order of the state catalog means, shown on the last page.</summary>
        public const string RankNote = "The catalog list is a rank. A state higher in the list outranks the ones below it, and a request for a lower state is refused while a higher one is active (Game Over, Game Win and Pause outrank Play). Drag states in the catalog to change the order.";

        /// <summary>What input the new states got, shown on the last page.</summary>
        public const string InputNote = "Every state Setup made uses the input asset you chose (Project default). Play switches Player on and UI off, the menus the reverse, Pause opens and closes with its Pause action and Back leaves it. A state can pick its own asset in its Input maps group.";

        /// <summary>The steps no setup window can do for the developer, shown on the last page whatever was picked.</summary>
        public static List<OnboardingStep> StillYoursSteps()
        {
            List<OnboardingStep> steps = new List<OnboardingStep>();
            steps.Add(new OnboardingStep("Pause key", "On your Pause state, add your Pause action to Toggle input actions."));
            steps.Add(new OnboardingStep("Menus", "Put each menu prefab in your scene, or in the scene that loads first."));
            steps.Add(new OnboardingStep("Scene Start Requester", "Add one to the scene and pick Play, so the game starts in a state."));
            return steps;
        }

        /// <summary>The heading of the missing-TextMesh-Pro warning, or null when the essentials are there.</summary>
        public static string TextMeshProWarning(bool _essentialsMissing)
        {
            return _essentialsMissing ? "TextMesh Pro is not set up, so the menu text will not show." : null;
        }

        /// <summary>The two things to do about missing TextMesh Pro essentials, in order.</summary>
        public static List<OnboardingStep> TextMeshProSteps()
        {
            List<OnboardingStep> steps = new List<OnboardingStep>();
            steps.Add(new OnboardingStep("Import the essentials", "Window > TextMeshPro > Import TMP Essential Resources."));
            steps.Add(new OnboardingStep("Reload the scene", "So the menu text picks them up."));
            return steps;
        }

        private static OnboardingToDo ToDoFor(string _name, bool _hasPrefab)
        {
            if (_hasPrefab)
            {
                return new OnboardingToDo(_name, "Wire your buttons (StateButtonRequester) on your menu prefab, and check the State Menu Reactor's Content is the part that should show.");
            }
            return new OnboardingToDo(_name, "Make a menu prefab, add a State Menu Reactor set to the " + _name + " state, and wire your buttons (StateButtonRequester).");
        }

        public static string JoinWithAnd(List<string> _names)
        {
            if (_names.Count == 0)
            {
                return "";
            }
            if (_names.Count == 1)
            {
                return _names[0];
            }
            return string.Join(", ", _names.Take(_names.Count - 1)) + " and " + _names[_names.Count - 1];
        }
    }
}
