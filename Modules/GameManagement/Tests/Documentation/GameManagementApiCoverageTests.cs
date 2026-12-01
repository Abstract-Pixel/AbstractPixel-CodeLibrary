using System;
using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;
using AbstractPixel.GameManagement.Documentation;
using NUnit.Framework;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>
    /// The API section covers every public type: a new public type with no page fails here, so it cannot be forgotten.
    /// A type is covered when some page under api/ shows its members (a "members" directive naming it).
    /// </summary>
    public class GameManagementApiCoverageTests
    {
        [Test]
        public void EveryPublicRuntimeTypeHasAPage()
        {
            CollectionAssert.IsEmpty(TypesWithoutPage(GameManagementApiTypes.RuntimeTypes(), ApiPageTexts()));
        }

        [Test]
        public void EveryListedEditorTypeHasAPage()
        {
            CollectionAssert.IsEmpty(TypesWithoutPage(GameManagementApiTypes.EditorTypes(), ApiPageTexts()));
        }

        [Test]
        public void EveryTypeThatOwnsAPageHasItsFile()
        {
            List<string> missing = new List<string>();
            List<string> topics = GameManagementDocsPages.AllTopics();
            foreach (Type type in GameManagementApiTypes.AllTypes())
            {
                string topic = GameManagementApiTypes.PagePathOf(type).ToLowerInvariant();
                if (!topics.Contains(topic))
                {
                    missing.Add(topic);
                }
            }
            CollectionAssert.IsEmpty(missing);
        }

        [Test]
        public void EveryPublicMemberHasAComment()
        {
            List<string> missing = new List<string>();
            DocsSource source = GameManagementDocsModule.Instance.Source;
            foreach (Type type in GameManagementApiTypes.AllTypes())
            {
                foreach (DocsMember member in DocsMemberReader.Read(type, source))
                {
                    if (string.IsNullOrWhiteSpace(member.Summary))
                    {
                        missing.Add(type.Name + "." + member.Name);
                    }
                }
            }
            CollectionAssert.IsEmpty(missing, "Each public member needs a /// summary in plain words");
        }

        [Test]
        public void EveryPublicTypeHasAComment()
        {
            List<string> missing = new List<string>();
            DocsSource source = GameManagementDocsModule.Instance.Source;
            foreach (Type type in GameManagementApiTypes.AllTypes())
            {
                string file = source.FileDeclaring(type.Name);
                string summary = file == null ? "" : DocsSource.SummaryAbove(file, type.Name);
                if (string.IsNullOrWhiteSpace(summary))
                {
                    missing.Add(type.Name);
                }
            }
            CollectionAssert.IsEmpty(missing, "Each public type needs a /// summary in plain words");
        }

        [Test]
        public void ThePageCheckNoticesAMissingPage()
        {
            List<Type> types = new List<Type> { typeof(GameStates), typeof(GameStateMachine) };
            string[] pages = { "<!-- members " + typeof(GameStates).FullName + " -->" };
            List<string> missing = TypesWithoutPage(types, pages);
            CollectionAssert.AreEqual(new[] { typeof(GameStateMachine).FullName }, missing);
        }

        private static List<string> TypesWithoutPage(List<Type> _types, IEnumerable<string> _pageTexts)
        {
            List<string> pages = new List<string>(_pageTexts);
            List<string> missing = new List<string>();
            foreach (Type type in _types)
            {
                string directive = "<!-- members " + type.FullName + " -->";
                if (!pages.Exists(_text => _text.Contains(directive)))
                {
                    missing.Add(type.FullName);
                }
            }
            return missing;
        }

        private static List<string> ApiPageTexts()
        {
            List<string> texts = new List<string>();
            foreach (string topic in GameManagementDocsPages.AllTopics())
            {
                if (!topic.StartsWith("api/"))
                {
                    continue;
                }
                // A page deleted a moment ago can still be in the topic index. It has no text, so it counts as missing.
                string text = GameManagementDocsPages.TextOf(topic);
                if (text != null)
                {
                    texts.Add(text);
                }
            }
            return texts;
        }
    }
}
