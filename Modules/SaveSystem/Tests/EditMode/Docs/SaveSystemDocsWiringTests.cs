using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.SaveSystem.Documentation;
using AbstractPixel.SaveSystem.Editor;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>Every help button and menu item in the save system opens a page that exists, and every link, anchor and type page on the docs pages resolves.</summary>
    public class SaveSystemDocsWiringTests
    {
        static readonly Regex LinkPattern = new Regex(@"(?<!!)\[[^\]]+\]\(([^)\s]+)\)");
        static readonly Regex MembersPattern = new Regex(@"<!--\s*members\s+(\S+)\s*-->");

        static List<string> AllTopics()
        {
            List<string> topics = new List<string>();
            foreach (string path in SaveSystemDocsModule.Instance.Topics.AllPagePaths())
            {
                topics.Add(SaveSystemDocsModule.Instance.Topics.TopicFor(path));
            }
            return topics;
        }

        static bool Resolves(string topic)
        {
            string page;
            string anchor;
            DocsTopicId.Split(topic, out page, out anchor);
            DocsPage parsed = SaveSystemDocsModule.Instance.Pages.Get(page);
            if (parsed == null)
            {
                return false;
            }
            return anchor.Length == 0 || parsed.HasHeading(anchor);
        }

        [Test]
        public void EveryTopicConstantResolvesToAPageOrHeading()
        {
            List<string> broken = new List<string>();
            foreach (FieldInfo field in typeof(SaveSystemDocTopics).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                string topic = (string)field.GetValue(null);
                if (!Resolves(topic))
                {
                    broken.Add(field.Name + " = " + topic);
                }
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void EveryContentsEntryOpensAPage()
        {
            List<string> broken = new List<string>();
            foreach (DocsContentsEntry entry in SaveSystemDocsModule.Instance.Contents.Flatten())
            {
                if (!Resolves(entry.Topic))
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
            foreach (KeyValuePair<string, string> term in SaveSystemDocsModule.Instance.Contents.TermTopics())
            {
                bool known = SaveSystemDocsModule.Instance.Glossary.Terms.ContainsKey(term.Key);
                if (!known || !Resolves(term.Value))
                {
                    broken.Add(term.Key + " -> " + term.Value);
                }
            }
            CollectionAssert.IsEmpty(broken);
        }

        [Test]
        public void EveryLinkAndAnchorResolves()
        {
            SaveSystemDocsHost host = new SaveSystemDocsHost(_topic => { });
            List<string> broken = new List<string>();
            foreach (string topic in AllTopics())
            {
                string pageText = DocsFiles.Read(SaveSystemDocsModule.Instance.Topics.FileFor(topic));
                string text = Regex.Replace(pageText, @"```[\s\S]*?```|`[^`\n]*`", "");
                foreach (Match link in LinkPattern.Matches(text))
                {
                    string target = link.Groups[1].Value;
                    if (target.StartsWith("http"))
                    {
                        continue;
                    }
                    string resolved = host.TopicOfTarget(target, topic + ".md");
                    if (resolved == null || !Resolves(resolved))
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
            foreach (string topic in AllTopics())
            {
                problems.AddRange(SaveSystemDocsModule.Instance.Pages.Get(topic).Problems);
            }
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void EveryTypePageNamesATypeThatExists()
        {
            List<string> missing = new List<string>();
            foreach (string topic in AllTopics())
            {
                string pageText = DocsFiles.Read(SaveSystemDocsModule.Instance.Topics.FileFor(topic));
                foreach (Match members in MembersPattern.Matches(pageText))
                {
                    if (DocsTypeFinder.FindType(members.Groups[1].Value) == null)
                    {
                        missing.Add(topic + ": " + members.Groups[1].Value);
                    }
                }
            }
            CollectionAssert.IsEmpty(missing);
        }

        [Test]
        public void ApiPageTopicIsLowerCase()
        {
            Assert.AreEqual("api/savetransform", SaveSystemDocTopics.ApiPage("SaveTransform"));
        }
    }
}
