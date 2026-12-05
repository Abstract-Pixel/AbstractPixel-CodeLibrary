# 09b coupling shape

## Chosen shape
1. **Setup time (editor):** the one named interface is `ISettingsScreenMaker` in `Core/Editor/ModuleHooks` (made in
   ticket 09). Game management's onboarding finds it with `TypeCache` (`SettingsScreenHook`); Settings implements it
   (`SettingsScreenMaker`). No asmdef reference either way. Nothing new is added here: 09 already built it.
2. **Run time:** no interface and no event between the two modules. Settings is a plain game management state whose
   parents are Main Menu and Pause. Onboarding puts visible parts on the Settings menu prefab:
   - `StateMenuReactor` (state = Settings, content = Content) shows the menu;
   - `BackRequester` (state = Settings) with the Back Button's On Click pointing at `BackRequester.Back`;
   - the Settings state's own Leave actions (Back, or UI/Cancel) close it by Esc and pad East.
   On the Main Menu and Pause menus the Settings Button's On Click calls `StateButtonRequester.Enter(Settings)`.
   Every link is an Inspector field or an On Click entry; the stack shows in the state debugger.
3. **Selection coming back:** a small Core UI helper, `SelectionMemory`, remembers the selected button when a menu
   is covered and selects it again when uncovered. `StateMenuReactor` uses it on Covered and Uncovered. It is in Core
   because it is about UI selection, not about Settings; game management already references Core.

## Why
- Events alone are hard to debug (owner). Direct references break the two-module rule. Inspector fields and On Click
  entries can be seen; the state debugger shows the stack. Setup-time `TypeCache` keeps the runtime free of any hook.
- A runtime interface was not needed: game management's states already model "sub-state" (parents + covered).
- `AutoSpatialNavigation.cs` (1187 lines) is not edited: lint fails any changed file over 400 lines, and the restore
  must work for keyboard too, which that script leaves alone.

## Decided without you
- "Use my own menu" gets a `BackRequester` on its root (state = Settings) next to its reactor; its buttons stay unwired
  because onboarding cannot know which one is Back. The result lists that as a to-do.
