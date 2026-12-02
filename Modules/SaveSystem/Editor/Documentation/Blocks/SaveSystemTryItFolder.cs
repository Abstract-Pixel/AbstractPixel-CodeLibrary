using System.IO;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The throwaway folder the try-it lessons save into: <c>Temp/SaveDocsTryIt</c> next to Assets. It is emptied before
    /// every run, and it never touches a real save folder or a player's saves.
    /// </summary>
    internal sealed class SaveSystemTryItFolder
    {
        public const string FileKey = "tryit";
        private readonly DiskStorageService storage;
        private readonly string folderPath;

        public SaveSystemTryItFolder()
        {
            folderPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Temp", "SaveDocsTryIt"));
            if (Directory.Exists(folderPath))
            {
                Directory.Delete(folderPath, true);
            }
            storage = new DiskStorageService(folderPath, FileExtension.json);
        }

        /// <summary>The file's name as shown to the reader, for example "Temp/SaveDocsTryIt/tryit.json".</summary>
        public string DisplayName(string _key)
        {
            return "Temp/SaveDocsTryIt/" + _key + ".json";
        }

        /// <summary>Writes the text with the real disk writer. False when the write failed.</summary>
        public bool Write(string _key, string _text)
        {
            return storage.Write(_key, _text);
        }

        /// <summary>Reads the text back with the real disk reader, or null when there is no file.</summary>
        public string Read(string _key)
        {
            string text;
            bool wasFound = storage.TryRead(_key, out text);
            return wasFound ? text : null;
        }
    }
}
