using System.Linq;
using AbstractPixel.GameManagement.Debugging;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F24: a build that fails or is cancelled never runs the post step, so the assets must still leave Preloaded Assets.</summary>
    public class DebuggerPreloadCleanupTests
    {
        private Object[] original;
        private DebuggerOverlayAssets leftover;

        [SetUp]
        public void SetUp()
        {
            original = PlayerSettings.GetPreloadedAssets();
            leftover = ScriptableObject.CreateInstance<DebuggerOverlayAssets>();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerSettings.SetPreloadedAssets(original);
            Object.DestroyImmediate(leftover);
        }

        [Test]
        public void LeftoverDebuggerAssetsAreRemovedAndOtherPreloadedAssetsStay()
        {
            PlayerSettings.SetPreloadedAssets(original.Append(leftover).ToArray());
            Assert.IsTrue(PlayerSettings.GetPreloadedAssets().Any(_item => _item is DebuggerOverlayAssets));

            DebuggerPreloadCleanup.RemoveLeftovers();

            Object[] after = PlayerSettings.GetPreloadedAssets();
            Assert.IsFalse(after.Any(_item => _item is DebuggerOverlayAssets));
            CollectionAssert.AreEqual(original, after);
        }

        [Test]
        public void CleaningWithNothingToRemoveChangesNothing()
        {
            DebuggerPreloadCleanup.RemoveLeftovers();

            CollectionAssert.AreEqual(original, PlayerSettings.GetPreloadedAssets());
        }

        [Test]
        public void TheFilterKeepsEverythingThatIsNotTheDebuggerAssets()
        {
            Object other = ScriptableObject.CreateInstance<ScriptableObject>();

            Object[] kept = DebuggerPreloadCleanup.WithoutDebuggerAssets(new Object[] { other, leftover });

            CollectionAssert.AreEqual(new Object[] { other }, kept);
            Object.DestroyImmediate(other);
        }
    }
}
