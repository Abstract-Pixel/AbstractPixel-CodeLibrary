using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Press Play and Stop Play side by side on one row, with a grey line under them naming the scene Play will run.
    /// Written as: action play-stop. This is the engine's standard for a play and stop pair.
    /// </summary>
    public static class DocsPlayStopRow
    {
        public static VisualElement Create(DocsDirective _directive)
        {
            VisualElement block = new VisualElement();
            block.userData = _directive;
            block.AddToClassList("docs-action");
            block.AddToClassList("docs-play-stop");

            VisualElement buttons = new VisualElement();
            buttons.AddToClassList("docs-action-row");
            Button play = DocsChip.Create(DocsIcons.GlyphPlay, "Press Play", "Enters Play mode.", () => DocsActions.SetPlay(true));
            Button stop = DocsChip.Create(DocsIcons.GlyphStop, "Stop Play", "Leaves Play mode.", () => DocsActions.SetPlay(false));
            buttons.Add(play);
            buttons.Add(stop);
            block.Add(buttons);

            Label note = new Label(NoteText());
            note.AddToClassList("docs-play-note");
            block.Add(note);

            // The open scene can change while the page stays open, so the line follows it.
            block.schedule.Execute(() => note.text = NoteText()).Every(1000);
            return block;
        }

        private static string NoteText()
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (string.IsNullOrEmpty(sceneName))
            {
                sceneName = "(unsaved scene)";
            }
            return "Plays the open scene: " + sceneName;
        }
    }
}
