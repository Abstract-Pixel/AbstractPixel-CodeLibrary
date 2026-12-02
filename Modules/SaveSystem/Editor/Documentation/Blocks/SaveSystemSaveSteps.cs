using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The steps of "What happens when you press Save", true to <c>DiskStorageService.Write</c> and <c>SwapIn</c>: the live
    /// data stays in memory, a copy is written to <c>progress.json.tmp</c> beside the real file (same folder, so the swap
    /// is one operation), then <c>File.Replace</c> moves the old file to the backup path and the temporary file takes the
    /// real name. The Saved event reaches its listeners last.
    /// </summary>
    public static class SaveSystemSaveSteps
    {
        private const string Live = "live";
        private const string Copy = "copy";
        private const string OldFile = "old";
        private const string FileName = "progress.json";

        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("In memory", 0, 0, 1, 3),
                new DocsStageZone("Save folder", 1, 0, 1, 3),
                new DocsStageZone("Backups folder", 2, 0, 1, 3)
            };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            DocsStagePlace live = new DocsStagePlace(Live, "Live data", 0, 1);
            DocsStagePlace oldFile = new DocsStagePlace(OldFile, FileName + "\n(old save)", 1, 1);
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("Press Save", "Your game's live data is in memory. The old save file sits in the save folder. The Backups folder is empty or holds an older backup.", new[]
                {
                    live,
                    oldFile
                }),
                new DocsStepThroughStep("A copy is made", "The live data does not go anywhere. It stays in memory, and your game keeps using it. The save system turns a COPY of it into text.", new[]
                {
                    live,
                    oldFile,
                    new DocsStagePlace(Copy, "Copy of the data", 0, 2) { IsLit = true }
                }),
                new DocsStepThroughStep("The copy is written to a temporary file", "The copy is written into " + FileName + ".tmp, next to the real file in the same save folder. The real file is not touched.", new[]
                {
                    live,
                    oldFile,
                    new DocsStagePlace(Copy, FileName + ".tmp", 1, 2) { Fill = 1f }
                }),
                new DocsStepThroughStep("The write is finished", "The temporary file holds everything and is flushed to disk. If the game crashed now, the old file would still load, and the leftover .tmp file is ignored.", new[]
                {
                    live,
                    oldFile,
                    new DocsStagePlace(Copy, FileName + ".tmp", 1, 2) { Fill = 1f, IsLit = true }
                }),
                new DocsStepThroughStep("The old file becomes the backup", "With Backup on, the old file moves to the Backups folder. With Backup off, it is simply replaced in the next step.", new[]
                {
                    live,
                    new DocsStagePlace(OldFile, FileName + "\n(backup)", 2, 1) { IsGrey = true, IsLit = true },
                    new DocsStagePlace(Copy, FileName + ".tmp", 1, 2) { Fill = 1f }
                }),
                new DocsStepThroughStep("The temporary file is renamed into place", "The temporary file moves up to the real file's spot and is renamed " + FileName + ". File.Replace does the swap in one step, so there are never two copies of the real file.", new[]
                {
                    live,
                    new DocsStagePlace(OldFile, FileName + "\n(backup)", 2, 1) { IsGrey = true },
                    new DocsStagePlace(Copy, FileName + "\n(new save)", 1, 1) { Fill = 1f, IsLit = true }
                }),
                new DocsStepThroughStep("Saved event", "The live data was never removed. The Saved event fires and every listener you added reacts.", new[]
                {
                    live,
                    new DocsStagePlace(OldFile, FileName + "\n(backup)", 2, 1) { IsGrey = true },
                    new DocsStagePlace(Copy, FileName + "\n(new save)", 1, 1) { Fill = 1f },
                    new DocsStagePlace("event", "Saved event", 0, 3) { IsLit = true },
                    new DocsStagePlace("listener-ui", "Your UI", 1, 3) { IsLit = true },
                    new DocsStagePlace("listener-sound", "Your sound", 2, 3) { IsLit = true }
                })
            };
        }
    }
}

