using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>Opening another game profile while a scene is alive: the data switches, objects already in the scene do not.</summary>
    public static class SaveStepsSwitchProfile
    {
        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("Game profiles", 0, 0, 1, 3),
                new DocsStageZone("Save system", 1, 0, 1, 3),
                new DocsStageZone("Scene on screen", 2, 0, 1, 3)
            };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("Profile 1 is playing", "The scene shows profile 1: coins = 5.", new[]
                {
                    new DocsStagePlace("one", "Profile 1", 0, 1) { IsLit = true },
                    new DocsStagePlace("two", "Profile 2", 0, 2),
                    new DocsStagePlace("scene", "coins = 5", 2, 1)
                }),
                new DocsStepThroughStep("You call Open on profile 2", "The save system now serves profile 2. The scene has not been told yet.", new[]
                {
                    new DocsStagePlace("one", "Profile 1", 0, 1) { IsGrey = true },
                    new DocsStagePlace("two", "Profile 2", 1, 2) { IsLit = true },
                    new DocsStagePlace("scene", "coins = 5", 2, 1)
                }),
                new DocsStepThroughStep("The scene still shows the old value", "Objects that stay alive keep the values they have. This is why you reload scenes after Open.", new[]
                {
                    new DocsStagePlace("one", "Profile 1", 0, 1) { IsGrey = true },
                    new DocsStagePlace("two", "Profile 2", 1, 2),
                    new DocsStagePlace("scene", "coins = 5 (old)", 2, 1) { IsGrey = true }
                }),
                new DocsStepThroughStep("Reload the scene", "The objects are created again and restore from profile 2: coins = 12.", new[]
                {
                    new DocsStagePlace("one", "Profile 1", 0, 1) { IsGrey = true },
                    new DocsStagePlace("two", "Profile 2", 1, 2),
                    new DocsStagePlace("scene", "coins = 12", 2, 1) { IsLit = true }
                })
            };
        }
    }
}
