using System.Collections.Generic;
using System.Text.RegularExpressions;
using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.GameManagement.Documentation;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>
    /// DOCS-QUALITY-BAR rules 1, 2, 3, 9, 10 and 11 as tests over every page, plus a seeded bad page that must fail each rule
    /// (so a rule that stops working is noticed). The word lists live in <see cref="DocsQualityRules"/>.
    /// </summary>
    public class GameManagementDocsQualityTests
    {
        private const string BadPage = "# Bad\n\nWe utilize a seam to register a condition, and this sentence goes on and on with far too many words "
            + "so that no reader could follow it without stopping to breathe at least twice or more.\n\nPress **No Such Button**.\n";

        private static readonly Regex BoldLabel = new Regex(@"\*\*([^*\n]+?)\*\*");
        private static readonly Regex Message = new Regex(@"\*\*The message\.\*\* `([^`]+)`");

        [Test]
        public void Rule1_NoLongSentencesAndNoBannedWords()
        {
            List<string> broken = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                string text = GameManagementDocsPages.TextOf(topic);
                broken.AddRange(Tagged(topic, DocsQualityRules.LongSentences(text)));
                broken.AddRange(Tagged(topic, DocsQualityRules.BannedIn(text)));
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void Rule2_NoInternalWords()
        {
            CollectionAssert.IsEmpty(AcrossPages(DocsQualityRules.InternalIn));
        }

        [Test]
        public void Rule3_NoOldWords()
        {
            CollectionAssert.IsEmpty(AcrossPages(DocsQualityRules.OldIn));
        }

        [Test]
        public void Rule9_EveryQuotedLabelExistsInTheUiSource()
        {
            string source = GameManagementDocsPages.SourceText(false);
            List<string> missing = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                missing.AddRange(Tagged(topic, MissingLabels(GameManagementDocsPages.TextOf(topic), source)));
            }
            CollectionAssert.IsEmpty(missing, "A bold phrase without a final full stop is a button or field label and must exist in the Editor source");
        }

        [Test]
        public void Rule10_EveryQuotedMessageExistsInASourceString()
        {
            string source = GameManagementDocsPages.SourceText(true);
            List<string> missing = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                missing.AddRange(Tagged(topic, MissingMessageParts(GameManagementDocsPages.TextOf(topic), source)));
            }
            CollectionAssert.IsEmpty(missing);
        }

        [Test]
        public void Rule11_EveryCodeBlockStillAppearsInItsScript()
        {
            GameManagementDocsHost host = new GameManagementDocsHost(_topic => { });
            List<string> drifted = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                foreach (DocsBlock block in GameManagementDocsPages.AllBlocks(GameManagementDocsModule.Instance.Pages.Get(topic).Blocks))
                {
                    string sourceName = block.Kind == DocsBlockKind.Code ? DocsCodeBlock.SourceOf(block.Info) : null;
                    if (sourceName != null)
                    {
                        drifted.AddRange(Tagged(topic, DriftedLines(block, host.ResolveSourcePath(sourceName, topic + ".md"))));
                    }
                }
            }
            CollectionAssert.IsEmpty(drifted);
        }

        [Test]
        public void TheSeededBadPageFailsTheWordingAndAccuracyRules()
        {
            Assert.IsNotEmpty(DocsQualityRules.LongSentences(BadPage), "rule 1, length");
            Assert.Contains("utilize", DocsQualityRules.BannedIn(BadPage));
            Assert.Contains("seam", DocsQualityRules.InternalIn(BadPage));
            Assert.Contains("register", DocsQualityRules.OldIn(BadPage));
            Assert.Contains("condition", DocsQualityRules.OldIn(BadPage));
            Assert.Contains("No Such Button", MissingLabels(BadPage, GameManagementDocsPages.SourceText(false)));
            string badMessage = "**The message.** `This text is in no source string anywhere.`";
            Assert.IsNotEmpty(MissingMessageParts(badMessage, GameManagementDocsPages.SourceText(true)));
        }

        private static List<string> AcrossPages(System.Func<string, List<string>> _rule)
        {
            List<string> broken = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                broken.AddRange(Tagged(topic, _rule(GameManagementDocsPages.TextOf(topic))));
            }
            return broken;
        }

        private static List<string> Tagged(string _topic, List<string> _items)
        {
            List<string> tagged = new List<string>();
            foreach (string item in _items)
            {
                tagged.Add(_topic + ": " + item);
            }
            return tagged;
        }

        private static List<string> MissingLabels(string _page, string _source)
        {
            List<string> missing = new List<string>();
            foreach (Match match in BoldLabel.Matches(_page))
            {
                string label = match.Groups[1].Value.Trim();
                bool isLabel = !label.EndsWith(".") && !label.EndsWith(":");
                bool isOnPage = isLabel && !_page.Contains("**" + label + "**:");
                if (isOnPage && !_source.Contains(label))
                {
                    missing.Add(label);
                }
            }
            return missing;
        }

        // A message on the page uses NAME and PARENT for names, and N for a number. Every piece between them must be in a source string.
        private static List<string> MissingMessageParts(string _page, string _source)
        {
            List<string> missing = new List<string>();
            foreach (Match match in Message.Matches(_page))
            {
                string[] parts = Regex.Split(match.Groups[1].Value, @"NAME|PARENT|isn't/aren't|Rank N| slot 1: ");
                foreach (string part in parts)
                {
                    string piece = part.Trim();
                    if (piece.Length > 0 && !_source.Contains(piece))
                    {
                        missing.Add(piece);
                    }
                }
            }
            return missing;
        }

        private static List<string> DriftedLines(DocsBlock _block, string _path)
        {
            List<string> drifted = new List<string>();
            string file = DocsFiles.Read(_path);
            if (file == null)
            {
                drifted.Add("missing script " + _path);
                return drifted;
            }
            string squeezedFile = GameManagementDocsPages.Squeeze(file);
            foreach (string line in _block.Text.Split('\n'))
            {
                string trimmed = line.Trim();
                bool isComment = trimmed.StartsWith("//") || trimmed.Length == 0;
                if (!isComment && !squeezedFile.Contains(GameManagementDocsPages.Squeeze(trimmed)))
                {
                    drifted.Add(trimmed);
                }
            }
            return drifted;
        }
    }
}
