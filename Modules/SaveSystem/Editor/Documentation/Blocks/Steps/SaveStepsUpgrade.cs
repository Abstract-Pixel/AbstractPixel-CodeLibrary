using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// An old file upgraded on load, true to DataUpgrades and LoadedSaveData: a backup first, then the steps, and
    /// nothing is written until the next save.
    /// </summary>
    public static class SaveStepsUpgrade
    {
        public static IReadOnlyList<DocsStageZone> Zones()
        {
            return new List<DocsStageZone>
            {
                new DocsStageZone("Save folder", 0, 0, 1, 3),
                new DocsStageZone("Your upgrade step", 1, 0, 1, 3),
                new DocsStageZone("In memory", 2, 0, 1, 3)
            };
        }

        public static IReadOnlyList<DocsStepThroughStep> All()
        {
            DocsStagePlace oldFile = new DocsStagePlace("old", "progress.json\n(data v1)", 0, 1);
            DocsStagePlace backup = new DocsStagePlace("backup", "Backup copy", 0, 2) { IsGrey = true };
            return new List<DocsStepThroughStep>
            {
                new DocsStepThroughStep("An old file is found", "The file says this object was saved at data version 1. Your class is at version 2.", new[]
                {
                    new DocsStagePlace("old", "progress.json\n(data v1)", 0, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("A backup is copied first", "Before anything changes, the file is copied to Backups/before-PlayerData-v1-to-v2.", new[]
                {
                    oldFile,
                    new DocsStagePlace("backup", "Backup copy", 0, 2) { IsGrey = true, IsLit = true }
                }),
                new DocsStepThroughStep("Your step reshapes the text", "The old text goes to your Upgrade step and comes back in the new shape. Steps run oldest first.", new[]
                {
                    oldFile,
                    backup,
                    new DocsStagePlace("text", "Text (data v2)", 1, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("The text becomes your class", "The new text is turned into PlayerData in memory. The file on disk is still the old one.", new[]
                {
                    oldFile,
                    backup,
                    new DocsStagePlace("text", "Text (data v2)", 1, 1) { IsGrey = true },
                    new DocsStagePlace("data", "PlayerData", 2, 1) { IsLit = true }
                }),
                new DocsStepThroughStep("The next save writes version 2", "The object is stored at data version 2, so the step never runs again.", new[]
                {
                    new DocsStagePlace("old", "progress.json\n(data v2)", 0, 1) { Fill = 1f, IsLit = true },
                    backup,
                    new DocsStagePlace("data", "PlayerData", 2, 1)
                })
            };
        }
    }
}
