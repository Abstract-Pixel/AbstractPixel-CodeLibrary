# 09 builder notes (batch 2)

Built: OnboardingBuilder.MakeMenus split (MakeMenus, MakeSettingsMenu, SharedWiring). Menu root fix. Unused prefabs removed.

Commits: 3b251c61, 1c1e92c2, 7956daf9 (library main).

Checked:
- TEST: Settings EditMode 138/138, GM EditMode 581/581 (after the split). Lint Settings 0 errors, GM 24 (26 before).
- PLAY Ultra (GmStrangerTest 6.7, restored fresh): real click Create Settings, real folder picker, Quality = Mobile,PC,Ultra,
  last page names Ultra, Registry in Preloaded Assets. Evidence: PROGRESS.md row, Create Settings last-page text.
- LOOK card 1: stills/b2-01-settings-page-card1.png.
- PLAY menu standalone (DESIGN 11.2): Fill Rows by real click on 4 tabs, second press adds nothing; Settings opens by an
  On Click SetActive entry; Rows bind; keyboard picks the Display tab then Rows; Back closes. stills/b2-02..04.

Not checked (UNVERIFIED): Rally compile; must-have 6 hand-over; 7-9 both orders; int slider PLAY (Template has no int
Setting); DESIGN 10 steps 2-4, 7, 8. Steps in PROGRESS.md Handover (batch 2).

Surprises:
- The library menu prefab's root was saved at scale 0 and size 0. Under a game's Canvas the whole menu was invisible.
  It now fills its parent at scale 1 (still works as a top-level Canvas).
- Deleted 4 old prefabs (IndividualPrefabs/AllPanels/*, BaseSettingPanel) that nothing used. They pointed at Rally-only
  Rows and gave 4 import errors in every fresh project.
- The menu has no background, and the FPS counter Row is labelled "Screen Space Ambient Occlusion" (open findings).

Decided without you:
- GmStrangerTest (restored fresh from git) served as the scratch project, instead of a new project outside every repo.
- The scratch copy of the menu got the same root fix by hand; its scene instance's root was set to fill the Canvas.

Repo state: library main at 7956daf9 + this notes commit. Lab: unchanged by batch 2 (QualitySettings etc. predate it).
GmStrangerTest: Assets/GameSettings, Assets/Scenes/SettingsCold.unity, PC_RPAsset Ultra, Quality Ultra (kept for batch 3).
