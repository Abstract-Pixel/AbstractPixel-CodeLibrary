# 07c Ultra Graphics Preset (fourth tier) that every Setting and onboarding knows

Type: implement      Blocked by: 08b (one builder at a time; no code overlap)
Risk: medium (Graphics Preset drives many Settings; adds a Unity quality level to projects)
Models: builder claude-sonnet-5-5, low · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 150000 · checker 160000 · fix reserve 60000
Owner request (2026-12-04): "You can add Ultra, but make sure again that all the other settings accommodate it nicely...
if the project itself does not have Ultra, that you add Ultra to it" (project quality levels and onboarding).

## Why
07b shipped three presets (Low, Medium, High). The ticket asked for four; Ultra was dropped without the owner.

## Must-have rows
| # | Row | Verify by | Proof |
|---|---|---|---|
| 1 | Graphics Preset offers Low, Medium, High, Ultra (then Custom). Ultra: Upscaler Quality Native, anti-aliasing the best that works without menu ghosting (TAA high or MSAA 4x or SMAA high: test and say why in BUILD-NOTES) | TEST + PLAY | tests; Rally Play: choose Ultra |
| 2 | Every Setting the preset drives (shadows, textures, lighting, terrain, render scale, upscaler, AA, post) has a sensible Ultra value at or above High; none falls back to a default or logs an error. List each in BUILD-NOTES | TEST + LOOK | test per Setting; still of the Graphics tab on Ultra |
| 3 | A project without an Ultra Unity quality level gets one: a library editor action adds "Ultra" (copied from the highest level, URP asset included, settings raised) with Undo; Rally gets it through that action | TEST + PLAY | test; Rally Project Settings > Quality shows Ultra |
| 4 | Onboarding (game management's onboarding builder, Settings step) runs the same action when Ultra is missing, and says so in one line | PLAY | GmStrangerTest 6.7: fresh onboarding adds Ultra |
| 5 | Hand change after a preset still sets Custom; saved preset values from older saves load (3-tier save still valid) | TEST | test names |
| 6 | Owner clip: Rally Graphics Preset Low to Ultra, all driven rows changing (480p, under 2 MB, inside Unity) | OWNER | videos/ |
| 7 | Code quality: readable names, zero new warnings, files under 400 lines, 6.3 and 6.7 compile | REVIEW | checker table |

## From ticket 08b (orchestrator, seen in stills/fixes/a3)
- Slider Defaults show 0-1 numbers: Render Scale "1" and every volume "1" (batch 1 stills showed 100). Show the value
  as the player sees it (100%), on the row and in the opened Setting. Fix first in this ticket (small).
- The picker offers "Upscaler Quality Setting" to Rally, which already has that row since 07b: check it lists only
  missing types against the shown Registry.

## Owner correction (2026-12-05)
- Remove the Ultra step from game management's setup (UltraOnboardingStep, its All set card, and the Settings.Editor -> EditorModules.Onboarding reference plus its allowlist line). Ultra in onboarding moves to ticket 09 (Create Settings). The "Add Ultra" button on the Settings Page Setup card stays.
