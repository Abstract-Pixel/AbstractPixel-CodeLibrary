# 22c: docs-engine and onboarding fixes — build notes

## Built
1. Onboarding accent: `OnboardingWindowBase.CreateWindowAccent()` (default null = shared look) tints page title, step count, current step marker and the main button (`OnboardingAccent.cs`, `OnboardingStepsRail`). Settings returns `SettingsEditorColors.Accent`, the one violet source; the docs window and the pill read it too.
2. Search box: `DocsToolbarLayout.SearchWidth(history)` = max(180, history x 0.5). Default 420 -> 210 (+17%). Applied on every history width change; icon-only toolbar leaves width to the USS (90 px narrow).
3. History row: real-mouse drag reaches 900 (stills/search-wide.png). No other limit found (collapsed toolbar 240 cap kept on purpose).
4. Dead links: `DocsLinkCheck.DeadLinks(module)` + `DocsLinkCheckTests` runs on every module with a docs host. Images are skipped. Clicking a dead link logs one warning with the module prefix (`DocsHostBase.OpenLink`).
5. Sample 01: page opens from Contents; its "Find it in" bar was missing because Settings' host had no `locate`. Moved Save's generic locate into the engine (`DocsLocateInScene`, `DocsHostBase.RenderLocate`, virtual). Save's copy deleted; Scene overrides RenderLocate with its own.

## Checked
- 1 LOOK: real-mouse Start click; stills onboarding-welcome.png, onboarding-step.png; Save unchanged: onboarding-save-unchanged.png.
- 2 LOOK: real-mouse handle drags; history/search 420/210, 900/450, narrow 480 window 240/90. stills search-default/wide/narrow.png.
- 3 LOOK: drag to 900 (resolved width read back = 900).
- 4 TEST: link test failed first (it flagged image embeds, fixed), now passes; old README link proved dead (TopicOfLink -> null). Warning seen in console via host.OpenLink probe.
- 5 LOOK: real-mouse click on Contents item and on "Select in Hierarchy": selection = Main Camera [Camera, FOVSettingApplier]. stills sample-from-contents.png, sample-select.png.
- Compile clean, no new warnings in touched files. Lint Settings: 0 errors.
- Tests passed: docs engine (116), onboarding, Save/Scene/GM docs wiring, Settings doc topics.

## Settings page hits for Opus medium
- None: every Settings link resolves today.
- Home.md has no link to Sample 01 now, so "click from Home" was not possible. Add one if wanted.

## Not checked
- OWNER: dead-link warning seen through a probe call, not a real click (no dead link left on any page to click).
- Narrow still shows the pager card text over its box (pre-existing, not touched).

## Surprises
- Save and Scene docs hosts changed (locate moved into the engine). Save look and behaviour same code.
- Settings setup pill is now violet too (was shared blue).
- DocsEngineBoundaryTests allow list gained DocsLocateInScene.cs (its warning says "scene", same as the already-allowed DocsLocate.cs).
- The Select click opens the sample scene next to the open one; the next test run asked to save it, I pressed Don't Save.

## Decided without you
- Search share 50% of history row (gives +17% at default).
- Link check skips web, type and image links.

## Repo state
See commit; Lab-side probe scripts in AgentScripts/ (Still22c, Dead22c, Warn22c, Close22c, drag22c.ps1, front22c.ps1) left uncommitted: Lab never commits agent probes.
