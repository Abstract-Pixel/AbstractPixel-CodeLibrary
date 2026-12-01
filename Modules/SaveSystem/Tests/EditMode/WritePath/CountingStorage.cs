using System.Collections.Generic;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>Memory storage that counts every write and read per key, so a test can see how much disk work a save does.</summary>
    internal sealed class CountingStorage : IDataStorageService
    {
        readonly MemoryStorageService memory = new MemoryStorageService();

        public readonly List<string> WrittenKeys = new List<string>();
        public readonly List<string> ReadKeys = new List<string>();

        /// <summary>The backup key given with each write, by the key written. Null when the write kept no backup.</summary>
        public readonly Dictionary<string, string> BackupKeyByWrittenKey = new Dictionary<string, string>();

        public void ForgetCounts()
        {
            WrittenKeys.Clear();
            ReadKeys.Clear();
            BackupKeyByWrittenKey.Clear();
        }

        public int WritesOf(string key)
        {
            return WrittenKeys.FindAll(writtenKey => writtenKey == key).Count;
        }

        public int ReadsOf(string key)
        {
            return ReadKeys.FindAll(readKey => readKey == key).Count;
        }

        public bool Write(string key, string text, string backupKey = null)
        {
            WrittenKeys.Add(key);
            BackupKeyByWrittenKey[key] = backupKey;
            return memory.Write(key, text, backupKey);
        }

        public bool TryRead(string key, out string text)
        {
            ReadKeys.Add(key);
            return memory.TryRead(key, out text);
        }

        public bool Exists(string key)
        {
            return memory.Exists(key);
        }

        public bool Delete(string key)
        {
            return memory.Delete(key);
        }

        public bool DeleteAll(string keyPrefix)
        {
            return memory.DeleteAll(keyPrefix);
        }

        public IReadOnlyList<string> ListKeys(string keyPrefix)
        {
            return memory.ListKeys(keyPrefix);
        }
    }
}
