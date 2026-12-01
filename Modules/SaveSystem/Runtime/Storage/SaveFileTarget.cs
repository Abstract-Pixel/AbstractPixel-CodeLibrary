using AbstractPixel.Core;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Which copy of a save file is meant: the open game profile's, another game profile's, and for a Scene save
    /// file, which scene's. It remembers that a scene was passed, so a scene given for a file that isn't a Scene file
    /// can be reported instead of quietly ignored. <see cref="SaveFileAddresses"/> turns it into a storage key.
    /// </summary>
    internal readonly struct SaveFileTarget
    {
        /// <summary>The game profile the caller passed, or null to use the open one.</summary>
        public string GameProfileId { get; }

        /// <summary>The scene the caller passed. Null or empty is reported as a mistake.</summary>
        public string SceneName { get; }

        public bool NamesScene { get; }

        SaveFileTarget(string gameProfileId, string sceneName, bool namesScene)
        {
            GameProfileId = gameProfileId;
            SceneName = sceneName;
            NamesScene = namesScene;
        }

        /// <summary>A Global file, or the open game profile's copy of a GameProfile file.</summary>
        public static SaveFileTarget OpenGameProfile => new SaveFileTarget(null, null, false);

        /// <summary>A GameProfile file of the given game profile, open or not. Null means the open one.</summary>
        public static SaveFileTarget Of(GameProfile gameProfile) => new SaveFileTarget(gameProfile?.Id, null, false);

        /// <summary>A Scene file for one scene of the open game profile.</summary>
        public static SaveFileTarget In(SceneField scene) => new SaveFileTarget(null, scene?.SceneName, true);

        /// <summary>A Scene file for one scene of the given game profile.</summary>
        public static SaveFileTarget In(SceneField scene, GameProfile gameProfile) => new SaveFileTarget(gameProfile?.Id, scene?.SceneName, true);

        /// <summary>A Scene file for a scene the session knows by name, in the open game profile.</summary>
        public static SaveFileTarget InSceneNamed(string sceneName) => new SaveFileTarget(null, sceneName, true);
    }
}
