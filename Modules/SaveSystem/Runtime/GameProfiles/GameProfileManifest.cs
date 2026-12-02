using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.SaveSystem
{
    /// <summary>The summary of one game profile that a game profile list screen shows.</summary>
    [Serializable]
    internal sealed class GameProfileManifest : IVersionedSaveData
    {
        public int FormatVersion = SaveFileStore.CurrentFormatVersion;
        public string GameProfileId;

        /// <summary>The number the game profile list screen shows: 1, 2, 3. It never changes, even when other game profiles are deleted.</summary>
        public int SlotNumber;

        /// <summary>The name players see, for example "Game Profile 1".</summary>
        public string DisplayName;

        /// <summary>When the game profile was created, as UTC in ISO 8601 ("o") format.</summary>
        public string CreatedUtc;

        /// <summary>When the game profile was last saved, as UTC in ISO 8601 ("o") format. Empty until the first save.</summary>
        public string LastSavedUtc;

        public double PlaytimeSeconds;
        public string LastScene;

        /// <summary>Unused until a later step adds game profile list screenshots.</summary>
        public string ScreenshotFile;

        /// <summary>The app version that last wrote this manifest.</summary>
        public string AppVersion;

        /// <summary>Game-specific fields for the game profile list screen, such as difficulty or chapter.</summary>
#pragma warning disable UAC1015 // Read and written by Newtonsoft JSON, never by Unity serialization; adding Unity attributes could change the save file
        public Dictionary<string, string> Custom = new Dictionary<string, string>();
#pragma warning restore UAC1015

        int IVersionedSaveData.FormatVersion => FormatVersion;

        /// <summary>
        /// Copies the fields the save system writes from a manifest read from disk. Custom stays as it is, because
        /// the game may have changed it since the last save.
        /// </summary>
        internal void TakeSaveSystemFieldsFrom(GameProfileManifest stored)
        {
            if (ReferenceEquals(stored, this))
            {
                return;
            }
            SlotNumber = stored.SlotNumber;
            DisplayName = stored.DisplayName;
            LastSavedUtc = stored.LastSavedUtc;
            PlaytimeSeconds = stored.PlaytimeSeconds;
            LastScene = stored.LastScene;
            AppVersion = stored.AppVersion;
        }

        // Used by the JSON serializer when it reads a file.
        public GameProfileManifest() { }

        public GameProfileManifest(string gameProfileId, string displayName)
        {
            GameProfileId = gameProfileId;
            DisplayName = displayName;
            CreatedUtc = DateTime.UtcNow.ToString("o");
            AppVersion = Application.version;
        }
    }
}
