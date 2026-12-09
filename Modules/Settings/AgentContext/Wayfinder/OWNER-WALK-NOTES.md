# Owner walk notes (2026-12-08)

The owner sets up Settings from a wiped SettingsStrangerTest (Unity 6.7) and notes what to improve. Nothing here is fixed yet.

## Scene toolbar Settings button

1. **State the button can't do yet.** With no Settings Registry in the project, the button is active, but pressing it only writes a Console warning ("the project has no Settings Registry yet…", `SceneSetupRunner.cs:38`). Instead: show it greyed out, with a warning icon on its left, so the developer sees it needs something first. The tooltip names the missing step (run Set Up Settings first).
2. **Show what the button is for.** Add a cog (Settings) icon next to it, so it reads as "this is about Settings" at a glance.
3. **Tooltips for each state** (my suggestion, owner expected the opposite meaning of grey): "Set up Settings in this scene" when active, "Settings is set up in this scene" when greyed out because done.
4. **"Set up scenes on save" says nothing.** The toolbar dropdown item is a tick (on/off) with no explanation, and pressing it gives no feedback. The owner couldn't tell what it does. Menu items can't have tooltips, so:
   - after any toolbar action, show a short note (an Editor notification on the Scene view, for example "Set up scenes on save: ON. Saving a scene now adds the parts Settings needs."); also for "Set up this scene now";
   - make the item name say what it does, or add a "What is this?" item that opens the docs section.
5. **Let developers turn the notes off.** A preference (Project Settings > Abstract Pixel > Settings) with one switch per action note, so a developer who finds them annoying can silence them. Owner's idea: a lock per action.

## Project Settings > Abstract Pixel > Settings, "1. Setup" section

6. **Hide the empty Registry field until there is a Registry.** With no Registry, the section shows a greyed "Game Registry: None (Settings Registry)" field, plus an orange line, plus a grey line that says the same thing again. Three things for one message. With no Registry, show only the status line and the "Open Settings setup" button; show the Registry field once one exists.
7. **Give special notes a proper look.** The grey helper line ("No Registry yet? The Settings setup window copies…") is plain small grey text and easy to miss. Use one styled note box (icon, tinted background, readable text) for hints like this, the same across the Settings editor windows. Also merge it with the orange status line so the message appears once.

## Docs: Quick start page

8. **A button in each step that opens the window it names.** Under step 1, a row like the "Find it in" bar: the menu path as a breadcrumb (Tools > External Project Tools > Save System) and a button "Set Up Save System" on the right. Same for step 2 (Settings > Set Up Settings) and any step that names a menu. The developer clicks instead of hunting through menus. Engine-wide: a docs directive (for example `<!-- action menu "Tools/…/Set Up Save System" "Set Up Save System" -->`) that draws this row, usable by every module.
9. **Press Play and Stop Play on one row.** They are one idea, so put both buttons side by side, with a grey line under them saying which scene they play (for example "Plays the open scene: SampleScene"). Fewer rows, less to read. Make this the engine's standard for play/stop pairs.

## Setup windows (shared engine `EditorModules/Onboarding`, used by Settings, Save System and Game Management)

