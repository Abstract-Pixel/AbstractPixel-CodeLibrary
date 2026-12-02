using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>The life of one saved field in a scene, true to the Savable Bridge: Awake, restore, then Start.</summary>
    public static class SaveStepsLoadOrder
    {
        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("Your script", 0, 0, 1, 3),
                new DocsStageZone("Save system", 1, 0, 1, 3),
                new DocsStageZone("Health field", 2, 0, 1, 3)
            };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("The scene loads", "Unity creates the objects. The Health field starts at its new-game value, 100.", new[]
                {
                    new DocsStagePlace("field", "health = 100", 2, 1)
                }),
                new DocsStepThroughStep("Awake runs", "Your Awake may set starting values. Whatever it sets is still only a starting value.", new[]
                {
                    new DocsStagePlace("awake", "Awake()", 0, 1) { IsLit = true },
                    new DocsStagePlace("field", "health = 100", 2, 1)
                }),
                new DocsStepThroughStep("The saved value arrives", "After every Awake and before any Start, the save system writes the saved value into the field.", new[]
                {
                    new DocsStagePlace("awake", "Awake()", 0, 1) { IsGrey = true },
                    new DocsStagePlace("restore", "Restore", 1, 2) { IsLit = true },
                    new DocsStagePlace("field", "health = 80", 2, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("Start runs", "Start sees 80, the value from the save. If Start set health = 100 it would overwrite it, so never reset a saved field there.", new[]
                {
                    new DocsStagePlace("awake", "Awake()", 0, 1) { IsGrey = true },
                    new DocsStagePlace("restore", "Restore", 1, 2) { IsGrey = true },
                    new DocsStagePlace("start", "Start()", 0, 3) { IsLit = true },
                    new DocsStagePlace("field", "health = 80", 2, 1)
                })
            };
        }
    }
}
