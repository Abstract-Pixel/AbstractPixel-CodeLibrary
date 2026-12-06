using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Copies a Registry. The copy is a second asset; Preloaded Assets is not changed, so the page warns about it.</summary>
    internal static class RegistryCopier
    {
        internal static RegistryCopyResult Copy(string registryPath, string folder, string name)
        {
            string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + name + ".asset");
            if (AssetDatabase.CopyAsset(registryPath, path) == false)
            {
                throw new System.InvalidOperationException($"Make a copy could not copy the Registry '{registryPath}' to '{path}'. Check that the folder exists and is inside Assets, then try again.");
            }
            RegistryCopyResult result = new RegistryCopyResult();
            result.Path = path;
            Object original = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(registryPath);
            result.PreloadedStillPointsAtOriginal = PlayerSettings.GetPreloadedAssets().Contains(original);
            if (result.PreloadedStillPointsAtOriginal)
            {
                result.Warning = "Preloaded Assets (Project Settings > Player) still points at the first Registry, so a build uses that one. Swap it there when you want the copy used.";
            }
            return result;
        }
    }
}
