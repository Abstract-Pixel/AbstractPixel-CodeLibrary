using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>F06: one unbound or deleted input action must never turn every input map off.</summary>
    public class InputReferenceTests
    {
        private InputActionAsset asset;
        private InputActionMap driving;
        private InputActionMap menu;
        private StateSO play;
        private InputActionReference goodReference;
        private InputActionReference deletedReference;
        private int warningCount;

        [SetUp]
        public void SetUp()
        {
            asset = ScriptableObject.CreateInstance<InputActionAsset>();
            driving = asset.AddActionMap("Driving");
            driving.AddAction("Steer");
            menu = asset.AddActionMap("Menu");
            menu.AddAction("Back");

            goodReference = InputActionReference.Create(driving.FindAction("Steer"));
            // A reference whose action was deleted from its asset has no action any more.
            deletedReference = ScriptableObject.CreateInstance<InputActionReference>();

            play = ScriptableObject.CreateInstance<StateSO>();
            play.name = "Play";
            play.Effects = new StateEffectSettings { InputSource = StateEffectSource.Own };

            warningCount = 0;
            Application.logMessageReceived += CountWarning;
        }

        [TearDown]
        public void TearDown()
        {
            Application.logMessageReceived -= CountWarning;
            asset.Disable();
            Object.DestroyImmediate(goodReference);
            Object.DestroyImmediate(deletedReference);
            Object.DestroyImmediate(play);
            Object.DestroyImmediate(asset);
        }

        private void CountWarning(string _message, string _stackTrace, LogType _type)
        {
            if (_type == LogType.Warning)
            {
                warningCount++;
            }
        }

        [Test]
        public void F06_OneGoodAndOneDeletedReferenceEnablesTheGoodMap()
        {
            play.Effects.InputMaps.Add(goodReference);
            play.Effects.InputMaps.Add(deletedReference);

            GameEffects effects = StateEffectResolver.Resolve(new[] { play }, NoStateTimeScale.KeepLast);

            Assert.IsNotNull(effects.InputMaps, "the good reference still counts");
            CollectionAssert.AreEqual(new[] { driving }, effects.InputMaps);
        }

        [Test]
        public void F06_OnlyDeletedReferencesLeaveTheMapsAloneAndWarnOnce()
        {
            menu.Enable();
            play.Effects.InputMaps.Add(deletedReference);
            play.Effects.InputMaps.Add(null);
            GameEffects menuIsOn = new GameEffects();
            menuIsOn.InputMaps = new[] { menu };

            GameEffects first = StateEffectResolver.Resolve(new[] { play }, NoStateTimeScale.KeepLast);
            StateEffectResolver.Resolve(new[] { play }, NoStateTimeScale.KeepLast);
            GameEffects kept = StateEffectResolver.WithKeptValues(first, menuIsOn);

            Assert.IsNull(first.InputMaps, "no valid reference means 'keep', never 'enable none'");
            CollectionAssert.AreEqual(new[] { menu }, kept.InputMaps, "the maps stay as they were");
            Assert.AreEqual(1, warningCount, "one warning for the state, not one per request");
        }

        [Test]
        public void F06_AnEmptyListStillMeansAllMapsOff()
        {
            GameEffects effects = StateEffectResolver.Resolve(new[] { play }, NoStateTimeScale.KeepLast);

            Assert.IsNotNull(effects.InputMaps, "an empty list is a choice: all maps off");
            Assert.AreEqual(0, effects.InputMaps.Count);
            Assert.AreEqual(0, warningCount);
        }
    }
}
