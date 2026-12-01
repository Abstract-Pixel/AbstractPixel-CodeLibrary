using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    // Every warning and error goes through SaveLog. The messages are written inline at each call, so this test reads
    // the module's scripts and checks the shape of each one: it starts with [SaveSystem], names the object or file it
    // is about, and ends with what to do. Messages built by a helper (a variable instead of text) are covered by the
    // tests of that helper.
    public class SaveLogMessageTests
    {
        // The text of one call: from the opening quote to the closing quote before the (optional context and) bracket.
        static readonly Regex Call = new Regex(@"SaveLog\.(Error|Warning)\(\$?""(?<text>.*?)""\s*(,[^;]*)?\);", RegexOptions.Compiled);

        static readonly Regex FixSentence = new Regex(
            @"(^|[.;:}] |, |\] )(Use|Select|Pick|Check|Rename|Open|Call|Delete|Raise|Fix|Update|Load|Report|Give|Create|Pass|Remove|Move|Add|Run|Reinstall|Set|Press|Make|Try|Change|Save|Wait|If )",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        [Test]
        public void EveryWarningAndError_StartsWithSaveSystem_NamesWhatItIsAbout_AndSaysHowToFixIt()
        {
            List<string> broken = new List<string>();
            int checkedCount = 0;
            foreach (string path in ScriptPaths())
            {
                foreach (Match match in Call.Matches(File.ReadAllText(path)))
                {
                    string text = match.Groups["text"].Value;
                    checkedCount++;
                    string problem = ProblemWith(text);
                    if (problem != null)
                    {
                        broken.Add($"{Path.GetFileName(path)}: {problem}: {text}");
                    }
                }
            }

            Assert.Greater(checkedCount, 30, "The test found too few messages to be reading the scripts right.");
            Assert.IsEmpty(broken, "Messages that break the error pattern:\n" + string.Join("\n", broken));
        }

        [Test]
        public void TheShapeCheck_CatchesAMessageWithNoFix()
        {
            Assert.IsNotNull(ProblemWith("[SaveSystem] Something failed for '{name}'."));
            Assert.IsNull(ProblemWith("[SaveSystem] Something failed for '{name}'. Check the name."));
        }

        static string ProblemWith(string text)
        {
            // A message that starts with {problem} carries the [SaveSystem] tag from the rule that wrote the problem.
            if (!text.StartsWith("[SaveSystem]") && !text.StartsWith("{problem}"))
            {
                return "does not start with [SaveSystem]";
            }
            bool namesSomething = text.Contains("'") || text.Contains("{") || text.Contains("config");
            if (!namesSomething)
            {
                return "does not name the object or file";
            }
            // These placeholders hold a sentence written at the call sites in the same script, each ending in a fix.
            if (text.Contains("{consequence}") || text.Contains("{reason}") || text.Contains("{problem}"))
            {
                return null;
            }
            return FixSentence.IsMatch(text) ? null : "does not say how to fix it";
        }

        static IEnumerable<string> ScriptPaths()
        {
            string moduleRoot = Path.Combine(PackageRoot(), "Modules", "SaveSystem");
            foreach (string folder in new[] { "Runtime", "Editor" })
            {
                foreach (string path in Directory.GetFiles(Path.Combine(moduleRoot, folder), "*.cs", SearchOption.AllDirectories))
                {
                    yield return path;
                }
            }
        }

        static string PackageRoot()
        {
            UnityEditor.PackageManager.PackageInfo package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(SaveActions).Assembly);
            return package.resolvedPath;
        }
    }
}
