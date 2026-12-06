# Morning summary (2026-12-07)

All Settings tickets except 16 (your walk-through) are done and pushed to library main (last commit 0918cb57).

## What finished overnight
- 13 Hardening: code-read fixes; "+ Add Setting" is a plain menu plus `SettingsRegistryEditing.Add`; BroAudio from the Asset Store now gets its define; the graphics preset no longer comes back as Custom after a restart. Checked on Unity 7 and 6.7 (225 tests), and in SettingsStrangerTest.
- 14 Docs pages and Sample 01: Home + 11 pages, README links, sample menu opens and closes (Escape and gamepad B).
- 15 Docs window: "?" buttons and "Learn more" links open the shared docs window (234 tests).

## Decisions I made for you
- A bad option number now logs a warning instead of quietly using the Default.
- Two "fails" were test-tool limits, not bugs: real keyboard keys never reach the Game view, and the "Learn more" link was just below the visible area. No code changed for them.
- WORKFLOW-INBOX.md (notes about the run) is left uncommitted.

## For your walk-through (16)
- A Volume a game creates from code after the scene loads is not seen until the next scene change.
- Try with a real keyboard, mouse and controller: menu walk, Escape/B close, "+ Add Setting", copied-menu navigation.
- Rally: library file copies and the StartSettingsState switch-off in MainMenu.unity are uncommitted.
- Unity 6.7 beta crashes on DX12 when selecting the Registry; SettingsStrangerTest runs on DX11.

## Waiting on you
- Delete the extra project folders? Candidates: GmStrangerTest-*-backup, GM-testing-projects, _gm-backups, _savebackup_gm, Abstract_Pixel_Lab_parked_assets, GmStrangerTest-old-notes, SettingsStrangerTest.
