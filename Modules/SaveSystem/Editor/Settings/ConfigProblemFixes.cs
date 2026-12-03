using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>The words and the fix for each config problem, in the error pattern: what is wrong, why it matters, how it is fixed.</summary>
    internal static class ConfigProblemFixes
    {
        internal static string WhatIsWrong(ConfigProblemKind kind)
        {
            switch (kind)
            {
                case ConfigProblemKind.NoConfig:
                    return "This project has no save system config, so saving is off. Create one to set up the save files, autosave and the file format.";
                case ConfigProblemKind.InResources:
                    return "The config is inside a Resources folder. Everything in Resources goes into every build, so move it out. Its references keep working.";
                case ConfigProblemKind.TwoConfigs:
                    return "The project has more than one save system config, so it is unclear which one the game reads. Keep one.";
                default:
                    return "The config is not in Player Settings > Preloaded Assets, so a build cannot read it before the first scene opens.";
            }
        }

        internal static string FixButtonText(ConfigProblemKind kind)
        {
            switch (kind)
            {
                case ConfigProblemKind.NoConfig:
                    return "Create config";
                case ConfigProblemKind.InResources:
                    return "Move config out of Resources";
                case ConfigProblemKind.TwoConfigs:
                    return "Keep this one, trash the rest";
                default:
                    return "Add to Preloaded Assets";
            }
        }

        internal static void Fix(ConfigProblemKind kind)
        {
            switch (kind)
            {
                case ConfigProblemKind.NoConfig:
                    SaveSystemConfigAssets.EnsurePreloaded(SaveSystemConfigCreator.CreateOrFind(SaveSystemConfigFinder.DefaultAssetPath));
                    break;
                case ConfigProblemKind.InResources:
                    LogMoveFailure(SaveSystemConfigAssets.MoveOutOfResources());
                    break;
                case ConfigProblemKind.TwoConfigs:
                    TrashOtherConfigs();
                    break;
                default:
                    SaveSystemConfigAssets.EnsurePreloaded(SaveSystemConfigFinder.FindInProject());
                    break;
            }
        }

        static void LogMoveFailure(string reason)
        {
            if (!string.IsNullOrEmpty(reason))
            {
                SaveLog.Warning("[SaveSystem] " + reason);
            }
        }

        // The trash can be emptied by hand, so a wrong pick is never lost for good.
        static void TrashOtherConfigs()
        {
            SaveSystemConfigSO keep = SaveSystemConfigFinder.FindInProject();
            string keepPath = AssetDatabase.GetAssetPath(keep);
            List<string> others = new List<string>();
            foreach (string path in SaveSystemConfigFinder.FindAllPaths())
            {
                if (path != keepPath)
                {
                    others.Add(path);
                }
            }
            string message = "Keep '" + keepPath + "' and move these to the trash?\n\n" + string.Join("\n", others);
            if (!EditorUtility.DisplayDialog("Keep one save system config", message, "Keep one", "Cancel"))
            {
                return;
            }
            foreach (string path in others)
            {
                AssetDatabase.MoveAssetToTrash(path);
            }
            SaveSystemConfigAssets.EnsurePreloaded(keep);
        }
    }
}
