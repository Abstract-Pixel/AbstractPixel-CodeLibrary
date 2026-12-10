# 34 build notes (CONTINUE)

Built: AutoSpatialNavigation treats every vertical-only ScrollRect under it as one list in hierarchy order (exits found
from the viewport, loop only without an exit, Left/Right left free) and scrolls the selected item's Row into view in
LateUpdate. Scroll math moved into `ScrollRectReveal` (shared with `ScrollSelectionIntoView`). TabController re-applies
"top Row Up goes to the shown tab button" after every navigation build, for every ASN in the menu. Settings template
prefab lost its 5 old components. Settings editor no longer knows the old script (menu check, Fill Rows, card text).

Commits: f344e209 (library main).

Checked:
- TEST: Core 40/40, Settings 311/311 on 6.7 (SettingsStrangerTest). New: NestedListNavigationTests (6), ScrollRectRevealTests (5).
- Compile 6.7: clean, no new warning.

Not checked (UNVERIFIED): Row 2 PLAY (gamepad + keys on a long tab), Row 3 Rally, Row 4 delete, 6.3 compile. Steps in PROGRESS.md Handover.

Surprises:
- Any menu with AutoSpatialNavigation and a vertical ScrollRect now gets list order and scroll-follow, not only Settings.
- Clicking a half-hidden Row in such a menu scrolls it fully into view.
- Fill Rows no longer writes navigation links into the prefab; the menu builds them at run time.
- Settings menu check has no "retired script" state any more; such a menu now reads as "no navigation".

Decided without you: see ticket 34 "Decided without you".

Repo state: library main at f344e209 plus these notes; other dirty files belong to other sessions.
