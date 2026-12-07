using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor.PackageManager;
using AbstractPixel.Settings.Editor;

namespace AbstractPixel.Settings.Tests
{
    /// <summary>
    /// The API section of the Settings docs covers every important type, every page in it exists, its links lead
    /// somewhere, and its code examples compile (each one must also be a script in ApiExamples/).
    /// A type counts as covered when some page under api/ shows its members (a "members" directive naming it).
    /// </summary>
    [Serializable]
    public class SettingsApiCoverageTests
    {
        private const string PAGES_FOLDER = "Modules/Settings/Editor/Documentation/Pages/";
        private const string EXAMPLES_FOLDER = "Modules/Settings/Tests/EditMode/Documentation/ApiExamples/";

        // The types the API section must cover. A new important type goes here and gets a page.
        private static readonly string[] ImportantTypes =
        {
            "AbstractPixel.Settings.SettingsActions",
            "AbstractPixel.Settings.SettingsRegistry",
            "AbstractPixel.Settings.BaseSetting`1",
            "AbstractPixel.Settings.BoolSetting",
            "AbstractPixel.Settings.FloatSliderSetting",
            "AbstractPixel.Settings.IntSliderSetting",
            "AbstractPixel.Settings.OptionsSetting`1",
            "AbstractPixel.Settings.SettingApplier`1",
            "AbstractPixel.Settings.GraphicsPresetSetting",
            "AbstractPixel.Settings.UpscalerSetting",
            "AbstractPixel.Settings.UpscalerQualitySetting",
            "AbstractPixel.Settings.RenderScaleSetting",
            "AbstractPixel.Settings.ResolutionSetting",
            "AbstractPixel.Settings.ScreenModeSetting",
            "AbstractPixel.Settings.BrightnessSetting",
            "AbstractPixel.Settings.SettingsVolume",
            "AbstractPixel.Settings.AudioVolumeSetting",
            "AbstractPixel.Settings.MasterVolumeSetting",
            "AbstractPixel.Settings.FpsCounterSetting",
            "AbstractPixel.Settings.UIScaleSetting",
            "AbstractPixel.Settings.SettingsMenuRows",
            "AbstractPixel.Settings.TabController",
            "AbstractPixel.Settings.TabPanel",
            "AbstractPixel.Settings.DeviceFamilyVisibilityToggler",
            "AbstractPixel.Settings.Editor.SettingsPageProvider",
            "AbstractPixel.Settings.Editor.SettingsRegistryEditing",
            "AbstractPixel.Settings.Editor.SceneSetupRunner",
            "AbstractPixel.Settings.Editor.MakeCopyWindow",
            "AbstractPixel.Settings.ISettingDependencyRule",
            "AbstractPixel.Settings.SettingsDTO",
            "AbstractPixel.Settings.SettingsStartup",
            "AbstractPixel.Settings.UrpAssetPlayModeGuard"
        };

        [Test]
        public void ImportantTypesExist()
        {
            List<string> missing = new List<string>();
            foreach (string typeName in ImportantTypes)
            {
                if (FindType(typeName) == null)
                {
                    missing.Add(typeName);
                }
            }
            CollectionAssert.IsEmpty(missing, "These types were renamed or removed: update the list and their API page");
        }

        [Test]
        public void ImportantTypesHavePages()
        {
            CollectionAssert.IsEmpty(TypesWithoutPage(ImportantTypes, ApiPageTexts()));
        }

        [Test]
        public void MembersNameRealTypes()
        {
            List<string> unknown = new List<string>();
            foreach (string text in ApiPageTexts())
            {
                foreach (Match directive in Regex.Matches(text, @"<!-- members (\S+) -->"))
                {
                    if (FindType(directive.Groups[1].Value) == null)
                    {
                        unknown.Add(directive.Groups[1].Value);
                    }
                }
            }
            CollectionAssert.IsEmpty(unknown);
        }

        [Test]
        public void ContentsPagesExist()
        {
            string contents = File.ReadAllText(PagesRoot() + "Contents.md");
            List<string> missing = new List<string>();
            foreach (Match link in Regex.Matches(contents, @"\]\((api/[^)]+\.md)\)"))
            {
                if (!File.Exists(PagesRoot() + link.Groups[1].Value))
                {
                    missing.Add(link.Groups[1].Value);
                }
            }
            CollectionAssert.IsEmpty(missing);
            Assert.AreEqual(Directory.GetFiles(ApiFolder(), "*.md").Length, Regex.Matches(contents, @"\]\(api/").Count, "Every API page is in the Contents once");
        }

