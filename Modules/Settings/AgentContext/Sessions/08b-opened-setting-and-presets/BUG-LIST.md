# 08b bug list

## B1 List fields inside an opened Setting draw squashed (FIXED a5de5faa, checker B)
- What: a list field in the opened Setting (Master Volume's Target Mixer Groups; likely also a list Setting's
  Options list when expanded) shows its items in a box about 10 px tall. The items scroll inside it and can barely be
  clicked.
- Where: `Editor/SettingsPage/Opened/ValueFoldout.cs` (`AddKindFields`, and `AddList`'s Options field) — plain
  `PropertyField` on an array, inside `BoxedFoldout` inside the page's ScrollView.
- Steps: Rally, Project Settings > Abstract Pixel > Settings, search "Master", open Master Volume, look at Target
  Mixer Groups (expanded).
- Expected: both elements and the + / − footer visible, like the normal Inspector.
- Actual: the list's inner ScrollView is 14 px tall while its content is 44 px (`ListProbe.cs.txt` measures it). With
  `flexShrink = 0` on the inner ScrollView the items show, but the ListView stays 90 px and its footer then overlaps
  the next field (stills/checkA-mixer-list-squashed.png, checkA-mixer-list-liveshrinkfix.png).
- Ideas (not tried): draw the kind's own fields in one `IMGUIContainer` with `EditorGUILayout.PropertyField(child, true)`
  (the old flat list drew them that way and lists were fine), or find which parent pins the ListView height.
- Note: my still script's old Scroll step also scrolled the list's inner ScrollView and Unity keeps that scroll in
  view data; the fixed script (PageStill.cs.txt) skips lists. The squash stays with scroll 0.
- Rows to rerun: 4 (Value foldout per kind), 11/12 stills if retaken.

## B2 Picker on the All tab still lists each type once per Category (FIXED a5de5faa, checker B)
- What: the orchestrator asked for one entry per type. A Setting type has no home Category in code, so the All tab
  shows a folder per Category with every type in each. I made the entries say where they go
  ("Camera Shake Setting (into Display)"), so search no longer shows five identical lines.
- Choice for checker B / orchestrator: keep the labelled entries, or give each type a home Category (for example from
  the library's template Registry) and list it once.
- Rows to rerun: 6.

## Checker B fixes
- B1: list fields (kind fields and a list Setting's Options) are drawn by an `IMGUIContainer` with `EditorGUILayout.PropertyField(list, true)`. Rally stills: stills/checkB-mixer-list-760.png (both mixer groups and + / -), stills/checkB-options-list-760.png (Screen Mode's Option Values).
- B2: choice made: on the All tab each type is listed once and opens to its five Categories (entries "X into Display" so search names both). A home Category per type would need a runtime change in about 30 Setting classes; not worth it for one picker. Rally tree dump: 5 types, each once.
- B3 (new, FIXED 7d6fe6e2): the picker offered "Test Toggle Setting" from `AbstractPixel.Settings.PlayModeTests` (the filter only skipped names ending ".Tests"). Test first: `AddSettingTests.ChoicesSkipEveryTestAssembly` failed, then passed.
