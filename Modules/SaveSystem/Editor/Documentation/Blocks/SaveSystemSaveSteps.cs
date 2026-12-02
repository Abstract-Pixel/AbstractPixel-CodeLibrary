using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The steps of "What happens when you press Save", true to <c>DiskStorageService.SwapIn</c>: the live data goes into
    /// one temporary file, the old file moves aside to the backup, the temporary file takes the old file's place, and the
    /// Saved event reaches its listeners. There are never two copies in the old file's place.
    /// </summary>
    public static class SaveSystemSaveSteps
    {
        private const string Live = "live";
        private const string Temporary = "temporary";
        private const string OldFile = "old";

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("Press Save", "Your game has live data in memory. The old save file, progress.json, sits on disk.", new[]
                {
                    new DocsStagePlace(Live, "Live data", 0, 0),
                    new DocsStagePlace(OldFile, "progress.json\n(old)", 2, 1)
                }),
                new DocsStepThroughStep("Write one temporary file", "The save system writes the live data into progress.json.tmp, never into the real file. The old file is untouched.", new[]
                {
                    new DocsStagePlace(Live, "Live data", 0, 0) { IsGrey = true },
                    new DocsStagePlace(Temporary, "progress.json\n.tmp", 1, 0) { Fill = 1f },
                    new DocsStagePlace(OldFile, "progress.json\n(old)", 2, 1)
                }),
                new DocsStepThroughStep("The write is finished", "The temporary file holds everything. If the game crashed now, the old file would still load.", new[]
                {
                    new DocsStagePlace(Temporary, "progress.json\n.tmp", 1, 0) { Fill = 1f },
                    new DocsStagePlace(OldFile, "progress.json\n(old)", 2, 1)
                }),
                new DocsStepThroughStep("The old file moves aside", "The old file slides into the Backups folder. It is the backup now.", new[]
                {
                    new DocsStagePlace(Temporary, "progress.json\n.tmp", 1, 0) { Fill = 1f },
                    new DocsStagePlace(OldFile, "Backups/\nprogress.json", 3, 1) { IsGrey = true }
                }),
                new DocsStepThroughStep("The temporary file takes its place", "The temporary file moves into the old file's spot and is renamed progress.json. There is one file, never two copies.", new[]
                {
                    new DocsStagePlace(Temporary, "progress.json", 2, 1) { Fill = 1f },
                    new DocsStagePlace(OldFile, "Backups/\nprogress.json", 3, 1) { IsGrey = true }
                }),
                new DocsStepThroughStep("Saved event", "The Saved event fires. Every listener you added reacts.", new[]
                {
                    new DocsStagePlace(Temporary, "progress.json", 2, 1) { Fill = 1f },
                    new DocsStagePlace(OldFile, "Backups/\nprogress.json", 3, 1) { IsGrey = true },
                    new DocsStagePlace("event", "Saved event", 0, 2) { IsLit = true },
                    new DocsStagePlace("listener-ui", "Your UI", 1, 2) { IsLit = true },
                    new DocsStagePlace("listener-sound", "Your sound", 2, 2) { IsLit = true }
                })
            };
        }
    }
}
