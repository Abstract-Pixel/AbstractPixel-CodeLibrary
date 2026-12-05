# 13 Hardening fixes: the code read and the stranger report

Type: implement      Blocked by: 11, 12
Risk: big (many small changes across the module, saved data, Rally)
Models: builder claude-sonnet-5-5, high · checker a second stranger, claude-haiku-5-5 high, plus claude-sonnet-5-5 high for the code findings · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 300000 ≤ BUILDER_CAP · checker 250000 (stranger) + 160000 (code findings and the Rally build walk) ≤ CHECKER_CAP each · orchestrator 60000 ≤ ORCHESTRATOR_CAP · fix reserve 150000 (one more round)
Estimate basis: game management's 11b plus its stranger fix session, for a smaller module. Re-sized if ticket 12's gate fired.
Usage guide: about 33% of a 5-hour window (3% is the Rally build walk).

## Why (owner, Q35)

Both reports become one fix list. The fixes are proven the same way the problems were found: a second stranger in a
fresh project, and a re-check of each code finding.

## Read first

- `AC/Sessions/11-code-read/FINDINGS.md` and its hand-off; `AC/Sessions/12-stranger-test/REPORT.md` and its hand-off.
- `AC/DESIGN.md`, `AC/DECISIONS.md` Q35, Q37, Q39, `AC/PIPELINE.md`.

## Must-haves

1. Every high and medium code finding and every stranger difficulty marked blocked or slowed gets one answer, written
   in the hand-off next to its Id:
   - bug: fixed, with a failing test first, saved data safe;
   - simpler or faster: changed, tests still pass;
   - README gap: README fixed (it is the front door);
   - unclear message: message says what, where and how to fix;
   - API name or behaviour: changed with a failing test first (Rally callers moved, `[MovedFrom]` where data needs it);
   - not a defect: why.
2. **No open/close component for the menu** (Q37), even if the stranger struggled there. The answer is a shorter README
   script or a clearer Content shape, never a new library script that opens or closes the menu.
3. Low items: listed for the owner in the hand-off, not fixed.
4. Game management's own-menu gaps (DESIGN.md 11.4) are not changed here. If the stranger hit one, note it for the owner.

## Checks

1. **Second stranger:** the same prompt, a fresh folder `SettingsStrangerTest2`, prepared as in ticket 12, at the new
   commit. Passes when all six rules PASS, no blocked difficulty, no slowed difficulty from run 1 comes back, and no
   library file outside the allowed list was needed. New confusing items are listed for the owner. It also reports the
   hand-written menu code again, so run 1 and run 2 can be compared.
2. **Code findings:** a Sonnet high checker re-runs each fixed finding's scenario: it must now pass.
3. One more round is allowed. After that it goes to the owner.

## Done and verified

- **Rally build walk** (PIPELINE.md) passes after the fixes, plus each fixed finding that only shows in a player.
- `AC/Sessions/13-hardening-fixes/` holds REPORT-2.md, the stills, and the fix list with commits.
- Close checks of PIPELINE.md (tests, Lab and Rally compile, the Rally settings walk, owner's files unchanged).

## Stale if

LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor LIB/Modules/Settings/README.md

## From ticket NN

## Carried from 07b (hand-off, 2026-12-04)

- UNVERIFIED: image sharpness at each render scale. Clips are 480p. Steps: Rally at 1080p, Native, Quality and Performance; compare a fixed frame.
- NEEDS BUILD: B1 BroAudio volume after restart. Steps: Rally dev player, Master Volume 0.5, quit, fresh launch, BroAudio mixer Master should read -6 dB.
- OWNER (deferred to 18/09): Upscaling group and scroll bars in the library template prefabs (BaseSettingsMenu, GraphicSettingsPanel); GmStrangerTest scroll clip.
- Older from 07, not fixed: FOV shows 64% for 70; Reset to Defaults text over Horizontal Sensitivity; Low plus VSync change switches Low to Medium.

## Carried from 08b (hand-off, 2026-12-04)

- NEEDS BUILD: Rally build walk after the 08b renames (ApplySettingLogicInstantly -> ApplyLogicInstantly, Save/Load/RemoveFromDataTransferObject -> SaveToSaveData / LoadFromSaveData / RemoveFromSaveData, and the removed editor-only debug toolbar field). Rally compiles clean at 7d6fe6e2; the runtime change is renames only. Steps: PIPELINE.md, "The Rally build walk".

## Carried from 07c (hand-off, 2026-12-05)

- NEEDS BUILD: Rally build walk for Ultra (Graphics Preset Ultra in the player; quality level "Ultra" and main shadow map 4096 read; quit, relaunch, Ultra still set). Steps: PIPELINE.md, "The Rally build walk". Session: Sessions/07c-ultra-preset/HANDOFF.md.

## Carried from the 09 owner clip session (2026-12-05)
- Drop offset and three [Serializable] warnings seen while recording the Create Settings onboarding; details in the clip session report (library commit 2fab8175 message and Sessions/09-create-settings).

## Carried from 09b checks (2026-12-05)
- Game management "All set" page still lists "Pause key: add your Pause action to Toggle input actions" after setup already filled Pause's Toggle list (`OnboardingPlan.StillYoursSteps` takes no input; the page knows the Pause state). Three files with 19 old lint errors, too big for a checker fix.
- Game management onboarding with "Include a Settings screen" makes the menu with empty tabs (no Fill Rows), yet "All set" says "no menu needs work" (same as ticket 09 F1). Either `SettingsScreenMaker.MakeSettingsScreen` fills Rows or "All set" lists Fill Rows; align with 09d's last page.

## Carried from 09c (2026-12-05)
- Game copies made before 09c do not get the Controls tab; the README/docs must say how to add it (or add an "Add Controls tab" fix button).
