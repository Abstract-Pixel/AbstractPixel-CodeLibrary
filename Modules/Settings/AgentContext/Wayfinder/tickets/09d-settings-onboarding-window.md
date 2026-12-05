# 09d Settings onboarding in its own window, like Save, Scene and game management

Type: implement      Blocked by: 09
Risk: medium (editor UI; reuses ticket 09's Create Settings logic, no new saved data)
Models: builder claude-sonnet-5-5, low · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 180000 · checker 160000 · fix reserve 60000
Owner request (2026-12-05): ticket 09 put Create Settings as cards on the Settings Page in Project Settings. The owner
expected a separate onboarding window, the same kind the save system, scene system and game management have.

## Must-have rows
1. A Settings onboarding window built on the shared `EditorModules/Onboarding` base (`OnboardingWindowBase`), like
   `SaveOnboardingWindow` and game management's `OnboardingWindow`: same look, page flow, Back/Next, progress. Its own
   menu item next to theirs. No copy of the base; extend it if something is missing. LOOK.
2. Its pages walk what Create Settings does today: folder, Registry and Game Copy, Ultra quality level, the menu and
   Fill Rows, where the menu goes in the scene, and a last page that says what was made and what game management
   setup will still do. The window calls ticket 09's existing code (Create Settings, Fill Rows, UltraQualityLevel,
   SettingsScreenHook); no second copy of that logic. TEST (same results as the Settings Page path) + PLAY.
3. The Settings Page keeps working as the place to edit Settings afterwards. When there is no Registry it shows one
   button "Open Settings setup" that opens the window (instead of doing setup itself in cards); card 5 "Your own look"
   stays. LOOK.
4. Both onboardings, either order (game management first, Settings first): still one Settings copy, no duplicate,
   clear messages, as ticket 09 proved. PLAY with real clicks, both orders.
5. Fresh project opens the window on first import only if the other modules' windows do the same (match them). TEST.
6. README and the docs page name the window and its menu item. LOOK.
7. Clip: low-res, the whole Settings onboarding window from a clean project to the finished menu in Play.
