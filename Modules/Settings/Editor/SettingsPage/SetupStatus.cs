using System.Collections.Generic;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// What card 1 says about the game's Registry. Kept apart from the card so the wording for "no Registry" and
    /// "two Registries" can be tested without opening Project Settings.
    /// </summary>
    internal static class SetupStatus
    {
        /// <param name="preloadedRegistryPath">The Registry in Preloaded Assets, or null when there is none.</param>
        /// <param name="registryPathsInAssets">Every Registry in the Assets folder, in the order the lookup uses.</param>
        internal static List<SetupStatusLine> Describe(string preloadedRegistryPath, IReadOnlyList<string> registryPathsInAssets)
        {
            List<SetupStatusLine> lines = new List<SetupStatusLine>();
            bool isPreloaded = !string.IsNullOrEmpty(preloadedRegistryPath);

            if (isPreloaded)
            {
                lines.Add(new SetupStatusLine(true, "Settings start by themselves (the Registry is in Preloaded Assets)."));
            }
            else if (registryPathsInAssets.Count == 0)
            {
                lines.Add(new SetupStatusLine(false, "No Registry yet. The Settings setup window makes one for this game."));
                return lines;
            }
            else
            {
                lines.Add(new SetupStatusLine(false, "The Registry is not in Preloaded Assets, so a build won't find it. Add it in Project Settings > Player."));
            }

            if (registryPathsInAssets.Count > 1)
            {
                lines.Add(WhichOfManyIsUsed(preloadedRegistryPath, registryPathsInAssets));
            }
            return lines;
        }

        private static SetupStatusLine WhichOfManyIsUsed(string preloadedRegistryPath, IReadOnlyList<string> registryPathsInAssets)
        {
            int count = registryPathsInAssets.Count;
            if (!string.IsNullOrEmpty(preloadedRegistryPath))
            {
                return new SetupStatusLine(true, $"This project has {count} Registries. The game uses the one in Preloaded Assets: {preloadedRegistryPath}.");
            }
            // Without Preloaded Assets the choice is just the first one found, so the developer must pick on purpose.
            return new SetupStatusLine(false, $"This project has {count} Registries and none is in Preloaded Assets. This page and Play use {registryPathsInAssets[0]}. Put the game's Registry in Preloaded Assets to choose.");
        }
    }
}
