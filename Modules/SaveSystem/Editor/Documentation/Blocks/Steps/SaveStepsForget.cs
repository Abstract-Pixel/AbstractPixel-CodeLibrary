using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>Forgetting a scene object for good, true to SaveActions.Forget and the gone marker.</summary>
    public static class SaveStepsForget
    {
        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("Running game", 0, 0, 1, 3),
                new DocsStageZone("Save file", 1, 0, 1, 3),
                new DocsStageZone("Next load", 2, 0, 1, 3)
            };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("The player picks up the coin", "The coin is a scene object. Nothing is stored for it yet.", new[]
                {
                    new DocsStagePlace("coin", "Coin", 0, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("Forget writes a gone marker", "Forget runs first, while the Savable Bridge is still on the coin. The save keeps a note: gone = true.", new[]
                {
                    new DocsStagePlace("coin", "Coin", 0, 1),
                    new DocsStagePlace("marker", "gone: true", 1, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("Destroy removes the coin", "Now Destroy removes it from the running game. The note stays in the file.", new[]
                {
                    new DocsStagePlace("coin", "Coin", 0, 1) { IsGrey = true },
                    new DocsStagePlace("marker", "gone: true", 1, 1)
                }),
                new DocsStepThroughStep("The scene loads again", "Unity makes the coin from the scene file. The bridge reads the marker and turns the coin off before any Start runs.", new[]
                {
                    new DocsStagePlace("marker", "gone: true", 1, 1) { IsGrey = true },
                    // A new coin, made from the scene file: it fades in where it loads instead of the destroyed one sliding over the marker.
                    new DocsStagePlace("coin-from-scene", "Coin (off)", 2, 1) { IsGrey = true }
                })
            };
        }
    }
}
