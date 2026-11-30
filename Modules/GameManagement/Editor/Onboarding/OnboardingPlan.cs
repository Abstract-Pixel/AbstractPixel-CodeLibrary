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
            lines.Add(_choices.SettingsExist ? "Adds to the settings you already have" : "Settings asset in " + OnboardingChoices.CleanFolder(_choices.SettingsFolder));
            List<string> states = NewStateNames(_choices, _playExists);
            lines.Add(states.Count + " new " + (states.Count == 1 ? "state" : "states") + " in the state list: " + (states.Count == 0 ? "none" : string.Join(", ", states)));

            List<string> copied = _choices.NewMenus().FindAll(_menu => !_menu.UseOwnMenu).Select(_menu => OnboardingMenuInfo.DisplayName(_menu.Kind)).ToList();
            if (copied.Count > 0)
            {
                lines.Add(JoinWithAnd(copied) + (copied.Count == 1 ? " menu" : " menus") + ", copied from the library");
            }
            if (_choices.MakesSettingsMenu)
            {
                List<string> parents = _choices.SettingsParents().Select(_menu => OnboardingMenuInfo.DisplayName(_menu.Kind)).ToList();
                string opening = "opening over " + JoinWithAnd(parents);
                lines.Add(_choices.UseOwnSettingsMenu ? "Settings menu: " + OwnLine(_choices.OwnSettingsPrefab != null) + ". It opens over " + JoinWithAnd(parents) : "Settings menu, copied from the library, " + opening);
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

        /// <summary>The steps no setup window can do for the developer, shown on the last page whatever was picked.</summary>
        public static List<string> StillYoursLines()
        {
            List<string> lines = new List<string>();
            lines.Add("A key to open Pause: add an Input Toggle Requester to an object in your scene and set its Action field (README, \"The pause key\"). Its action must also be listed in the Input actions of the states where the key should work.");
            lines.Add("Put each menu prefab in your scene (or in the scene that loads first).");
            lines.Add("Start the game in a state: add a Scene Start Requester to the scene and pick Play.");
            return lines;
        }

        /// <summary>The words for the missing-TextMesh-Pro warning, or null when the essentials are there.</summary>
        public static string TextMeshProWarning(bool _essentialsMissing)
        {
            if (!_essentialsMissing)
            {
                return null;
            }
            return "The menu text uses TextMesh Pro and its essentials are not imported, so the text will not show. "
                + "Open Window > TextMeshPro > Import TMP Essential Resources, then reload the scene.";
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
