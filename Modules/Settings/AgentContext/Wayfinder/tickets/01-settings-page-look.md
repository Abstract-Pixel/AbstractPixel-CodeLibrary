# 01 Look of the Settings Page, Preset table and Create Settings

Type: prototype (owner in the loop)      Blocked by: none
Risk: small
Models: builder claude-sonnet-5-5, medium · checker none (the owner approves) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 150000 ≤ BUILDER_CAP · checker 0 · orchestrator 30000 ≤ ORCHESTRATOR_CAP · fix reserve 0
Estimate basis: game management's look tickets 01-03 (one HITL session each, about 8% of a 5-hour window).
Usage guide: about 8% of a 5-hour window.

This ticket runs **with the owner**, not unattended. It may run any time before ticket 08.

## Read first

- `AC/DESIGN.md` section 9 and `AC/DECISIONS.md` Q10, Q14, Q15, Q16.
- `AC/ANALYSIS.md` section 4 (why the current Registry drawer hurts).
- Game management's approved looks and style rules: `GMAC/UI-STYLE.md`, `GMAC/Sessions/6A-look` and the live game
  management Project Settings page (`LIB/Modules/GameManagement/Editor/Settings*`), plus `LIB/Core/Editor/UI/` (shared look).
- Call the Skill tool with `prototype`, then `ui-uitk`.

## Must-haves

1. A throwaway UI Toolkit prototype window (Lab, `Assets/SettingsUIPrototype/`, untracked, never committed) showing,
   with fake data for Rally's 31 Settings:
   a. the Settings Page: Categories with their Settings on the left, a search box, one Setting's fields on the right,
      an "Add Setting" picker that hides types already added, problems shown in place (missing type, duplicate);
   b. the Preset table: rows = Settings, columns = Low / Medium / High, a header row for Unity's quality level, each
      cell in its Setting's own control (dropdown or slider);
   c. the Create Settings view (no Registry yet): what it will make and where, with a folder picker.
2. Stills at 480, 760 and 1200 px wide, in the session folder.
3. The owner approves each of a, b and c (or asks for changes, made in the same session). Approved style rules are
   added to `GMAC/UI-STYLE.md` under a "Settings Page" heading (one shared style file for both modules).
4. A short `LOOK.md` in the session folder: what was approved, every owner remark, and anything ticket 08 must copy.

## Done and verified

- Stills exist at three widths; the owner's approval of a, b and c is quoted in `LOOK.md`.

## Stale if

LIB/Core/Editor/UI LIB/Modules/GameManagement/AgentContext/UI-STYLE.md

## From ticket NN

## Closed 2026-12-03 in the planning session

The owner approved the look over nine drafts (Project Settings page only). Rules: `AC/SETTINGS-PAGE-STYLE.md`.
Remarks and approval quote: `AC/Sessions/01-settings-page-look/LOOK.md`. The Preset table and Create Settings view were
not prototyped; they follow the style file and the owner sees them at the M4 milestone.
