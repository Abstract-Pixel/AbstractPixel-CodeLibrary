using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// The steps of a scene change, in the order of the scene messages: the loading screen covers the game, the old
    /// scene group closes, the new one opens, then the screen shows the game again.
    /// </summary>
    public static class SceneDocsChangeSteps
    {
        private const string OldGroup = "old";
        private const string NewGroup = "new";
        private const string Screen = "screen";

        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("Screen", 0, 0, 1, 3),
                new DocsStageZone("Open scene group", 1, 0, 1, 3),
                new DocsStageZone("Messages", 2, 0, 1, 3)
            };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            DocsStagePlace oldGroup = new DocsStagePlace(OldGroup, "Level 1", 1, 1);
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("The game asks for a change", "Level 1 is open and the player sees it. Your code calls the change with Arena. Only one change runs at a time.", new[]
                {
                    oldGroup
                }),
                new DocsStepThroughStep("The loading screen covers the game", "The screen hides the game. The screen state goes Hiding, then Hidden.", new[]
                {
                    oldGroup,
                    new DocsStagePlace(Screen, "Loading screen", 0, 1) { IsLit = true },
                    new DocsStagePlace("hidden", "Screen: Hidden", 2, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("The old group closes", "Nobody can see the game now, so Level 1 is unloaded. OnSceneGroupUnloaded fires with Level 1.", new[]
                {
                    new DocsStagePlace(OldGroup, "Level 1", 1, 1) { IsGrey = true },
                    new DocsStagePlace(Screen, "Loading screen", 0, 1),
                    new DocsStagePlace("unloaded", "Group unloaded", 2, 2) { IsLit = true }
                }),
                new DocsStepThroughStep("The new group opens", "Every scene of Arena loads and the main scene becomes the active scene. OnMainSceneLoaded fires.", new[]
                {
                    new DocsStagePlace(NewGroup, "Arena", 1, 2) { IsLit = true },
                    new DocsStagePlace(Screen, "Loading screen", 0, 1),
                    new DocsStagePlace("unloaded", "Group unloaded", 2, 2)
                }),
                new DocsStepThroughStep("The change is done", "Arena is open and active. OnNewSceneGroupTransitionTo fires with Arena. This is the message most games listen to.", new[]
                {
                    new DocsStagePlace(NewGroup, "Arena", 1, 1),
                    new DocsStagePlace(Screen, "Loading screen", 0, 1),
                    new DocsStagePlace("done", "New group: Arena", 2, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("The loading screen goes away", "The screen shows the game again. The screen state goes Showing, then Visible. The player sees Arena.", new[]
                {
                    new DocsStagePlace(NewGroup, "Arena", 1, 1),
                    new DocsStagePlace("done", "New group: Arena", 2, 1),
                    new DocsStagePlace("visible", "Screen: Visible", 0, 2) { IsLit = true }
                })
            };
        }
    }
}
