using System.Collections.Generic;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>A catalog of 10 states for the random tests: Rally's six, plus a loading screen, a cutscene, a confirm box and an inventory.</summary>
    /// <remarks>
    /// - Settings has two parents (Main Menu and Pause). Confirm opens over Settings, so Play > Pause > Settings > Confirm is a nested stack.
    /// - Loading and Cutscene wait for an execution delay. Cutscene stays through a scene change.
    /// - Time scale, cursor and HUD are set by different states, so the effects differ from stack to stack.
    /// </remarks>
    public class RandomCatalog
    {
        private readonly MachineTestRig rig;

        public readonly StateSO Loading;
        public readonly StateSO Cutscene;
        public readonly StateSO Confirm;
        public readonly StateSO Inventory;

        /// <summary>A state that is not in the catalog, for requests that must be refused.</summary>
        public readonly StateSO Stranger;

        public RandomCatalog()
        {
            rig = new MachineTestRig();
            Loading = MakeMainState("Loading", 0f, 0.5f);
            Cutscene = MakeMainState("Cutscene", 0f, 0.3f);
            Cutscene.DisableStateOnSceneChange = false;
            Confirm = rig.MakeState("Confirm", 0f);
            Confirm.Parents.Add(rig.Settings_);
            Confirm.Effects.TimeScaleSource = StateEffectSource.SameAsParent;
            Inventory = rig.MakeState("Inventory", 0f);
            Inventory.Parents.Add(rig.Play);
            Inventory.Parents.Add(rig.Pause);
            Stranger = rig.MakeState("Stranger", 1f);

            // Catalog order is rank: a higher state wins over the ones below it.
            rig.Catalog.States.Clear();
            rig.Catalog.States.AddRange(new[]
            {
                rig.GameOver, rig.GameWin, Loading, Cutscene, rig.Settings_, Confirm, rig.Pause, Inventory, rig.MainMenu, rig.Play
            });

            SetEffects(rig.Play, GameCursorMode.LockedHidden, true);
            SetEffects(rig.MainMenu, GameCursorMode.Free, false);
            SetEffects(rig.Pause, GameCursorMode.Free, true);
            SetEffects(rig.GameOver, GameCursorMode.Free, false);
            SetEffects(rig.GameWin, GameCursorMode.FreeHidden, false);
            SetEffects(Loading, GameCursorMode.LockedHidden, false);
            SetEffects(Inventory, GameCursorMode.LockedVisible, true);
            Confirm.Effects.CursorSource = StateEffectSource.Own;
            Confirm.Effects.Cursor = GameCursorMode.Free;

            // A small journal fills up inside one sequence, so the size limit is really exercised.
            rig.Settings.JournalSize = 8;
        }

        public GameManagementSettings Settings
        {
            get { return rig.Settings; }
        }

        public IReadOnlyList<StateSO> States
        {
            get { return rig.Catalog.States; }
        }

        public void Dispose()
        {
            rig.Dispose();
        }

        private StateSO MakeMainState(string _name, float _timeScale, float _delay)
        {
            StateSO state = rig.MakeState(_name, _timeScale);
            state.StateExecutionDelay = _delay;
            return state;
        }

        private static void SetEffects(StateSO _state, GameCursorMode _cursor, bool _hudVisible)
        {
            _state.Effects.CursorSource = StateEffectSource.Own;
            _state.Effects.Cursor = _cursor;
            _state.Effects.HudSource = StateEffectSource.Own;
            _state.Effects.HudVisible = _hudVisible;
        }
    }
}
