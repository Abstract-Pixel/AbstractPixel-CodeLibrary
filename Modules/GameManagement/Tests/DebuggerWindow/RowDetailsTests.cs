using System.Linq;
using AbstractPixel.GameManagement.Debugging;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AbstractPixel.GameManagement.Tests
{
    public class RowDetailsTests
    {
        private MachineTestRig rig;

        [SetUp]
        public void SetUp()
        {
            rig = new MachineTestRig();
        }

        [TearDown]
        public void TearDown()
        {
            rig.Dispose();
        }

        private TransitionRecord Last(TransitionKind _kind)
        {
            return rig.Records.Last(_record => _record.Kind == _kind);
        }

        private RowDetails DetailsOf(TransitionRecord _record)
        {
            return RowDetails.From(_record, rig.Catalog);
        }

        [Test]
        public void NothingSelectedSaysSoInPlainWords()
        {
            RowDetails details = RowDetails.NothingSelected();
            Assert.AreEqual("Select a row to see what it changed.", details.Message);
            Assert.IsEmpty(details.Changes);
        }

        [Test]
        public void OnlyTheEffectsThatChangedAreListed()
        {
            rig.Machine.Request(rig.Play);
            rig.Play.Effects.Cursor = GameCursorMode.LockedHidden;
            rig.Machine.Request(rig.Pause);
            RowDetails details = DetailsOf(Last(TransitionKind.Applied));
            Assert.IsTrue(details.Changes.All(_line => _line.Before != _line.After));
            Assert.IsTrue(details.Changes.Any(_line => _line.Name == "Time" && _line.Before == "1" && _line.After == "0"));
        }

        [Test]
        public void AnEffectThatStayedTheSameIsNotListed()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);
            rig.Machine.Request(rig.Settings_);
            RowDetails details = DetailsOf(Last(TransitionKind.Applied));
            Assert.IsFalse(details.Changes.Any(_line => _line.Name == "Time"));
        }

        [Test]
        public void ARecordThatChangedNothingSaysSo()
        {
            TransitionRecord record = new TransitionRecord { Kind = TransitionKind.Applied, State = rig.Play, Time = 3 };
            RowDetails details = DetailsOf(record);
            Assert.IsEmpty(details.Changes);
            Assert.AreEqual("No effect changed.", details.Message);
        }

        [Test]
        public void ARefusalSaysNothingChangedBecauseItWasRefused()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.GameOver);
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.MainMenu);
            RowDetails details = DetailsOf(Last(TransitionKind.Refused));
            Assert.IsEmpty(details.Changes);
            StringAssert.Contains("refused", details.Message);
        }

        [Test]
        public void TheStacksBeforeAndAfterAreListedBottomToTop()
        {
            rig.Machine.Request(rig.Play);
            rig.Machine.Request(rig.Pause);
            RowDetails details = DetailsOf(Last(TransitionKind.Entered));
            CollectionAssert.AreEqual(new[] { "Play" }, details.StackBefore.Select(_entry => _entry.Name));
            CollectionAssert.AreEqual(new[] { "Play", "Pause" }, details.StackAfter.Select(_entry => _entry.Name));
            Assert.IsTrue(details.StackAfter.Last().IsTop);
        }

        [Test]
        public void StackColoursUseTheOneSharedColourRule()
        {
            rig.Machine.Request(rig.Play);
            RowDetails details = DetailsOf(Last(TransitionKind.Entered));
            Assert.AreEqual(AbstractPixel.GameManagement.Debugging.StateColors.IndexFor(rig.Play, rig.Catalog), details.StackAfter[0].Color);
        }

        [Test]
        public void TheTitleNamesTheOutcomeTheStateAndTheTime()
        {
            rig.Clock.Advance(38.12);
            rig.Machine.Request(rig.Play);
            Assert.AreEqual("Entered Play at 38.120", DetailsOf(Last(TransitionKind.Entered)).Title);
        }

        [Test]
        public void InputMapsShowWhichTurnedOffAndWhichTurnedOn()
        {
            InputActionMap player = new InputActionMap("Player");
            InputActionMap ui = new InputActionMap("UI");
            TransitionRecord record = new TransitionRecord { Kind = TransitionKind.Applied, State = rig.Pause };
            record.EffectsBefore.InputMaps = new[] { player };
            record.EffectsAfter.InputMaps = new[] { ui };
            RowDetails details = DetailsOf(record);
            ChangeLine input = details.Changes.Single(_line => _line.Name == "Input");
            CollectionAssert.AreEqual(new[] { "Player" }, input.MapsOff);
            CollectionAssert.AreEqual(new[] { "UI" }, input.MapsOn);
            player.Dispose();
            ui.Dispose();
        }

        [Test]
        public void MapRulesShowTheRuleTextAndOnlyTheMapsThatChanged()
        {
            InputActionMap player = new InputActionMap("Player");
            InputActionMap ui = new InputActionMap("UI");
            TransitionRecord record = new TransitionRecord { Kind = TransitionKind.Applied, State = rig.Pause };
            record.EffectsBefore.MapsOn = new[] { player };
            record.EffectsBefore.MapsOff = new InputActionMap[0];
            record.EffectsBefore.InputRuleText = "Play: Player on";
            record.EffectsAfter.MapsOn = new[] { ui };
            record.EffectsAfter.MapsOff = new[] { player };
            record.EffectsAfter.InputRuleText = "Pause: UI on, Player off";
            ChangeLine input = DetailsOf(record).Changes.Single(_line => _line.Name == "Input");
            CollectionAssert.AreEqual(new[] { "UI" }, input.MapsOn);
            CollectionAssert.AreEqual(new[] { "Player" }, input.MapsOff);
            Assert.AreEqual("Play: Player on", input.Before);
            Assert.AreEqual("Pause: UI on, Player off", input.After);
            player.Dispose();
            ui.Dispose();
        }

        [Test]
        public void TheSameMapRulesAreNotListed()
        {
            InputActionMap player = new InputActionMap("Player");
            TransitionRecord record = new TransitionRecord { Kind = TransitionKind.Applied, State = rig.Pause };
            record.EffectsBefore.MapsOn = new[] { player };
            record.EffectsBefore.MapsOff = new InputActionMap[0];
            record.EffectsBefore.InputRuleText = "Play: Player on";
            record.EffectsAfter = record.EffectsBefore;
            Assert.IsFalse(DetailsOf(record).Changes.Any(_line => _line.Name == "Input"));
            player.Dispose();
        }

        [Test]
        public void TheSnapshotPrintsTheMapRuleTextAndTheLegacyWordingForALegacyState()
        {
            InputActionMap player = new InputActionMap("Player");
            GameEffects rules = new GameEffects { MapsOn = new[] { player }, MapsOff = new InputActionMap[0], InputRuleText = "Play: Player on" };
            GameEffects legacy = new GameEffects { InputMaps = new[] { player } };
            Assert.AreEqual("Play: Player on", DebuggerSnapshot.InputTextOf(rules));
            Assert.AreEqual("Player", DebuggerSnapshot.InputTextOf(legacy));
            Assert.AreEqual(DebuggerSnapshot.Unset, DebuggerSnapshot.InputTextOf(new GameEffects()));
            player.Dispose();
        }

        [Test]
        public void TheSameInputMapsAreNotListed()
        {
            InputActionMap player = new InputActionMap("Player");
            TransitionRecord record = new TransitionRecord { Kind = TransitionKind.Applied, State = rig.Pause };
            record.EffectsBefore.InputMaps = new[] { player };
            record.EffectsAfter.InputMaps = new[] { player };
            Assert.IsFalse(DetailsOf(record).Changes.Any(_line => _line.Name == "Input"));
            player.Dispose();
        }

        [Test]
        public void AnUnsetValueReadsAsADash()
        {
            TransitionRecord record = new TransitionRecord { Kind = TransitionKind.Applied, State = rig.Play };
            record.EffectsAfter.HudVisible = true;
            ChangeLine hud = DetailsOf(record).Changes.Single();
            Assert.AreEqual("—", hud.Before);
            Assert.AreEqual("Shown", hud.After);
        }
    }
}
