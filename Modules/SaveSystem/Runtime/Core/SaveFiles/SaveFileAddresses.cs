namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// The one place that decides where a save file lives: its storage key from the save file, a game profile (the
    /// open one unless another is given) and, for a Scene save file, a scene. The running session and
    /// <see cref="SaveStorage"/> both ask it, so a wrong combination gives the same error text from both.
    /// </summary>
    internal sealed class SaveFileAddresses
    {
        readonly SaveFileLookup saveFiles;
        readonly SaveProfileManager profileManager;

        public SaveFileAddresses(SaveFileLookup saveFiles, SaveProfileManager profileManager)
        {
            this.saveFiles = saveFiles;
            this.profileManager = profileManager;
        }

        /// <summary>The error for a Scene save file reached with no scene. Registering with no active scene gives it too.</summary>
        public static string NoSceneProblem(string fileName)
        {
            return $"The save file '{fileName}' is kept per scene, and no scene was given or the scene has no name, so nothing was done. Pass a SceneField with a scene picked, or register the saved object from inside a loaded scene.";
        }

        /// <summary>
        /// The address of the save file for the target, or false with <paramref name="problem"/> saying what is wrong
        /// with the combination and how to fix it.
        /// </summary>
        public bool TryGetAddress(SaveFileDefinition definition, SaveFileTarget target, out SaveFileAddress address, out string problem)
        {
            address = default;
            problem = FindProblem(definition, target, out string gameProfileId);
            if (problem != null)
            {
                return false;
            }
            string sceneName = definition.Location == SaveLocation.Scene ? target.SceneName : null;
            string key = SavePathGenerator.GetSaveFileKey(definition.FileName, definition.Location, gameProfileId, sceneName);
            address = new SaveFileAddress(key, definition.FileName, gameProfileId, definition.Backup);
            return true;
        }

        /// <summary>The session's own objects. GameProfile and Scene save files have no address until a game profile is open.</summary>
        public bool TryGetAddress(SavedObjectEntry entry, out SaveFileAddress address)
        {
            address = default;
            return saveFiles.TryGetDefinitionByFileName(entry.SaveFileName, out SaveFileDefinition definition)
                && TryGetAddress(definition, entry.SceneName, out address);
        }

        /// <summary>For the open game profile. The scene is used only by a Scene save file.</summary>
        public bool TryGetAddress(SaveFileDefinition definition, string sceneName, out SaveFileAddress address)
        {
            SaveFileTarget target = definition.Location == SaveLocation.Scene
                ? SaveFileTarget.InSceneNamed(sceneName)
                : SaveFileTarget.OpenGameProfile;
            return TryGetAddress(definition, target, out address, out string _);
        }

        // Null when the combination is right; then gameProfileId is the game profile the file belongs to, or null
        // for a Global save file.
        string FindProblem(SaveFileDefinition definition, SaveFileTarget target, out string gameProfileId)
        {
            gameProfileId = null;
            bool isSceneFile = definition.Location == SaveLocation.Scene;
            if (target.NamesScene && !isSceneFile)
            {
                return $"The save file '{definition.FileName}' is not a Scene save file (it lives in {definition.Location}), so nothing was done. Call it again and leave the scene out.";
            }

            if (definition.Location == SaveLocation.Global)
            {
                if (target.GameProfileId == null)
                {
                    return null;
                }
                return $"The save file '{definition.FileName}' lives in Global, where every game profile shares it, so nothing was done. Call it again and leave the game profile out.";
            }

            if (isSceneFile && string.IsNullOrEmpty(target.SceneName))
            {
                return NoSceneProblem(definition.FileName);
            }

            gameProfileId = target.GameProfileId ?? profileManager.CurrentGameProfileId;
            if (gameProfileId == null)
            {
                return $"The save file '{definition.FileName}' lives in a game profile, and no game profile is open or was given, so nothing was done. Open a game profile first, or pass one.";
            }
            return null;
        }
    }
}
