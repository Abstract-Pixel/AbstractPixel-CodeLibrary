using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace AbstractPixel.GameManagement.Tests
{
    public class InputMapRuleTests
    {
        private InputActionAsset projectAsset;
        private InputActionAsset otherAsset;
        private InputActionMap player;
        private InputActionMap ui;
        private InputActionMap extra;
        private StateSO state;
        private UnityEffectSink sink;

        [SetUp]
        public void SetUp()
        {
            InputMapRuleResolver.ResetWarnings();
            projectAsset = ScriptableObject.CreateInstance<InputActionAsset>();
            projectAsset.name = "ProjectActions";
            player = projectAsset.AddActionMap("Player");
            player.AddAction("Move");
            ui = projectAsset.AddActionMap("UI");
            ui.AddAction("Click");
            extra = projectAsset.AddActionMap("Extra");
            extra.AddAction("Other");
            otherAsset = ScriptableObject.CreateInstance<InputActionAsset>();
            otherAsset.name = "OwnActions";
            otherAsset.AddActionMap("Cutscene").AddAction("Skip");
            state = ScriptableObject.CreateInstance<StateSO>();
            state.name = "Pause";
            state.Effects.InputSource = StateEffectSource.Own;
            state.Effects.UseInputMapRules = true;
            sink = new UnityEffectSink(new FieldTimeScaleTarget(), null);
        }

        [TearDown]
        public void TearDown()
        {
            projectAsset.Disable();
            otherAsset.Disable();
            Object.DestroyImmediate(projectAsset);
            Object.DestroyImmediate(otherAsset);
            Object.DestroyImmediate(state);
        }

        private GameEffects Resolve()
        {
            return StateEffectResolver.Resolve(new[] { state }, NoStateTimeScale.KeepLast, projectAsset);
        }

        private void Rule(InputActionMap _map, InputMapSwitch _switch)
        {
            state.Effects.InputMapRules.Add(new InputMapRule(_map.id.ToString(), _map.name, _switch));
        }

        [Test]
        public void RulesTurnListedMapsOnAndOffAndNeverTouchAnUnlistedMap()
        {
            Rule(ui, InputMapSwitch.On);
            Rule(player, InputMapSwitch.Off);
            player.Enable();
            extra.Enable();

            sink.Apply(Resolve());
            Assert.IsTrue(ui.enabled, "UI is listed On");
            Assert.IsFalse(player.enabled, "Player is listed Off");
            Assert.IsTrue(extra.enabled, "Extra is not listed, so it keeps its value (enabled)");

            extra.Disable();
            sink.Apply(Resolve());
            Assert.IsFalse(extra.enabled, "Extra is not listed, so it keeps its value (disabled) across a state change");
        }

        [Test]
        public void AStateWithTheSwitchOnAndNoRulesChangesNoMap()
        {
            player.Enable();
            GameEffects effects = Resolve();
            sink.Apply(effects);
            Assert.AreEqual(0, effects.MapsOn.Count);
            Assert.AreEqual(0, effects.MapsOff.Count);
            Assert.IsTrue(player.enabled);
            Assert.IsFalse(ui.enabled);
        }

        [Test]
        public void TheOwnAssetIsUsedWhenChosenAndTheProjectAssetWhenNot()
        {
            state.Effects.InputMapRules.Add(new InputMapRule(otherAsset.FindActionMap("Cutscene").id.ToString(), "Cutscene", InputMapSwitch.On));
            state.Effects.InputAssetChoice = InputAssetChoice.Own;
            state.Effects.OwnInputAsset = otherAsset;
            GameEffects own = Resolve();
            CollectionAssert.Contains(own.MapsOn, otherAsset.FindActionMap("Cutscene"));

            state.Effects.InputAssetChoice = InputAssetChoice.ProjectDefault;
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Pause.*not in ProjectActions"));
            GameEffects project = Resolve();
            Assert.AreEqual(0, project.MapsOn.Count, "the project asset has no Cutscene map, so the rule is skipped");
        }

        [Test]
        public void AMapIsFoundByNameWhenItsIdIsNotKnown()
        {
            state.Effects.InputMapRules.Add(new InputMapRule("not-an-id", "UI", InputMapSwitch.On));
            CollectionAssert.Contains(Resolve().MapsOn, ui);
        }

        [Test]
        public void WithoutAnAssetTheRulesWarnAndKeepTheLastMaps()
        {
            Rule(ui, InputMapSwitch.On);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Pause.*no input asset"));
            GameEffects effects = StateEffectResolver.Resolve(new[] { state }, NoStateTimeScale.KeepLast, null);
            Assert.IsNull(effects.MapsOn);
            Assert.IsNull(effects.MapsOff);
        }

        [Test]
        public void AnOldStateWithOnlyTheLegacyListKeepsTheOldBehaviour()
        {
            state.Effects.UseInputMapRules = false;
            InputActionReference move = InputActionReference.Create(player.FindAction("Move"));
            try
            {
                state.Effects.InputMaps.Add(move);
                extra.Enable();
                GameEffects effects = Resolve();
                Assert.IsNull(effects.MapsOn, "no rules are produced for a legacy state");
                new InputActionAssetSource(projectAsset).EnableOnly(effects.InputMaps);
                Assert.IsTrue(player.enabled);
                Assert.IsFalse(extra.enabled, "the legacy list still turns every other map off");
            }
            finally
            {
                Object.DestroyImmediate(move);
            }
        }

        [Test]
        public void RulesWinOverTheLegacyListWhenBothAreSet()
        {
            InputActionReference move = InputActionReference.Create(player.FindAction("Move"));
            try
            {
                state.Effects.InputMaps.Add(move);
                Rule(ui, InputMapSwitch.On);
                GameEffects effects = Resolve();
                Assert.IsNull(effects.InputMaps);
                CollectionAssert.Contains(effects.MapsOn, ui);
            }
            finally
            {
                Object.DestroyImmediate(move);
            }
        }

        [Test]
        public void AStateThatKeepsItsInputTakesBothRuleListsFromTheLastEffects()
        {
            Rule(ui, InputMapSwitch.On);
            GameEffects last = Resolve();
            GameEffects kept = StateEffectResolver.WithKeptValues(new GameEffects(), last);
            Assert.AreSame(last.MapsOn, kept.MapsOn);
            Assert.AreEqual(last.InputRuleText, kept.InputRuleText);
        }

        [Test]
        public void TheRuleTextNamesTheStateAndEachMap()
        {
            Rule(ui, InputMapSwitch.On);
            Rule(player, InputMapSwitch.Off);
            Assert.AreEqual("Pause: UI on, Player off", Resolve().InputRuleText);
        }

        [Test]
        public void ASavedStateWithoutTheNewFieldsReadsAsLegacy()
        {
            StateEffectSettings old = new StateEffectSettings();
            Assert.IsFalse(old.UseInputMapRules);
            Assert.AreEqual(InputAssetChoice.ProjectDefault, old.InputAssetChoice);
            Assert.AreEqual(0, old.InputMapRules.Count);
        }
    }
}