        [Test]
        public void ApiLinksResolve()
        {
            List<string> broken = new List<string>();
            foreach (string file in Directory.GetFiles(ApiFolder(), "*.md"))
            {
                foreach (Match link in Regex.Matches(File.ReadAllText(file), @"\]\(([^)#]+\.md)(#[^)]+)?\)"))
                {
                    string target = Path.GetFullPath(Path.Combine(ApiFolder(), link.Groups[1].Value));
                    string anchor = link.Groups[2].Value.TrimStart('#');
                    if (!File.Exists(target) || (anchor.Length > 0 && !HasHeading(File.ReadAllText(target), anchor)))
                    {
                        broken.Add(Path.GetFileName(file) + " -> " + link.Groups[1].Value + link.Groups[2].Value);
                    }
                }
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void ExamplesAreCompiled()
        {
            string compiled = CompiledExamples();
            List<string> missing = new List<string>();
            foreach (string file in Directory.GetFiles(ApiFolder(), "*.md"))
            {
                foreach (Match block in Regex.Matches(File.ReadAllText(file), @"```csharp\n(.*?)```", RegexOptions.Singleline))
                {
                    if (!compiled.Contains(WithoutUsings(block.Groups[1].Value)))
                    {
                        missing.Add(Path.GetFileName(file));
                    }
                }
            }
            CollectionAssert.IsEmpty(missing, "Copy the page's example into a script in ApiExamples/ so it is compiled");
        }

        [Test]
        public void CheckFindsMissingPage()
        {
            string[] types = { "AbstractPixel.Settings.BoolSetting", "AbstractPixel.Settings.TabPanel" };
            string[] pages = { "<!-- members AbstractPixel.Settings.BoolSetting -->" };
            CollectionAssert.AreEqual(new[] { "AbstractPixel.Settings.TabPanel" }, TypesWithoutPage(types, pages));
        }

        private static List<string> TypesWithoutPage(IEnumerable<string> _types, IEnumerable<string> _pageTexts)
        {
            List<string> pages = new List<string>(_pageTexts);
            List<string> missing = new List<string>();
            foreach (string typeName in _types)
            {
                string directive = "<!-- members " + typeName + " -->";
                if (!pages.Exists(_text => _text.Contains(directive)))
                {
                    missing.Add(typeName);
                }
            }
            return missing;
        }

        private static Type FindType(string _fullName)
        {
            // The documented types live in the Settings runtime and Editor assemblies only.
            System.Reflection.Assembly[] settingsAssemblies = { typeof(SettingsActions).Assembly, typeof(SettingsDocTopics).Assembly };
            foreach (System.Reflection.Assembly assembly in settingsAssemblies)
            {
                Type type = assembly.GetType(_fullName, false);
                if (type != null)
                {
                    return type;
                }
            }
            return null;
        }

        private static string CompiledExamples()
        {
            List<string> scripts = new List<string>();
            foreach (string file in Directory.GetFiles(PackageRoot() + EXAMPLES_FOLDER, "*.cs", SearchOption.AllDirectories))
            {
                scripts.Add(WithoutUsings(File.ReadAllText(file)));
            }
            return string.Join("\n", scripts);
        }

        // Compares code by its lines only, so line endings, indents and the "using" lines a page shows do not matter.
        private static string WithoutUsings(string _code)
        {
            List<string> lines = new List<string>();
            foreach (string line in _code.Replace("\r", "").Split('\n'))
            {
                string trimmed = line.Trim();
                if (trimmed.Length > 0 && !trimmed.StartsWith("using "))
                {
                    lines.Add(trimmed);
                }
            }
            return string.Join("\n", lines);
        }

        private static bool HasHeading(string _pageText, string _anchor)
        {
            foreach (Match heading in Regex.Matches(_pageText, @"^#{1,6}\s+(.*)$", RegexOptions.Multiline))
            {
                string withoutComment = Regex.Replace(heading.Groups[1].Value, "<!--.*?-->", "").Trim().ToLowerInvariant();
                if (Regex.Replace(withoutComment, @"[^\w\- ]", "").Replace(" ", "-") == _anchor)
                {
                    return true;
                }
            }
            return false;
        }

        private static List<string> ApiPageTexts()
        {
            List<string> texts = new List<string>();
            foreach (string file in Directory.GetFiles(ApiFolder(), "*.md"))
            {
                texts.Add(File.ReadAllText(file));
            }
            return texts;
        }

        private static string ApiFolder()
        {
            return PagesRoot() + "api/";
        }

        private static string PagesRoot()
        {
            return PackageRoot() + PAGES_FOLDER;
        }

        private static string PackageRoot()
        {
            PackageInfo package = PackageInfo.FindForAssembly(typeof(SettingsDocTopics).Assembly);
            return package.resolvedPath.Replace('\\', '/') + "/";
        }
    }
}
