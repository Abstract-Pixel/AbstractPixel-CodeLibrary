using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>What happens before the first scene loads: the Preloaded Assets lookup, then the Startup Policy.</summary>
    public static class SaveStepsStartup
    {
        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("Player Settings", 0, 0, 1, 3),
                new DocsStageZone("Save system", 1, 0, 1, 3),
                new DocsStageZone("Your game", 2, 0, 1, 3)
            };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("The game starts", "Before any scene loads, Unity prepares the Preloaded Assets list from Player Settings.", new[]
                {
                    new DocsStagePlace("config", "Save System Config", 0, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("The save system finds its config", "It reads the config from that list. A config that is not in the list is never found.", new[]
                {
                    new DocsStagePlace("config", "Save System Config", 1, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("A game profile opens", "With Startup Policy AutoSetUp the last used game profile opens, or a new one is made. With Manual nothing opens until your menu does it.", new[]
                {
                    new DocsStagePlace("config", "Save System Config", 1, 1) { IsGrey = true },
                    new DocsStagePlace("profile", "Open game profile", 1, 2) { IsLit = true }
                }),
                new DocsStepThroughStep("Your first scene loads", "Saved objects find their data waiting, so they restore between Awake and Start.", new[]
                {
                    new DocsStagePlace("config", "Save System Config", 1, 1) { IsGrey = true },
                    new DocsStagePlace("profile", "Open game profile", 1, 2) { IsGrey = true },
                    new DocsStagePlace("scene", "First scene", 2, 1) { IsLit = true }
                })
            };
        }
    }
}
