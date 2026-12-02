using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>Every autosave trigger in the config ends in the same save, so one step-through covers all four.</summary>
    public static class SaveStepsAutosave
    {
        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("Triggers (config)", 0, 0, 1, 5),
                new DocsStageZone("Save system", 1, 0, 1, 5),
                new DocsStageZone("Disk", 2, 0, 1, 5)
            };
        }

        private static DocsStagePlace Trigger(string _id, string _label, int _row, bool _lit)
        {
            return new DocsStagePlace(_id, _label, 0, _row) { IsLit = _lit };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("Four triggers, all off by default", "In the config you can turn on: save on quit, on focus loss, when a scene unloads, and every few minutes.", new[]
                {
                    Trigger("quit", "Quit", 1, true),
                    Trigger("focus", "Focus lost", 2, true),
                    Trigger("scene", "Scene unload", 3, true),
                    Trigger("timer", "Every N minutes", 4, true)
                }),
                new DocsStepThroughStep("The player switches to another window", "Focus loss fires. If that box is on, it asks for a save.", new[]
                {
                    Trigger("quit", "Quit", 1, false),
                    Trigger("focus", "Focus lost", 2, true),
                    Trigger("scene", "Scene unload", 3, false),
                    Trigger("timer", "Every N minutes", 4, false),
                    new DocsStagePlace("save", "Save", 1, 2) { IsLit = true }
                }),
                new DocsStepThroughStep("The same save runs", "Every trigger runs the same save you would call by hand, so the file is written the safe way: copy, temporary file, swap.", new[]
                {
                    Trigger("focus", "Focus lost", 2, false),
                    new DocsStagePlace("save", "Save", 1, 2) { IsGrey = true },
                    new DocsStagePlace("file", "progress.json", 2, 2) { Fill = 1f, IsLit = true }
                })
            };
        }
    }
}
