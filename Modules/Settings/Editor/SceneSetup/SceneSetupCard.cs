using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Card 4 "Scenes": the same tick and button as the toolbar, and whether the open scene has what it needs.</summary>
    internal static class SceneSetupCard
    {
        internal static VisualElement Create(SettingsRegistry registry, System.Action rebuild)
        {
            VisualElement section = PageParts.Section("4. Scenes", "Adds what Settings need in a scene, such as the FOV Applier on the camera.", SettingsDocTopics.SCENES, out VisualElement card);
            Toggle setUpOnSave = new Toggle("Set up scenes on save");
            setUpOnSave.value = SceneSetupSwitch.SetUpOnSave;
            setUpOnSave.tooltip = "When on, saving a scene adds what Settings need there first. Kept for the whole project.";
            setUpOnSave.RegisterValueChangedCallback(change => SceneSetupSwitch.SetUpOnSave = change.newValue);
            card.Add(setUpOnSave);
            card.Add(PageParts.Hint("When on, saving a scene adds what Settings need there (for example the FOV Applier on the camera) and says what it added in the Console. Also in the toolbar, next to Play."));
            card.Add(ActionNotesSwitches.Create());
            card.Add(PageParts.Hint("Not in the toolbar? Right-click the toolbar and turn on Settings."));
            card.Add(PageParts.StatusLine(IsComplete(registry), StatusText(registry)));
            VisualElement buttons = PageParts.ButtonLine();
            Button setUpNow = PageParts.LeftButton("Set up this scene now", () =>
            {
                SceneSetupRunner.SetUpOpenScene();
                rebuild();
            });
            // Greyed while there is nothing it can do: no Registry yet, or the scene already has every part.
            setUpNow.SetEnabled(registry != null && !IsComplete(registry));
            setUpNow.tooltip = ButtonTooltip(registry);
            buttons.Add(setUpNow);
            card.Add(buttons);
            return section;
        }

        private static string ButtonTooltip(SettingsRegistry registry)
        {
            if (registry == null)
            {
                return "Run Set Up Settings first: the project has no Settings Registry yet.";
            }
            if (IsComplete(registry))
            {
                return "Settings is set up in this scene.";
            }
            return "Set up Settings in this scene.";
        }

        private static bool IsComplete(SettingsRegistry registry)
        {
            return registry != null && SceneSetupPlan.Find(SceneManager.GetActiveScene(), SceneSetupRunner.SettingsOf(registry)).Missing.Count == 0;
        }

        private static string SceneName()
        {
            string name = SceneManager.GetActiveScene().name;
            return string.IsNullOrEmpty(name) ? "The open scene (not saved yet)" : name;
        }

        private static string StatusText(SettingsRegistry registry)
        {
            string scene = SceneName();
            if (registry == null)
            {
                return "No Settings Registry yet, so there is nothing to check in this scene.";
            }
            SceneSetupPlan plan = SceneSetupPlan.Find(SceneManager.GetActiveScene(), SceneSetupRunner.SettingsOf(registry));
            if (plan.Missing.Count == 0)
            {
                return scene + " has everything the Settings need.";
            }
            return scene + " is missing " + plan.Missing.Count + " part(s): " + string.Join(", ", plan.Missing.ConvertAll(part => part.Label)) + ".";
        }
    }
}
