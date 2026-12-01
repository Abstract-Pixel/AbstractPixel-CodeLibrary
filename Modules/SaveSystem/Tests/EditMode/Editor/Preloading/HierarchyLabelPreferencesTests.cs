using AbstractPixel.SaveSystem.Editor;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    public class HierarchyLabelPreferencesTests
    {
        [TestCase("Saved", true, false, true)]
        [TestCase("ChildrenSave", true, false, true)]
        [TestCase("Saved", false, false, false)]
        [TestCase("SetupWrong", false, false, false)]
        [TestCase("SetupWrong", true, true, true)]
        [TestCase("Saved", true, true, false)]
        [TestCase("ChildrenSave", true, true, false)]
        [TestCase("None", true, false, false)]
        public void IsShown_FollowsBothSwitches(string kindName, bool showLabels, bool onlyShowProblems, bool expected)
        {
            HierarchyBadgeKind kind = (HierarchyBadgeKind)System.Enum.Parse(typeof(HierarchyBadgeKind), kindName);
            Assert.AreEqual(expected, HierarchyLabelPreferences.IsBadgeKindShown(kind, showLabels, onlyShowProblems));
        }
    }
}
