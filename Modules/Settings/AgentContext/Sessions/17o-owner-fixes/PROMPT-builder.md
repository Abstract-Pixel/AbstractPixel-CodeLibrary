You are a builder on the Settings run (owner fixes, before ticket 17 resumes).
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool). Work from the Lab repo root
(C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab). Library: LocalPackages/AbstractPixelLibrary (branch main, do not push).
Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/17o-owner-fixes/ (owner screenshots 1.png, 2.png, 3.png are here).
Stay inside the Lab folder, ../ProjectRallyShift and ../GmStrangerTest. Never touch Windows Security, sign-in or UAC boxes. Answer Unity pop-ups with the data-keeping choice; never get around a refused permission.
Lint before each commit from the library root: bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since 47a8cf70 --module Settings (0 errors). Readable code, zero new warnings. Commit by path only, trailer: Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
Never end a turn to wait on an Editor: wait inside the turn with a run_in_background loop (sleep 20). Stuck Editor: close and reopen it with the unity CLI.
This session: three owner fixes. Write BUILD-NOTES.md here as you go. Last message: four plain lines, then STATUS.

1. Menu panels (runtime, start at Runtime/UI/Navigation/TabPanel.cs, see 1.png where every tab panel shows at once and "Reset to Defaults" shows twice).
   - Tab panels must not all be enabled by default. Only the panel of the active tab is shown.
   - It must work whether the panels were saved enabled or disabled in the scene: on open, the menu works out the current tab (the one the player last had, else the first) and enables only that panel; switching tabs disables the old one and enables the new one. Opening from Main Menu or Pause gives the same result.
   - Add an EditMode or PlayMode test for "panels saved all-on" and "panels saved all-off" both ending with one panel on.
2. Settings list header (Editor, SettingsPage/List/SettingsListCard.cs and List/Row/SettingColumns.cs, see 2.png).
   - The category heading ("Graphics", "Display") must read as a clear sub-group: e.g. a slim header bar with a darker background, a foldout arrow or count, and a thin separator line under it, in Unity's own Inspector look (EditorStyles, no loud colours).
   - The column header row ("#  Setting  Kind  Default  Needs in a scene") must look like a real table header: its own slightly darker strip, bold mini labels, a bottom border line, columns lined up with the rows below at every window width. Add a short tooltip on each header saying what the column means.
3. Preset table (Editor, SettingsPage/Opened/Preset/PresetTableView.cs, see 3.png).
   - Bug: in the VSync row (third row) the High, Ultra and Custom cells show "+" buttons shifted one column left of the other rows, so the row is out of line. Find why (a missing or skipped cell for an unset value) and make every row draw exactly one cell per column, same width.
   - Make the column headers ("Low / Unity: Mobile" etc.) into boxed header cells with thin vertical separators between columns and a separator line under the header, in Unity's look. Keep it calm.
   - Add a regression test if the cell logic can be tested without drawing.
Check: compile clean in the Lab Editor (Unity 7) and in GmStrangerTest (Unity 6.7). Take Editor-window stills with AgentScripts-style CaptureEditorWindow (never Windows screenshots) of the list header and the preset table at two window widths, and a Play-mode Game-view still of the Settings menu showing one panel. Save stills in this folder.
