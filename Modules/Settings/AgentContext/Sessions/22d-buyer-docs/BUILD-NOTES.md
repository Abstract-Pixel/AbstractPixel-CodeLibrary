# 22d Buyer-view docs: build notes

## Built
- `Contents.md` in buyer order: Quick start, Which Settings you get (catalog), Make it yours, Use it from code,
  Players and input, Saving and updates, Graphics, Troubleshooting, API, Limits. Terms `save` and `reset-to-defaults` now
  point at the saving page.
- `Home.md`: what you get, what you need, what it does not do, the way in. No internal words before the Quick start.
- `guide/start-here.md` is now the 5-minute Quick start (file name kept: `SettingsDocTopics.START_HERE` links it).
  Ends with a Play action and a "You should see" box; the parts and optional packages moved below.
- New: `guide/players-and-input.md`, `guide/saving-and-updates.md` (save flow diagram, update table),
  `guide/limits.md` (known limits from the code read, ticket 11).
- Blocks: every "File to open" is a `select` action; Play action on the menu page; a ping on the library prefab
  (Make a copy); a "how a change travels" diagram on Read and change values; three new Troubleshooting entries.
- Fixed: catalog tip box used `[!TIP]`, which renders "You should see": now a Note. `api/Saving.md` said the Preset saves
  its values; it saves its entry's name.

## Checked
- Links, SCRIPT: every page link, anchor and Contents term resolves (0 broken). Code topic ids
  (`SettingsDocTopics`) keep their pages and headings.
- Lint `--since HEAD~5 --module Settings`: 0 errors, 0 warnings.

## Not checked
- UNVERIFIED: pages in the docs window and each action chip (Lab Editor owned by the engine ticket).
- Home stills of the menu and Settings Page: none taken (needs the Editor). OWNER/next ticket.

## Tool fixes for ticket 21 (places a buyer must read docs to dodge a trap)
1. Settings docs have no `open-settings` / `open-setup` action: Quick start steps 1-4 can't be buttons. Add Settings
   actions (open Set Up Settings, open the Settings Page, open Save System Create Config) to `SettingsDocsHost`.
2. `steps`, `try-it` and diagram blocks exist only in other modules' hosts; Settings uses text diagrams.
3. All five Volume Settings in the Template Registry use mixer parameter `Master`: give each its own name in the template.
4. `SettingsDocTopics.ForSetting` points Settings at guide pages; point it at the catalog pages (all 32 Settings).
5. Dropdowns other than Resolution, Upscaler and Graphics Preset save a position: inserting an option moves saved
   choices. A warning on the Settings Page, or save by name.
6. A Unity quality level with a different VSync Count changes VSync on a Preset change: warn on the Settings Page.
7. The Quick start needs a Canvas with an EventSystem: "Select the menu" could offer "Put it in this scene".
8. Code-read findings C01, C03, C07 are written as known limits until ticket 13 fixes them.

## Decided without you
- Kept `guide/upscaler.md` and `guide/picture-settings.md` (code links to them) under Graphics, beside the catalog.
- Sample page listed under Quick start.

## Repo state
Mine: `Modules/Settings/Editor/Documentation/Pages/` (Contents, Home, guide, catalog/catalog.md, api/Saving.md, new
metas) and this file. Other changed paths belong to other tickets.
