using System;
using System.Collections.Generic;
using AbstractPixel.Core;

namespace AbstractPixel.SaveSystem
{
    /// <summary>
    /// Reads and writes whole save files as JSON text, for editor tools and debug buttons. Everyday saving uses
    /// <see cref="SaveActions"/> instead. Works in play mode and in edit mode.
    /// <code>
    /// SaveStorage.ReadText&lt;SaveFiles.Settings&gt;(out string json);                        // a Global file
    /// SaveStorage.ReadText&lt;SaveFiles.GameProfileData&gt;(out string json);                     // the open game profile
    /// SaveStorage.ReadText&lt;SaveFiles.GameProfileData&gt;(out string json, profile: otherProfile);
    /// SaveStorage.ReadText&lt;SaveFiles.Scene&gt;(out string json, forestScene);              // one scene's file
    /// </code>
    /// Leave out the scene and the game profile unless you need them: no game profile means the open one, and only a
    /// Scene save file takes a scene. In play mode, WriteText, EditSavedObject and Delete also update the running
    /// save system, so the next save can't write the old copy back.
    /// </summary>
    public static class SaveStorage
    {
        /// <summary>
        /// Reads one save file as JSON text. Returns false when the file doesn't exist yet.
        /// <example><c>if (SaveStorage.ReadText&lt;SaveFiles.Settings&gt;(out string json)) Debug.Log(json);</c></example>
        /// </summary>
        /// <param name="scene">Only for a Scene save file: which scene's file.</param>
        /// <param name="profile">Which game profile's file. Leave it out for the open game profile.</param>
        public static bool ReadText<TFile>(out string json, SceneField scene = null, GameProfile profile = null) where TFile : ISaveFile
        {
            json = null;
            SaveFileAccess files = SaveFileAccess.Find();
            return files != null && files.ReadText(typeof(TFile), TargetFor(scene, profile), out json);
        }

        /// <summary>
        /// Replaces one save file with this JSON text, keeping a backup if the save file list says so.
        /// <example><c>SaveStorage.WriteText&lt;SaveFiles.Settings&gt;(json);</c></example>
        /// </summary>
        /// <param name="scene">Only for a Scene save file: which scene's file.</param>
        /// <param name="profile">Which game profile's file. Leave it out for the open game profile.</param>
        public static bool WriteText<TFile>(string json, SceneField scene = null, GameProfile profile = null) where TFile : ISaveFile
        {
            SaveFileAccess files = SaveFileAccess.Find();
            return files != null && files.WriteText(typeof(TFile), TargetFor(scene, profile), json);
        }

        /// <summary>
        /// Finds a saved object of type <typeparamref name="TData"/> in one save file, lets you change it, and writes
        /// the file back. Your edit returns true for the object it changed, or false to skip one that only looks like
        /// <typeparamref name="TData"/>. Returns false when no object matched.
        /// <example><c>SaveStorage.EditSavedObject&lt;SaveFiles.Settings, AudioData&gt;(audio => { audio.Volume = 5; return true; });</c></example>
        /// </summary>
        /// <param name="scene">Only for a Scene save file: which scene's file.</param>
        /// <param name="profile">Which game profile's file. Leave it out for the open game profile.</param>
        public static bool EditSavedObject<TFile, TData>(Func<TData, bool> edit, SceneField scene = null, GameProfile profile = null)
            where TFile : ISaveFile
            where TData : class
        {
            if (!ReadText<TFile>(out string json, scene, profile))
            {
                return false;
            }
            SaveJson serializer = new SaveJson();
            if (!serializer.TryDeserialize(json, out SaveFileData saveFile))
            {
                return false;
            }
            foreach (KeyValuePair<string, SaveFileEntry> savedEntry in saveFile.Entries)
            {
                TData data = ReadAs<TData>(serializer, savedEntry.Value);
                if (data == null || !edit(data))
                {
                    continue;
                }
                savedEntry.Value.Data = serializer.ToToken(data);
                return serializer.TrySerialize(saveFile, out string editedJson) && WriteText<TFile>(editedJson, scene, profile);
            }
            return false;
        }

        /// <summary>
        /// Deletes one save file and its backup.
        /// <example><c>SaveStorage.Delete&lt;SaveFiles.Settings&gt;();</c></example>
        /// </summary>
        /// <param name="scene">Only for a Scene save file: which scene's file.</param>
        /// <param name="profile">Which game profile's file. Leave it out for the open game profile.</param>
        public static bool Delete<TFile>(SceneField scene = null, GameProfile profile = null) where TFile : ISaveFile
        {
            SaveFileAccess files = SaveFileAccess.Find();
            return files != null && files.Delete(typeof(TFile), TargetFor(scene, profile));
        }

        /// <summary>
        /// The full path of one save file on disk, for a "Show in Explorer" button.
        /// <example><c>string path = SaveStorage.GetFilePath&lt;SaveFiles.Settings&gt;();</c></example>
        /// </summary>
        /// <param name="scene">Only for a Scene save file: which scene's file.</param>
        /// <param name="profile">Which game profile's file. Leave it out for the open game profile.</param>
        public static string GetFilePath<TFile>(SceneField scene = null, GameProfile profile = null) where TFile : ISaveFile
        {
            SaveFileAccess files = SaveFileAccess.Find();
            return files?.GetFilePath(typeof(TFile), TargetFor(scene, profile), nameof(GetFilePath));
        }

        // No scene means a Global or GameProfile file; the address check then logs one error if the file needs a scene.
        static SaveFileTarget TargetFor(SceneField scene, GameProfile profile)
        {
            if (scene == null)
            {
                return SaveFileTarget.Of(profile);
            }
            return SaveFileTarget.In(scene, profile);
        }

        // Another saved object can share the file, so one that doesn't read as TData is skipped, not an error.
        static TData ReadAs<TData>(SaveJson serializer, SaveFileEntry savedEntry) where TData : class
        {
            if (savedEntry == null || savedEntry.Data == null)
            {
                return null;
            }
            try
            {
                return serializer.FromToken(savedEntry.Data, typeof(TData)) as TData;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
