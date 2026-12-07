# 22b Settings catalog pages: every built-in Setting

Type: docs      Blocked by: 15      Runs beside 22 (different files)
Why (owner, 2026-12-07): no page says which Settings the package has. A developer can't tell what they can add or remove, what each one does, or when a game needs it.

## Must-haves
1. A "Settings catalog" section, `Modules/Settings/Editor/Documentation/Pages/catalog/`. Its overview page has one table per Category (Audio, Display, Graphics, Gameplay, and any others in `Runtime/Implementations/`). Each table lists every built-in Setting with its name, a one-line job, and its kind (slider, options, on/off).
2. One page per Setting, or per small family (the five volumes on one page). Each page says:
   - what the player sees and what it changes in the game (which Unity system: URP asset, QualitySettings, Screen, AudioMixer/BroAudio, a Volume…);
   - when a game wants it, and when to leave it out (a 2D game doesn't need FOV or Motion Blur);
   - its Default and range or options;
   - which Applier, if any, the scene needs;
   - its dependency rules (for example MSAA is off while a temporal upscaler runs);
   - what it needs in the project (URP, BroAudio, the Input System);
   - platform notes (Steam Deck, consoles out of scope);
   - how to add it (`SettingsRegistryEditing.Add<T>` and "+ Add Setting") and how to remove it safely: what happens to saved values.
3. Read every Setting's source to be exact. Never guess what a Setting does.
4. Use the engine's interactive blocks where they help: an `action` that adds the Setting to the Registry or selects it, `locate` for its script, tip / warning boxes. Read two Save System and two Game management pages first as the bar.
5. Glossary words only, plain English for a beginner.

## Coordination
Ticket 22 (Opus low) is editing `Contents.md`, `Home.md`, the API pages and the docs engine at the same time. Don't edit those. Write only under `Pages/catalog/`. At the end, give the exact lines to add to `Contents.md` and Home; the orchestrator adds them.

## Done and verified
Every built-in Setting class appears in the catalog (check it with a test or a script listing every concrete `BaseSetting` under `Runtime/Implementations/`). Every link resolves. Lint is clean.

## Buyer view (owner, 2026-12-07)
Read `Wayfinder/BUYER-VIEW.md` first. Its questions set the page order, the Home page and what each page must answer.
