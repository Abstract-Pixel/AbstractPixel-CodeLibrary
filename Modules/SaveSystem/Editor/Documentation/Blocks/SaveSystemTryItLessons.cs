using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The three save lessons of the try-it block: a <c>[Save]</c> field, <c>ISavable</c> data and an <c>UpgradeStep</c>.
    /// Each one has a good way and a common mistake, and each run writes and reads a real file with the library's own
    /// disk writer, serializer and upgrade chain (see <see cref="SaveSystemTryItFolder"/>).
    /// </summary>
    internal static class SaveSystemTryItLessons
    {
        [System.Serializable]
        private sealed class TryItHealth
        {
            public int current = 70;
        }

        [System.Serializable]
        private sealed class TryItPlayer
        {
            public string playerName;
        }

        [System.Serializable]
        private sealed class TryItStashByPlace
        {
            // The save system's own JSON writes this, not Unity's serializer; the attribute only tells 6.7 that is on purpose.
            [SerializeField] public Dictionary<Vector3, int> coins = new Dictionary<Vector3, int> { { new Vector3(1f, 0f, 2f), 5 } };
        }

        private sealed class TryItNameUpgradeStep : UpgradeStep<TryItPlayer>
        {
            public override int FromDataVersion
            {
                get { return 1; }
            }

            public override string Upgrade(string _json)
            {
                return _json.Replace("\"name\"", "\"playerName\"");
            }
        }

        private const string FieldGoodCode =
            "public class Health : MonoBehaviour\n{\n    [Save] public int current = 70;\n\n    void Start()\n    {\n        // Leave the field alone: the save system already restored it.\n    }\n}";

        private const string FieldMistakeCode =
            "public class Health : MonoBehaviour\n{\n    [Save] public int current = 70;\n\n    void Start()\n    {\n        current = 100; // runs after the restore and throws the loaded value away\n    }\n}";

        private const string SavableGoodCode =
            "public class Player : ISavable<PlayerData>\n{\n    public string playerName;\n\n    public PlayerData CaptureData()\n    {\n        return new PlayerData { playerName = playerName };\n    }\n\n    public void RestoreData(PlayerData _loadedData)\n    {\n        playerName = _loadedData.playerName;\n    }\n}";

        private const string SavableMistakeCode =
            "public class Stash\n{\n    // Vector3 keys are written as text and cannot be read back.\n    [Save] public Dictionary<Vector3, int> coins;\n}";

        private const string UpgradeGoodCode =
            "public class NameUpgradeStep : UpgradeStep<Player>\n{\n    public override int FromDataVersion\n    {\n        get { return 1; }\n    }\n\n    public override string Upgrade(string _json)\n    {\n        return _json.Replace(\"\\\"name\\\"\", \"\\\"playerName\\\"\");\n    }\n}";

        private const string UpgradeMistakeCode =
            "public class Player\n{\n    // Renamed from name, but no UpgradeStep was added.\n    [Save] public string playerName;\n}";

        public static IList<DocsTryItLesson> All()
        {
            return new List<DocsTryItLesson>
            {
                new DocsTryItLesson("[Save] field",
                    "Put [Save] on a field. The save system writes it to the file and puts the value back before Start runs.",
                    "Start sets the field to its new-game value. Start runs after the restore, so it throws away the loaded value.",
                    FieldGoodCode, FieldMistakeCode,
                    RunSaveField),
                new DocsTryItLesson("ISavable",
                    "Your data is not plain fields, so ISavable converts it to plain fields on the way in and back on the way out.",
                    "A dictionary keyed by Vector3 is saved as text keys. The file is written, but it cannot be read back into the dictionary.",
                    SavableGoodCode, SavableMistakeCode,
                    RunSavable),
                new DocsTryItLesson("UpgradeStep",
                    "The class changed: field \"name\" became \"playerName\". An UpgradeStep from data version 1 renames it in old files.",
                    "The class changed, but no UpgradeStep was written. The old file cannot be upgraded.",
                    UpgradeGoodCode, UpgradeMistakeCode,
                    RunUpgrade)
            };
        }

        private static DocsTryItOutcome RunSaveField(bool _isMistake)
        {
            SaveSystemTryItFolder folder = new SaveSystemTryItFolder();
            SaveJson json = new SaveJson(SaveFileFormat.Readable);
            string text;
            json.TrySerialize(new TryItHealth(), out text);
            folder.Write(SaveSystemTryItFolder.FileKey, text);
            TryItHealth loaded;
            json.TryDeserialize(folder.Read(SaveSystemTryItFolder.FileKey), out loaded);
            List<string> log = new List<string> { "Wrote " + folder.DisplayName(SaveSystemTryItFolder.FileKey) + " (" + text.Length + " characters).", "Restore: current = " + loaded.current };
            if (_isMistake)
            {
                loaded.current = 100;
                log.Add("Start: current = 100");
                return Outcome(false, "Lost: the file holds 70, but the game ended with 100.", log, folder, text);
            }
            return Outcome(true, "Kept: the game ended with current = " + loaded.current + ", the saved value.", log, folder, text);
        }

        private static DocsTryItOutcome RunSavable(bool _isMistake)
        {
            SaveSystemTryItFolder folder = new SaveSystemTryItFolder();
            SaveJson json = new SaveJson(SaveFileFormat.Readable);
            string text;
            if (_isMistake)
            {
                json.TrySerialize(new TryItStashByPlace(), out text);
                folder.Write(SaveSystemTryItFolder.FileKey, text);
                TryItStashByPlace loadedStash;
                bool wasRead = json.TryDeserialize(folder.Read(SaveSystemTryItFolder.FileKey), out loadedStash);
                List<string> mistakeLog = new List<string> { "Wrote " + folder.DisplayName(SaveSystemTryItFolder.FileKey) + ".", "Read back: " + (wasRead ? "worked" : "failed") };
                return Outcome(wasRead, wasRead ? "The file read back." : "Could not read it back: the Vector3 key became text.", mistakeLog, folder, text);
            }
            TryItPlayer player = new TryItPlayer { playerName = "Ann" };
            json.TrySerialize(player, out text);
            folder.Write(SaveSystemTryItFolder.FileKey, text);
            TryItPlayer loaded;
            json.TryDeserialize(folder.Read(SaveSystemTryItFolder.FileKey), out loaded);
            List<string> log = new List<string> { "Wrote " + folder.DisplayName(SaveSystemTryItFolder.FileKey) + ".", "Read back: playerName = " + loaded.playerName };
            return Outcome(true, "Saved and loaded: playerName = " + loaded.playerName + ".", log, folder, text);
        }

        private static DocsTryItOutcome RunUpgrade(bool _isMistake)
        {
            SaveSystemTryItFolder folder = new SaveSystemTryItFolder();
            string oldText = "{\n  \"name\": \"Ann\"\n}";
            folder.Write(SaveSystemTryItFolder.FileKey, oldText);
            List<IUpgradeStep> steps = new List<IUpgradeStep>();
            if (!_isMistake)
            {
                steps.Add(new TryItNameUpgradeStep());
            }
            UpgradeChain chain = new UpgradeChain(steps);
            string upgradedText;
            UpgradeFailure failure;
            bool worked = chain.TryRun(folder.Read(SaveSystemTryItFolder.FileKey), 1, 2, out upgradedText, out failure);
            List<string> log = new List<string> { "Read " + folder.DisplayName(SaveSystemTryItFolder.FileKey) + " at data version 1." };
            if (!worked)
            {
                log.Add("The file stays as it was: " + failure.Describe("data version") + ".");
                return Outcome(false, "Not upgraded: the old file would not load.", log, folder, oldText);
            }
            folder.Write(SaveSystemTryItFolder.FileKey, upgradedText);
            log.Add("Upgrade step from data version 1 ran.");
            return Outcome(true, "Upgraded to data version 2.", log, folder, upgradedText);
        }

        private static DocsTryItOutcome Outcome(bool _succeeded, string _result, List<string> _log, SaveSystemTryItFolder _folder, string _fileText)
        {
            return new DocsTryItOutcome(_succeeded, _result, _log, _folder.DisplayName(SaveSystemTryItFolder.FileKey), _fileText);
        }
    }
}
