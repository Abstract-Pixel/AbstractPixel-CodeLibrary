using System.Collections.Generic;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Works out which config problems exist from plain facts, so the rules can be tested without the Editor's asset database.</summary>
    internal static class ConfigProblemFinder
    {
        /// <param name="configPaths">The asset path of every save system config under Assets.</param>
        /// <param name="inUseConfigIsPreloaded">Whether the config the game would load is in Player Settings > Preloaded Assets.</param>
        internal static List<ConfigProblemKind> Find(IReadOnlyList<string> configPaths, bool inUseConfigIsPreloaded)
        {
            List<ConfigProblemKind> problems = new List<ConfigProblemKind>();
            if (configPaths.Count == 0)
            {
                problems.Add(ConfigProblemKind.NoConfig);
                return problems;
            }

            if (configPaths.Count > 1)
            {
                problems.Add(ConfigProblemKind.TwoConfigs);
            }
            if (AnyInResources(configPaths))
            {
                problems.Add(ConfigProblemKind.InResources);
            }
            if (!inUseConfigIsPreloaded)
            {
                problems.Add(ConfigProblemKind.NotPreloaded);
            }
            return problems;
        }

        static bool AnyInResources(IReadOnlyList<string> configPaths)
        {
            foreach (string path in configPaths)
            {
                if (path.Contains("/Resources/"))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
