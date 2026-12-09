using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Compilation;
using Assembly = System.Reflection.Assembly;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    public class DocsEngineBoundaryTests
    {
        private const string EngineAssembly = "AbstractPixel.EditorModules.Documentation";

        [Test]
        public void TheEngineAssemblyReferencesNoModuleAssembly()
        {
            List<string> offenders = new List<string>();
            foreach (AssemblyName reference in typeof(DocsRenderer).Assembly.GetReferencedAssemblies())
            {
                if (IsModuleAssembly(reference.Name))
                {
                    offenders.Add(reference.Name);
                }
            }
            string asmdef = File.ReadAllText(FileUtil.GetPhysicalPath(DocsEngineFiles.Root + EngineAssembly + ".asmdef"));
            foreach (Match quoted in Regex.Matches(asmdef, "\"(AbstractPixel\\.[^\"]+)\""))
            {
                if (IsModuleAssembly(quoted.Groups[1].Value))
                {
                    offenders.Add("asmdef: " + quoted.Groups[1].Value);
                }
            }
            CollectionAssert.IsEmpty(offenders);
        }

        [Test]
        public void NoEngineCodeNamesASceneType()
        {
            HashSet<string> sceneTypes = SceneTypeNames();
            Assert.Greater(sceneTypes.Count, 50, "the scene assemblies were not found, so this test proves nothing");
            List<string> offenders = new List<string>();
            string root = FileUtil.GetPhysicalPath(DocsEngineFiles.Root.TrimEnd('/'));
            foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                if (file.Replace('\\', '/').Contains("/Tests/"))
                {
                    continue;
                }
                foreach (Match word in Regex.Matches(File.ReadAllText(file), "[A-Za-z_][A-Za-z0-9_]*"))
                {
                    if (sceneTypes.Contains(word.Value))
                    {
                        offenders.Add(Path.GetFileName(file) + ": " + word.Value);
                    }
                }
            }
            CollectionAssert.IsEmpty(offenders);
        }

        // The scene module's name must not sit inside a string either (a log line, a prefs key, a tooltip): those reach
        // the user or the saved settings of another module. Unity's own scene words stay allowed (see below).
        [Test]
        public void NoEngineStringNamesTheSceneModule()
        {
            List<string> offenders = new List<string>();
            string root = FileUtil.GetPhysicalPath(DocsEngineFiles.Root.TrimEnd('/'));
            foreach (string file in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                string path = file.Replace('\\', '/');
                // DocsLocate draws buttons for a Unity scene and its objects, DocsPlayStopRow names the scene Play runs, and DocsIcons names Unity icons: Unity's scene words, not the module's.
                bool isAllowed = path.Contains("/Tests/") || path.EndsWith("/DocsLocate.cs") || path.EndsWith("/DocsLocateInScene.cs") || path.EndsWith("/DocsIcons.cs") || path.EndsWith("/DocsPlayStopRow.cs");
                if (isAllowed)
                {
                    continue;
                }
                foreach (string line in File.ReadAllLines(file))
                {
                    if (line.TrimStart().StartsWith("//"))
                    {
                        continue;
                    }
                    foreach (Match literal in Regex.Matches(line, "\"(?:[^\"\\\\\\r\\n]|\\\\.)*\""))
                    {
                        // "UnityEngine.SceneManagement." is Unity's namespace, searched to colour type names.
                        string text = literal.Value.Replace("UnityEngine.SceneManagement.", "");
                        if (Regex.IsMatch(text, "scene", RegexOptions.IgnoreCase))
                        {
                            offenders.Add(Path.GetFileName(file) + ": " + literal.Value);
                        }
                    }
                }
            }
            CollectionAssert.IsEmpty(offenders);
        }

        private static bool IsModuleAssembly(string _name)
        {
            string path = CompilationPipeline.GetAssemblyDefinitionFilePathFromAssemblyName(_name);
            return path != null && path.Contains("com.abstractpixel.library/Modules/");
        }

        private static IEnumerable<Assembly> LoadedAssemblies()
        {
#if UNITY_6000_7_OR_NEWER
            // AppDomain can still list assemblies Unity has unloaded; this one can't.
            return UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
#else
            return AppDomain.CurrentDomain.GetAssemblies();
#endif
        }

        // Type names declared by the scene module's runtime and editor assemblies.
        private static HashSet<string> SceneTypeNames()
        {
            HashSet<string> names = new HashSet<string>();
            foreach (Assembly assembly in LoadedAssemblies())
            {
                string name = assembly.GetName().Name;
                bool isScene = name.StartsWith("AbstractPixel.SceneManag") && !name.Contains("Tests") && !name.Contains("Samples");
                if (!isScene)
                {
                    continue;
                }
                foreach (Type type in assembly.GetTypes())
                {
                    // A nested type is only reached through its owner, and its short name is often an everyday word.
                    if (!type.IsNested)
                    {
                        names.Add(type.Name.Split('`')[0]);
                    }
                }
            }
            return names;
        }
    }
}
