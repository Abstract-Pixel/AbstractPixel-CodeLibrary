using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>The real world reader: which input maps are on, read from the input source the sink uses.</summary>
    public class UnityWatchdogWorldTests
    {
        private InputActionAsset asset;
        private InputActionMap gameplay;
        private InputActionMap menu;

        [SetUp]
        public void SetUp()
        {
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            gameplay = asset.AddActionMap("Gameplay");
            menu = asset.AddActionMap("Menu");
            // A map with no action never reports itself as enabled, so each gets one.
            gameplay.AddAction("Move");
            menu.AddAction("Click");
        }

        [TearDown]
        public void TearDown()
        {
            asset.Disable();
            Object.DestroyImmediate(asset);
        }

        private UnityWatchdogWorld WorldWith(IInputSource _source)
        {
            return new UnityWatchdogWorld(new UnityEffectSink(new FieldTimeScaleTarget(), _source));
        }

        [Test]
        public void MapsMatchWhenExactlyTheWantedOnesAreOn()
        {
            UnityWatchdogWorld world = WorldWith(new InputActionAssetSource(asset));
            gameplay.Enable();
            menu.Disable();

            Assert.AreEqual(true, world.AreOnlyTheseMapsEnabled(new[] { gameplay }));
            Assert.AreEqual("Gameplay", world.DescribeEnabledMaps());
        }

        [Test]
        public void MapsDifferWhenAScriptTurnsAnotherMapOnOrAWantedOneOff()
        {
            UnityWatchdogWorld world = WorldWith(new InputActionAssetSource(asset));
            gameplay.Enable();
            menu.Enable();
            Assert.AreEqual(false, world.AreOnlyTheseMapsEnabled(new[] { gameplay }));

            gameplay.Disable();
            menu.Disable();
            Assert.AreEqual(false, world.AreOnlyTheseMapsEnabled(new[] { gameplay }));
            Assert.AreEqual("none", world.DescribeEnabledMaps());
        }

        [Test]
        public void WithNoReadableInputSourceMapsAreNotWatched()
        {
            Assert.IsNull(WorldWith(null).AreOnlyTheseMapsEnabled(new[] { gameplay }));
        }
    }
}
