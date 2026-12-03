# Ticket 01: what the owner approved (2026-12-03)

Done in the planning session, not by a builder. The look rules are in `AC/SETTINGS-PAGE-STYLE.md`; this file keeps the
owner's remarks in order, so later tickets know why each rule exists.

Approval, quoted: "Perfect ship it write the plan documents accordingly especially the styling".

## Owner remarks, in order

1. HTML mock: "I can't tell through html", make it in Unity.
2. Runtime-panel mock: "This is horrible", use the same styling as the scene system or game management Project
   Settings, light colour styling, Project Settings page only first.
3. Game management styled page: "I really like this". Wants indexing, an opened Setting, and tabs as "one long box
   with consecutive buttons".
4. "Copy indexing like the game management" (≡ handle plus number badge).
5. Each Setting's metadata needs its own foldouts (not grouping inside tabs). Min and max in one slider; choose the
   Default on the slider itself, not a separate row. Search bar full width. Tint more transparent, subtle.
6. Rows need styling that separates 2, 3 and 4, like game management.
7. Join the ⋯ button into the row; rows not so dark (they looked like input fields); a slight outline tint; vertical
   separators between the columns. Asked what "nothing" meant: now "No scene setup needed".
8. Boxed foldouts like game management's state inspector. The opened box has no indent, runs from the tick box to the
   ⋯ button, one outline only, joined to its row.
9. "Perfect ship it".

Not shown to the owner: the Preset table and the copy window. They follow the same rules; the owner sees them at the
M4 milestone.

## How the stills were taken

The Lab's Unity 7 crashes on `capture editor_window`, and Rally's older Pipeline package has no editor-window capture.
The stills were taken in Rally's Editor (Unity 6.3) with `InternalEditorUtility.ReadScreenPixel` over a floating
prototype window (via `unity command eval`). Checkers may use the same way for editor stills on Rally.