10. **"Do not open this setup by itself again" is unclear.** It already never opens once the project is set up (`OnboardingOpenOnce.ShouldOpen`); the tick only stops it opening by itself, once per Editor session, while the project is NOT set up yet. Rename to say that (for example "Don't open by itself while Settings isn't set up") and add a tooltip. If setup breaks later, the window opens again unless this is ticked.
11. **Resizable window.** Every window on this shared design can be resized; the steps rail and the page both follow.
12. **"What this step changes" panel is hard to read.** Every path part and file is on its own line in blue, so it reads as a broken list. Show the folder on one line and the files as a short tidy list (icon + name), wrapping only when needed.
13. **Important notes get lost in the middle of the page.** Notes like "the Registry goes to Preload so a build finds it in any folder" and "your Settings are copied here" are plain text mid-page and easy to skip. Show them as Unity-style note boxes (icon, tinted background) at the bottom of the page, fading in. Same note box as item 7.
14. **Step number in the main page.** The big page shows the step title without its number. Show "Step 2 of 6" at the top, or the number next to the title, matching the rail.
15. **Move "Do not show again" to the welcome screen.** It sits on "Pick the folder", which mixes two different jobs. Put it on the welcome screen, above or below the steps list. Tooltip: "Ticked: this window never opens by itself again, even if Settings is not set up." (Replaces item 10's rename.)
16. **Tooltips over notes, everywhere.** Prefer a tooltip to a written note. On "Pick the folder": the list of what gets copied (Registry, menu, Rows, description panel) becomes the folder field's tooltip. Only one thing stays a note there: "The Registry is added to Player Settings > Preloaded Assets, so a build finds it in any folder."
17. **Descriptive labels so no hover is needed.** "Folder" becomes something like "Folder for your Settings files" (Registry, menu, Rows). Aim: the developer knows what a field does from its name alone.
18. **Step 2 ("Registry and Game Copy") covers too many things at once.** The owner could not tell what the step is about. Split the page with small subheadings, one per idea (for example "Your copies", "Registry", "Settings Menu"), each with a line or two and its Select button, instead of one block of paragraphs. Say first, in one line, what this step is for.

## My mistakes in preparing the walk

- **Ultra quality level was left in the project.** The wipe kept ProjectSettings/QualitySettings.asset (and `PC_RPAsset Ultra.asset`) from earlier runs, so step 3 said "Ultra was already a quality level. Nothing changed." The owner could not judge that step. Next clean project: also reset QualitySettings to the template's levels and remove the Ultra pipeline asset. Step 3 still needs a walk from a project without Ultra.

## Settings setup steps 4 to 6 (biggest change of the walk)

19. **New step "Which Settings do you want?" (before the Ultra step).** A picker grouped by Category, numbered, with counts (Display, Graphics, Audio, Gameplay, Controls), like the catalog. Each Setting can be ticked on/off. Package checks on the spot: for example "BroAudio is not installed: volume Settings will only use Unity's Audio Mixer. Keep them that way?" and "Cinemachine is not installed: camera speed, invert and shake will do nothing." Ultra step only shows if Graphics Preset is picked.
20. **Remove the "The menu and Fill Rows" step.** Pressing Next on the picker fills the Registry and builds the menu's Rows for exactly the chosen Settings. Nobody wants a menu without its UI, so no separate button. (Until then, the current page must say plainly: "Adds all 32 Settings to your Registry and a menu row for each, for example Resolution on the Display tab. Don't press it if you want to pick your own Settings.")
21. **"Where the menu goes" is game setup, not system setup.** Turn it into a short numbered checklist: 1. Find the menu (button that selects it in the folder chosen in step 1). 2. Drag it into the scene that shows it. 3. Open it from your own button.
22. **Game management choice on that page.** Under a separator: "Use game management to open and close the menu?" with Yes / No. If Game Management is not set up (or missing), say so with a warning and show the manual way instead.
23. **All set page.** Under the separator, a big green circle with an animated tick and "All set". Then a short, formatted summary (what was made, each line with its path and a Select button) instead of paragraphs. Same "what got set up" layout in every setup window (Save System, Game Management share it).

## Blocker found in Play (2026-12-08)

24. **No EventSystem, so no input at all.** The setup says the Settings Menu prefab "brings its own Canvas, so it needs no parent", so the owner dragged it straight into an empty scene. Unity only adds an EventSystem when you make a Canvas through GameObject > UI, so the scene had none: no keyboard, no controller, clicks do nothing. Owner decision: do NOT add one automatically (every game sets its scene up differently). Instead the setup's last page shows a clear warning: "Make sure your scene has an EventSystem, or the Settings menu gets no mouse, keyboard or controller input." Also in the docs Quick start.
25. **Input choice in setup.** Ask in setup which navigation the menu should support: keyboard, controller, mouse (all on by default).
26. **Scene setup belongs in the setup window.** After Settings setup the scene still needs "Set up this scene" (adds the camera/applier parts). The setup should: show what that is and where the button lives (scene toolbar), offer to do it now for the open scene, and ask the future rule: set up scenes on save automatically, or manually.
27. **My wipe mistake:** the GM sample's "Minimal Game Settings" was still in Player Settings > Preloaded Assets, so Game Management ran and hid the mouse on click (its Play state locks the cursor). Removed 2026-12-08. Next clean project: clear Preloaded Assets too.

## Save System setup window

28. **Different text look from Settings' setup window.** Same shared engine, different formatting: make them match.
29. **Same "Do not open this setup by itself again" problem:** move it to the welcome screen with the tooltip (item 15).
30. **"What this step changes" list:** same broken-lines problem as item 12.
31. **Step 2, Save files list:** number each file, put a horizontal separator between files, and show Unity-style tags (small rounded labels) for Built in / Global / Custom instead of "· built in" text.

## Settings Menu prefab in Edit mode

32. **Show real names in Edit mode.** Dragged into a scene, the menu's rows are blank white bars with "Option A" placeholders; names only appear in Play. Since setup knows which Settings each row holds, the rows should show their Setting's name (and a sensible value) in Edit mode too.
33. **Row backgrounds look like Play mode.** In Edit mode the row backgrounds are solid white; in Play they are semi-transparent. Make Edit mode match Play, so what you see while building is what the player gets.

## Save System as part of Settings setup

34. **Settings setup must not end without the Save System.** Settings save through the Save System, but the setup never made the owner do it; he only remembered from the docs. If the Save System is not set up, Settings setup either runs it as its first step, or its last button says "Set up the Save System next" and opens it. Never end on "All set" while saving isn't set up.
35. **"Press Update" right after Save System setup.** After finishing the Save System setup and pressing Play, the owner was told the Save System config is out of date and to press its Update/generate button, without having touched it. The setup must leave the config fully up to date (generate whatever it needs itself). Reproduce: clean project, Settings setup, then Save System setup, then Play.
36. **Unity's own error, not ours:** "Mismatched state in DefaultScenario, was Starting but expected Idle" (`Unity.PlayMode.Editor.DefaultScenario`) is from Unity 6.7 beta's Play Mode scenario code. Note it in Troubleshooting as harmless so developers don't blame Settings; check whether it repeats on b12+.
37. **Package warnings belong in setup, not first Play.** The owner only learned Camera Shake (and the camera speed/invert Settings) need Cinemachine 3 from a Console warning in Play. In the Settings picker (item 19), a Setting whose package is missing shows a warning icon; hovering says "Needs Cinemachine 3 (com.unity.cinemachine): keeps its value but changes nothing until installed." The All set page lists the same warnings again under one heading ("These Settings need a package"), with an Install button where possible.

## Second blocker in Play, and menu polish

38. **Game Management runs in a project that never set it up (real bug, Game Management).** In the Editor, `GameManagementSettingsAssets.Find` falls back to any settings asset in a package, so with no project settings it picks the Minimal Game sample's settings and runs that sample's states in every scene. Its Play state locks and hides the cursor: the owner's mouse stops working. A project that has not run Game Management setup must not run Game Management at all (the package fallback should only apply when a sample scene is open, or be removed).
39. **Brightness does nothing: camera post-processing is off.** A camera made by Unity's default scene has no URP camera data, so post-processing is off and the Settings Volume (brightness, motion blur) has no effect. The scene toolbar still shows the scene as fully set up. Settings scene setup should turn on Post Processing on the main camera (or count it as a missing part and offer to fix it).
40. **"Reset this tab" has no hover or press feedback**, and the description panel does not say what it does when it is selected ("Resets every Setting on the Display tab to its default").
41. **Subheadings in long tabs.** The Graphics tab is one long list. Group Rows under small subheadings (for example Quality, Anti-aliasing, Upscaling). Make it an option on the Settings Page (subheadings on/off).
42. **Hold-to-repeat on the D-pad between rows.** Holding D-pad down should move to the next row, then repeat faster the longer it is held, and wrap from the last row to the first. Today holding does nothing more than one press.
43. **Open/close needs a ready-made script, not manual On Click wiring.** "Open and close with no code" is three manual UnityEvent bindings plus switching Content off by hand: tedious and easy to get wrong. Ship one small component on the menu (for example "Settings Menu Opener"): drag your Settings button and the menu's Back button into it and it wires open/close, starts with Content off, closes on Escape / gamepad B, and gives focus back to the button that opened it. The docs page becomes "add this component, drag two buttons". Keep the manual way as a note for people who want it.
44. **Escape / gamepad B (Circle) / Menu button do not trigger Back.** The menu has full keyboard, controller and mouse navigation but no cancel-to-back. Today it needs the sample's `CloseSettingsOnCancel` script, which setup never mentions. The opener component (item 43) handles cancel by default, with a field for which actions count as cancel.
45. **Hold-to-repeat for keyboard arrows too** (same as item 42 for D-pad), with a project setting to turn hold-to-repeat on or off.
46. **Stutter when changing tabs with the keyboard.** Row alpha flickers and selection jumps for a moment when switching tabs by keyboard; not seen with a controller. Reproduce in SettingsStrangerTest, keyboard tab switching on the Graphics/Display tabs.
47. **Scene setup turns on camera post-processing** (confirms item 39): the toolbar's scene setup switches Post Processing on for the cameras the Settings affect. Brightness worked once it was on.
48. **The Back button can't be reached by keyboard or controller navigation.** Only a mouse click works. Back must be in the navigation (reachable from the rows and tabs) and must work with Submit.

# Owner walk 2 (2026-12-08), after ticket 24

## Setup windows (shared engine and Settings flow)
49. **Paths cut with "..." in "What this step changes".** Abbreviating is worse. Show the folder and file name formatted (folder dim, file name bright), wrapping at "/" when the panel is narrow, never cut.
50. **Step circle not vertically centred** on the logo/separator row. Centre it on the header row.
51. **Folder path missing a slash:** the page shows `Assets/ProjectServicesSettings/Settings Registry.asset` (should be `Assets/ProjectServices/Settings/...`). Real bug in how the path is joined. Important paths get a clear format (monospace chip with a Select button).
52. **Install button for missing packages.** Under a package warning (Cinemachine, BroAudio…), a button "Install Cinemachine" that adds it with the Package Manager (only for packages Unity can add by name; BroAudio links to its Asset Store page).
53. **Picker: one collapsible section per Category, collapsed by default,** header shows the Category and "N of M picked", with an all/none tick; inside, a table (number, name, warning icon). Must stay usable with 80+ Settings.
54. **Resize bar:** thinner line; turns white while dragging (and lighter on hover).
55. **Game Management setup window has no steps list on the left.** Give it the same rail as Settings and Save System.
56. **"Use game management?" Yes:** the note updates to say Game Management setup runs next, after Settings, if it is not set up yet.
57. **Required setups as steps, not a button.** Replace "Save your Settings" with a chain: the steps list shows the setups this one depends on or chose (Save System always if missing, Game Management if Yes), numbered and joined by a connecting line ("1 Settings → 2 Save System → 3 Game Management"). Settings cannot be finished until those are done; Next opens each one in order, and "Do not show again" never blocks a required one. The All set page shows the whole chain ticked.
58. **Bug: Save System setup restarts after its "save files" step.** That step writes scripts, Unity recompiles, and after the reload every setup window starts again from the beginning. Windows must keep their place through a script reload (store the step and choices, resume after reload).

## Settings menu in Play
59. **Row backgrounds too faint** when not hovered: almost invisible. Raise the resting opacity so each row reads as a row.
60. **Sliders not lined up** with the dropdowns: slider + value should fill the same right-hand column, same width and right edge as the dropdowns.
61. **Subheadings look like rows.** Colour them like the DESCRIPTION title (accent orange) and about 15% bigger.
62. **"Reset this tab" still has no hover or press feedback** (item 40 not really fixed). Check it with the real mouse and controller.
63. **Settings Menu Opener options:** a choice for what happens to the open button while the menu is open: nothing, hide the button, or hide a chosen object (for example its whole Canvas). Default: hide the button's own Canvas? Owner wants it optional; default = hide the button.

## Docs
64. **Play/Stop row not aligned** with the numbered steps above it: it sits at the page's left edge instead of under the step text. Indent it like the step content (and like the menu-path rows).
65. **Chain look (owner's design for item 57).** On the page (not only the rail), a vertical chain: numbered circles joined by a line running down, one per required setup ("1 Settings", "2 Save System", "3 Game Management"), each with its button. A setup still to do: circle and line in a muted yellow, button active. When it finishes: circle animates to green with a tick, the line below turns green, and its button greys out (done). The next setup to do is the highlighted one. Header line: "To make sure Settings works, set these up."


# Owner walk 3 (2026-12-09), after ticket 25

Stills: `tickets/26-stills/` (owner-menu-overlap.png, owner-picker-plain.png, owner-all-set.png).

66. **Settings menu (uGUI) breaks when resized.** In a wide, short Game view the "Quality" subheading overlaps the tab buttons, the scroll list runs into the Back button, and a stray empty box floats mid-screen. The menu must be truly responsive (anchors, layout groups, Canvas Scaler with a sensible match width/height, flexible scroll area) for at least 1280x800 (Steam Deck 16:10), 1920x1080 and 1280x720 (16:9), 2560x1080 (21:9) and a short wide Editor Game view like the owner's still. No overlap, no clipping, the scroll list fills the space between the tabs and Back. Find and fix or remove the stray box. Fix it in the shipped prefab(s) and in whatever Fill Rows / setup generates. Stills at every resolution of every tab.
67. **Setup picker ("Which Settings do you want?") looks plain.** Make it like the docs' header + table style: each Category section is a styled header (Category name, "N of M picked", All/None), then a real table with a header row (#, Setting, Package, Picked), zebra rows, a warning icon for a missing package with a tooltip. Collapsible, usable with 80+ Settings.
68. **All set page: boxes and numbering.** "What was set up" goes in its own box (tidy list with path chips and Select buttons). "These Settings need a package" becomes a numbered list of boxes: 1. Cinemachine (warning plus Install Cinemachine button inside), separator, 2. EventSystem warning. Match the Game Management setup's All set layout and use the same shared engine part for both.
69. **Missing slash, seen again (item 51).** `owner-all-set.png` shows `Assets/ProjectServicesSettings/Settings Registry.asset`. Find where the default folder or a joined path loses the "/" (default folder values, `Path.Combine` vs string concat, trimmed trailing slashes, the folder field). Reproduce from a wipe copy with the default folder untouched.
70. **Game Management setup, Ctrl+Z.** Pick project-wide actions; it warns that Escape / gamepad cancel actions are missing and offers to add them; after adding it says Ctrl+Z undoes it. After Ctrl+Z the actions are gone but the page still says "added" instead of showing the missing-actions box again. The page must re-check the real input actions asset after undo (Undo.undoRedoPerformed or refresh on focus) and show the right state.
71. **Game Management "What this step changes" shows nothing** of what its steps change. Fill it for every Game Management step like Settings and Save System do.
72. **Setup window footer: Back and Next squished on step 3 (picker).** `owner-footer-squished.png` shows both buttons crushed to thin bars under the long picker table. The footer must keep its full height on every step: fixed footer outside the scroll area, only the page content scrolls. Check every step of the Settings, Save System and Game Management setup windows at a small and a large window size.
