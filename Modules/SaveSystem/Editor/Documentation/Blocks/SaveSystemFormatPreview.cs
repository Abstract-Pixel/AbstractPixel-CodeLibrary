using System.Collections.Generic;
using System.Text;
using AbstractPixel.EditorModules.Documentation;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>
    /// The live preview on the "Save file format" page: pick a setting value, pick which setting you mean (Editor or
    /// build), and see the real file text, its size and why. It writes the text with the same serializer the game uses.
    /// </summary>
    internal static class SaveSystemFormatPreview
    {
        private const string OldAutoLabel = "Old Auto";
        private const string ReadableLabel = "Readable";
        private const string CompactLabel = "Compact";

        [System.Serializable]
        private sealed class SampleSave
        {
            public int level = 3;
            public string playerName = "Ann";
            public Vector3 checkpoint = new Vector3(2f, 0f, -4f);
            public List<string> items = new List<string> { "key", "map" };
        }

        public static VisualElement Create()
        {
            List<string> labels = new List<string> { ReadableLabel, CompactLabel, OldAutoLabel };
            return DocsLivePreviewBlock.Create(labels, "Running in a build (off: running in the Editor)", Build);
        }

        private static DocsLivePreview Build(string _choice, bool _isBuild)
        {
            SaveFileFormat format = FormatFor(_choice, _isBuild);
            string text;
            new SaveJson(format).TrySerialize(new SampleSave(), out text);
            string sizeText = "Size: " + Encoding.UTF8.GetByteCount(text) + " bytes, written as " + format + ".";
            return new DocsLivePreview(text, sizeText, ReasonFor(_choice, _isBuild, format));
        }

        // The old Auto value is asked of the config's own rule, not copied here: a stored 0 gives that setting's default.
        private static SaveFileFormat FormatFor(string _choice, bool _isBuild)
        {
            if (_choice == ReadableLabel)
            {
                return SaveFileFormat.Readable;
            }
            if (_choice == CompactLabel)
            {
                return SaveFileFormat.Compact;
            }
            SaveSystemConfigSO config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            SaveFileFormat format = config.GetFileFormat(!_isBuild);
            Object.DestroyImmediate(config);
            return format;
        }

        private static string ReasonFor(string _choice, bool _isBuild, SaveFileFormat _format)
        {
            string place = _isBuild ? "Build File Format (every build, development or release)" : "Editor File Format (the game running in the Editor)";
            if (_choice == OldAutoLabel)
            {
                return "An old config that stored Auto is no longer an error. " + place + " reads it as " + _format + ", that setting's default.";
            }
            return place + " is set to " + _format + ".";
        }
    }
}
