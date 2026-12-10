# 34 check report (2026-12-10)

Checker for ticket 34 (retire AutoVerticalNavigation). Builder claims spot-checked, not redone. Stopped at ctx 205k.

## Passes
| Row | Check | Result | Evidence |
|---|---|---|---|
| 1, 2 | PLAY 6.7 `../SettingsStrangerTest`, test gamepad, all tabs (`AgentScripts/Nav34.cs` `["pad", false, ""]`) | PASS | Display 10/10, Graphics 12/12, Audio 6/6, Gameplay 6/6, Controls 0/0; bottom Back; Up ends on the shown tab; out of view 0 |
| 1, 2 | PLAY 6.7, test keyboard, all tabs, Gameplay first (`["kb", false, "first:Gameplay"]`) | PASS | same counts and ends, nothing lost or hidden |
| 4 | Grep library (outside AgentContext notes) for name and GUID `2a3f66fc...` | PASS | 0 hits; only ticket 34 notes name it |
| 4 | Grep test project Assets | FIXED | 2 prefabs (game copies made before 34) held 5 old scripts each, now missing scripts; removed (see below) |
| 3 | Rally read-only review (`git -C ../ProjectRallyShift diff`) | PASS, 1 note | 5 level-select lists, Game Over, Setting Panel, 3 Settings panels moved to AutoSpatialNavigation (VerticalList, loop 1, autoSelect 0); handoff doc updated |
| 5 | TEST on 6.7 | PASS | Settings 313/313 (1 new), Core 39/39; console clean after compile |
| CODE QUALITY | Read library diff b3b722f5..HEAD | PASS after 2 small fixes | see below |

## Found and fixed (commit "34 check:")
1. Dead togglers (builder 4 follow-up). `DeviceRowSetup.Show` added a new `DeviceFamilyVisibilityToggler` each time Fill Rows
   made a Row again; the old one kept no target. `Show` now removes togglers with no target. Test
   `DeviceRowTests.RowMadeAgain_LeavesNoEmptyToggler` failed first (3 togglers), passes now. Developer check: Fill Rows
   (empty tabs, fill) twice on a temporary copy of the test project menu: Gameplay togglers 30 (24 no target) -> 6 -> 6.
2. `TabController.ListenForNavigationBuilt` subscribed twice when the AutoSpatialNavigation sits on the TabController's own
   object (parent and child search both find it), and looked up the parent script twice. Now each script is listened to once.
3. `AutoSpatialNavigation`: screen-rect math was written twice (Links and NestedLists). Links now uses `ScreenRectOf`,
   which keeps the 1-pixel minimum and reuses one corners array.

## Code quality notes (pass)
No `var`, one type per file (NestedList is a private nested record of its partial), largest file 368 lines, no dead code,
no warning hiding (all CS0618 pragmas for the old script are gone). Ticket 33 changes in the range (search folders for the
Settings screen maker) read fine.

## Surprises
- Game copies made before ticket 34 keep the old script as a missing script: 3 warnings per panel each Play, and Unity
  refuses to save that prefab ("missing script") so Fill Rows on it fails. The Settings menu check does not mention it.
  Only the test project had such copies (Rally was switched); I removed them there with
  `SettingsStrangerTest/AgentScripts/Check34RemoveMissing.cs`. Not a library bug list entry: no released copy exists.
- Fill Rows now removes togglers with no target on that panel, also one a developer added by hand and never filled in
  (it did nothing anyway).

## Still open
- Rally's library pointer is at be0ebcfe: it lacks the toggler fix (935b1370) and this check's fixes. Owner: move it to
  this check's commit when committing the Rally changes.
- Not rerun here: 6.3 compile of this check's 3 small code edits (no new API used).

VERDICT: PASS
