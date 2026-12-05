# 09b builder notes (batch 1)
Built
- DECISIONS.md: setup-time Core interface (ISettingsScreenMaker, from 09) + run-time inspector-visible parts only.
- Core/Runtime/CommonUtilities/SelectionMemory/SelectionMemory.cs: remembers the selected button of a covered menu, restores once.
- StateMenuReactor: remembers on Covered, restores after Show on Uncovered (Back from Settings lands on the Settings button).
- Onboarding "use my own Settings menu": adds a Back Requester (state Settings) to the prefab root, plus a note to wire the Back button.
- Lint cleanups in touched files: consts UPPER_SNAKE, MakeStates split (FindOrMakePlay, MakeSettingsState), AddMainMenuButton 4 params.
Checked
- TEST row 4: OnboardingOwnSettingsTests.OwnSettingsGetsBack failed before the code (expected). Pass UNVERIFIED (Editor blocked).
- TEST row 3: SelectionMemoryTests (4) UNVERIFIED (Editor blocked).
- Lint: Settings clean; GameManagement 2 old ERRORs in StateMenuReactor.cs (see PROGRESS Handover); Core folder clean.
Not checked
- Compile (UNVERIFIED), whole GM suite, every PLAY row, Rally compile, owner clip.
Surprises
- Every menu with a State Menu Reactor now reselects the button that was selected when another state covered it (all
  covered/uncovered menus, not only Settings). Before, it started with no selection (keyboard) or the first button (pad).
- Own Settings prefab: a Back Requester is added to its root.
Decided without you
- No runtime interface; Settings stays a plain game management sub-state. Selection helper lives in Core (UI concern).
Repo state: see commit; unrelated changes left uncommitted (Minimal Game.unity, RUN-LOG.tsv, 06 PROMPT-checker.md, C2 .meta files: not mine).
