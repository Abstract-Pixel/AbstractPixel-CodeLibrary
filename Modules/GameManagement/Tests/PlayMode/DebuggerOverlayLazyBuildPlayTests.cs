using System.Collections;
using AbstractPixel.GameManagement.Debugging;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.PlayModeTests
{
    /// <summary>F28 in a real Play session: the overlay exists from the first scene but builds no UI until it is first shown.</summary>
    public class DebuggerOverlayLazyBuildPlayTests
    {
        [UnityTest]
        public IEnumerator F28_NoUiIsBuiltUntilTheOverlayIsFirstShown()
        {
            yield return null;
            DebuggerOverlay overlay = DebuggerOverlay.Instance;
            Assert.IsNotNull(overlay, "The overlay object should exist after the first scene loaded.");
            Assert.IsFalse(overlay.HasBuiltView, "The overlay built its UI before anyone asked to see it.");
            Assert.IsNull(overlay.GetComponent<UIDocument>(), "The overlay made a UI document before anyone asked to see it.");
            Assert.IsFalse(overlay.IsShown);

            overlay.SetShown(true);
            yield return null;

            Assert.IsTrue(overlay.HasBuiltView);
            Assert.IsTrue(overlay.IsShown);
            Assert.IsNotNull(overlay.GetComponent<UIDocument>());

            overlay.SetShown(false);
            yield return null;

            Assert.IsFalse(overlay.IsShown);
            Assert.IsTrue(overlay.HasBuiltView, "Hiding keeps the built UI, so the next show costs nothing.");
        }
    }
}
