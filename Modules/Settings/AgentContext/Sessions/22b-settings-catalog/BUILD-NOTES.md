# 22b Settings catalog: build notes

## Built
- `Editor/Documentation/Pages/catalog/`: `catalog.md` (overview, one table per Category), `add-and-remove.md`
  (shared add / switch off / remove page, saved values), and 18 Setting pages (families: Upscaler + Upscaler Quality,
  both anti-aliasing, Resolution + Display Mode + Monitor, Frame Rate + VSync, five volumes, six camera look Settings).
- Each page: what the player sees and what it changes, use it when / leave it out when, Default and options, scene
  setup (Applier), rules, what it needs, Steam Deck, add or remove, related. Written from each Setting's source and the
  Template Registry (its Dependency Rules).

## Checked
- Coverage, SCRIPT: all 32 concrete `…Setting` classes under `Runtime/Implementations/` are named in the catalog. PASS.
- Links, SCRIPT: every relative page link resolves; every `term:` exists in Contents' Terms; guide anchors exist. PASS.
- Lint: `lint_gm.sh --since HEAD~5 --module Settings`: 0 errors, 0 warnings.

## Not checked
- UNVERIFIED: pages read in the in-Editor docs window (Lab Editor owned by ticket 22). Steps: open the Settings docs,
  open each catalog page, press each "Select …" action.
- The pages are not in `Contents.md` yet (ticket 22 owns it); lines are in the report.

## Surprises
- The Template Registry gives all five Volume Settings the mixer parameter `Master`: the volumes page warns about it.
- High and Ultra Lighting Quality are the same (8 lights): the page says so.
- No docs action adds a Setting to the Registry; pages use `select` actions plus the `SettingsRegistryEditing.Add` call.

## Decided without you
- One shared add/remove page instead of repeating the steps on 18 pages; each page ends with a short paragraph and a link.
- Known bugs from the code read (11) are not written as behaviour; pages describe intended behaviour.

## Repo state
Only `Pages/catalog/` (pages and metas) and this notes file are mine. Other changed paths belong to other tickets.
