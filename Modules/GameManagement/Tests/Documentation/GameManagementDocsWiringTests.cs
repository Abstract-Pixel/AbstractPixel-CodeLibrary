using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.GameManagement.Documentation;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Every "?" and "Learn more" in Game Management opens a page that exists, and every link and anchor on the pages resolves.</summary>
    public class GameManagementDocsWiringTests
    {
        private static readonly Regex LinkPattern = new Regex(@"(?<!!)\[[^\]]+\]\(([^)\s]+)\)");

        [Test]
        public void EveryTopicConstantResolvesToAPageOrHeading()
        {
            List<string> broken = new List<string>();
            foreach (FieldInfo field in typeof(GameManagementDocTopics).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                string topic = (string)field.GetValue(null);
                if (!GameManagementDocsPages.Resolves(topic))
                {
                    broken.Add(field.Name + " = " + topic);
                }
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void EveryProblemKindHasALearnMoreTopicThatResolves()
        {
            List<string> broken = new List<string>();
            foreach (StateProblemKind kind in Enum.GetValues(typeof(StateProblemKind)))
            {
                string topic = GameManagementDocTopics.ForProblem(kind);
                if (!GameManagementDocsPages.Resolves(topic))
                {
                    broken.Add(kind + " -> " + topic);
                }
            }
            CollectionAssert.IsEmpty(broken, "Add a section to reference/find-a-problem.md for each problem kind");
        }

        [Test]
        public void EveryApiTopicHelperAndTheDailyPageResolve()
        {
            Assert.IsTrue(GameManagementDocsPages.Resolves(GameManagementDocTopics.ApiDailyApi));
            Assert.AreEqual("api/gamestates", GameManagementDocTopics.ApiPage("GameStates"));
        }

        [Test]
        public void EveryContentsEntryOpensAPage()
        {
            List<string> broken = new List<string>();
            foreach (DocsContentsEntry entry in GameManagementDocsModule.Instance.Contents.Flatten())
            {
                if (!GameManagementDocsPages.Resolves(entry.Topic))
                {
                    broken.Add(entry.Title + " -> " + entry.Topic);
                }
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void EveryTermNamesAGlossaryTermAndOpensAPage()
        {
            List<string> broken = new List<string>();
            foreach (KeyValuePair<string, string> term in GameManagementDocsModule.Instance.Contents.TermTopics())
            {
                bool known = GameManagementDocsModule.Instance.Glossary.Terms.ContainsKey(term.Key);
                if (!known || !GameManagementDocsPages.Resolves(term.Value))
                {
                    broken.Add(term.Key + " -> " + term.Value);
                }
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void EveryLinkAndAnchorResolves()
        {
            GameManagementDocsHost host = new GameManagementDocsHost(_topic => { });
            List<string> broken = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                string pageText = GameManagementDocsPages.TextOf(topic);
                if (pageText == null)
                {
                    broken.Add(topic + ": page has no text (deleted a moment ago?)");
                    continue;
                }
                string text = Regex.Replace(pageText, @"```[\s\S]*?```|`[^`\n]*`", "");
                foreach (Match link in LinkPattern.Matches(text))
                {
                    string target = link.Groups[1].Value;
                    if (target.StartsWith("http"))
                    {
                        continue;
                    }
                    string resolved = host.TopicOfTarget(target, topic + ".md");
                    if (resolved == null || !GameManagementDocsPages.Resolves(resolved))
                    {
                        broken.Add(topic + ": " + target);
                    }
                }
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void EveryPageParsesWithNoProblem()
        {
            List<string> problems = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                problems.AddRange(GameManagementDocsModule.Instance.Pages.Get(topic).Problems);
            }
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThePagesIncludeBothSeparateGuidePagesAndTheApiSection()
        {
            List<string> topics = GameManagementDocsPages.AllTopics();
            CollectionAssert.IsSubsetOf(new[] { "guide/requesters", "guide/reactors", "api/daily-api" }, topics);
        }
    }
}
