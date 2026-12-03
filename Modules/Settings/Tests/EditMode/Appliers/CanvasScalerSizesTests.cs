using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Settings.Tests
{
    internal class CanvasScalerSizesTests
    {
        private GameObject parent;

        [TearDown]
        public void DestroyParent()
        {
            Object.DestroyImmediate(parent);
        }

        // Bug B1: a canvas spawned under an existing object kept its designed size.
        [Test]
        public void SpawnedChildCanvasScales()
        {
            parent = new GameObject("Existing Parent");
            CanvasScalerSizes sizes = new CanvasScalerSizes();
            sizes.ApplyToAll(1.25f);

            GameObject spawned = new GameObject("Spawned Canvas", typeof(Canvas), typeof(CanvasScaler));
            spawned.transform.SetParent(parent.transform);
            spawned.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = spawned.GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(1000f, 500f);
            sizes.ApplyToSpawned(1.25f);

            Assert.AreEqual(new Vector2(800f, 400f), scaler.referenceResolution);
        }
    }
}
