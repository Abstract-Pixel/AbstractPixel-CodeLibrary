namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Checks the folder the developer picks for the save system config in the onboarding.</summary>
    internal static class SaveConfigFolderCheck
    {
        /// <summary>The folder as a clean asset path: forward slashes, no spaces around it, no slash at the end.</summary>
        internal static string Clean(string folder)
        {
            return (folder ?? string.Empty).Trim().Replace('\\', '/').TrimEnd('/');
        }

        /// <summary>Why this folder cannot hold the config, or an empty text when it can.</summary>
        internal static string WhatIsWrong(string folder)
        {
            string cleaned = Clean(folder);
            bool isInsideAssets = cleaned == "Assets" || cleaned.StartsWith("Assets/");
            if (!isInsideAssets)
            {
                return "The folder must be inside the Assets folder, for example Assets/Settings/SaveSystem.";
            }
            foreach (string part in cleaned.Split('/'))
            {
                if (part == "Resources")
                {
                    return "The folder is inside a Resources folder, and everything in Resources goes into every build. Pick another folder.";
                }
            }
            return string.Empty;
        }
    }
}
