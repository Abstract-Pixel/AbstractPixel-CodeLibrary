using NUnit.Framework;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>The type finder: finds a project type by full name, keeps the answer, and says null for a name that is not there.</summary>
    public class DocsTypeFinderTests
    {
        [Test]
        public void FindType_ProjectType_ReturnsIt()
        {
            Assert.AreEqual(typeof(DocsTypeFinder), DocsTypeFinder.FindType(typeof(DocsTypeFinder).FullName));
        }

        [Test]
        public void FindType_AskedTwice_GivesTheSameAnswer()
        {
            string name = typeof(DocsTypeFinder).FullName;
            Assert.AreSame(DocsTypeFinder.FindType(name), DocsTypeFinder.FindType(name));
        }

        [Test]
        public void FindType_UnknownName_ReturnsNullEveryTime()
        {
            Assert.IsNull(DocsTypeFinder.FindType("Not.A.Real.Type"));
            Assert.IsNull(DocsTypeFinder.FindType("Not.A.Real.Type"));
        }
    }
}
