using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Compilation;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Lets the volume Settings find BroAudio when it was imported into Assets (for example from the Asset Store).
    /// The asmdef version defines only see packages, so for an Assets copy this adds the same define to the project's
    /// scripting define symbols. A package copy needs nothing, and the define is taken out again when BroAudio goes.
    /// </summary>
    internal static class BroAudioDefine
    {
        internal const string DEFINE = "ABSTRACTPIXEL_BROAUDIO";
        private const string BROAUDIO_ASSEMBLY = "BroAudio";

        private static readonly NamedBuildTarget[] TARGETS =
        {
            NamedBuildTarget.Standalone,
            NamedBuildTarget.Server,
            NamedBuildTarget.Android,
            NamedBuildTarget.iOS,
            NamedBuildTarget.WebGL
        };

        [InitializeOnLoadMethod]
        private static void CheckAfterReload()
        {
            // Changing define symbols recompiles, so wait until Unity has finished loading.
            EditorApplication.delayCall += Refresh;
        }

        /// <summary>True when BroAudio's scripts are in the Assets folder, where the asmdef version define cannot see them.</summary>
        internal static bool NeedsDefine(IEnumerable<string> broAudioSourceFiles)
        {
            foreach (string sourceFile in broAudioSourceFiles)
            {
                return sourceFile.StartsWith("Assets/", StringComparison.Ordinal);
            }
            return false;
        }

        /// <summary>The define symbols with our define added once, or taken out.</summary>
        internal static string WithDefine(string symbols, bool wanted)
        {
            List<string> kept = new List<string>();
            foreach (string symbol in symbols.Split(';'))
            {
                if (symbol.Length > 0 && symbol != DEFINE)
                {
                    kept.Add(symbol);
                }
            }
            if (wanted)
            {
                kept.Add(DEFINE);
            }
            return string.Join(";", kept);
        }

        private static void Refresh()
        {
            if (EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            bool wanted = NeedsDefine(BroAudioSourceFiles());
            foreach (NamedBuildTarget target in TARGETS)
            {
                string current = PlayerSettings.GetScriptingDefineSymbols(target);
                string updated = WithDefine(current, wanted);
                if (updated != current)
                {
                    PlayerSettings.SetScriptingDefineSymbols(target, updated);
                }
            }
        }

        private static string[] BroAudioSourceFiles()
        {
            foreach (UnityEditor.Compilation.Assembly assembly in CompilationPipeline.GetAssemblies(AssembliesType.Editor))
            {
                if (assembly.name == BROAUDIO_ASSEMBLY)
                {
                    return assembly.sourceFiles;
                }
            }
            return new string[0];
        }
    }
}
