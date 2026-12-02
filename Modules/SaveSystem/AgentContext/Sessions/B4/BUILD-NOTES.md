# B4 build notes

## Branch tips before any change (restore: git branch <name> <sha>)
### LIB
      game-management-rework                31011ad01d7e93407cef27da2cd8b92724b5db57 [ahead 279] 13-1bB2d: progress and handover (key check in Play left)
    * main                                  090addb28e6b5ca7b767751d27ebf0ff1406896d [ahead 18] B4: owner go despite ghost race row
      remotes/origin/HEAD                   -> origin/main
      remotes/origin/game-management-rework 1741864e6605c84f6f9e8b803dc44d25a035bfa2 11bE-B1: InputDeviceTracker forgets the last used device at SubsystemRegistration
      remotes/origin/main                   81e4108d5f937689bb8057ebbcd117b51c16dfe2 B2: run notes for mega B stages B1 and B2
### LAB
    * learn       6f3d3dd11e89cf1c62932edf00666158f7817741 B2: library pointer: Rally v1 to v2 converter stage closed (library main 81e4108d)
      main        4af0e8f22a0d052a07884fb285376a8f909a8e98 T0: Initial state of the Abstract Pixel Lab test project
      save-system 32b20565ddb95e3fdaf7d10849659f042cb11380 s
### RALLY
      Cyberpunk-level-v2                     f8afe8fe2eb05e28614dab0c403fa5d2e1e6477f Physics Scripts
      backup/pre-5a-sample-cleanup           5b4a76f591eb44accf921c68c4ac4d584eacc764 Rally: library pointer (docs: README "Relocating objects", glossary, ADR 0006 label IDs) (scene system 4D, stage 7)
    * game-management-rework                 c4652e33b0f839e6610f0b478b3b3c778dc92044 [ahead 10] B3: library pointer: save file format from Editor/Build settings; config Build = compact
      main                                   ddd78f341cf92615cf215a187796e809c6ab72f9 Merge branch 'main' of https://github.com/Abstract-Pixel/ProjectRallyShift
      scene-system-rework                    2fcaacf5f8aa6b617b8ee6d0f96794a553e0adb1 packags
      scene-system-rework-3c                 62ab5f7a7cf8cff8670ee4c3f9b8dc6cc1a8ace3 5B-2: Rally follows the library's renames (SceneManagment to SceneManagement)
      splashscreen                           6a5cff282b41d8e55ac4e776c29965efc1e731fc splashscreen changes
      steaminput-experimental                8a6d46d2f0e667de2f52bf23a4af3ad81eb0d202 Bug fix for setting selection
      trailer-experimental                   93761cfab5d623a72628c8b2a4b846688106d029 fixed cienmatic bugs
      remotes/origin/Cyberpunk-level         b50ce47e1d149b1727f87f9f5ef7ad5fe6064cb5 Art assets / lvl13
      remotes/origin/Cyberpunk-level-v2      f8afe8fe2eb05e28614dab0c403fa5d2e1e6477f Physics Scripts
      remotes/origin/HEAD                    -> origin/main
      remotes/origin/game-management-rework  e900ec4842a2d5d5bddfbcb9f0cd934d25a013bf T04: library pointer: stability gate closed
      remotes/origin/main                    ddd78f341cf92615cf215a187796e809c6ab72f9 Merge branch 'main' of https://github.com/Abstract-Pixel/ProjectRallyShift
      remotes/origin/scene-system-rework     2fcaacf5f8aa6b617b8ee6d0f96794a553e0adb1 packags
      remotes/origin/splashscreen            6a5cff282b41d8e55ac4e776c29965efc1e731fc splashscreen changes
      remotes/origin/steaminput-experimental 8a6d46d2f0e667de2f52bf23a4af3ad81eb0d202 Bug fix for setting selection
      remotes/origin/trailer-experimental    93761cfab5d623a72628c8b2a4b846688106d029 fixed cienmatic bugs
### Library tags
    archive/backup/pre-5a-sample-cleanup
    archive/backup/pre-savesystem-undo
    archive/docs-restyle-sample-rally
    archive/rallyshift
    archive/save-system
    v1.0.0
    v1.0.1
    v1.0.2
    v1.0.3

Lab has no git remote (git remote -v is empty): nothing to push or delete on GitHub for the Lab.

Rally owner file hashes before: rally-owner-hashes-before.txt

## What was done
- Library: pushed main (81e4108d..090addb2). Remote game-management-rework (1741864e) and local (31011ad0) were both in main; deleted both.
- Rally clone: no local rally-save-v1 existed. (Library clone inside Rally has no extra branches.)
- Rally: main was an ancestor of game-management-rework, so main was moved forward (fast-forward, no merge commit) to c4652e33b and pushed (ddd78f341..c4652e33b). Deleted local+GitHub game-management-rework, scene-system-rework; local scene-system-rework-3c (no GitHub copy).
- Rally KEPT backup/pre-5a-sample-cleanup (5b4a76f59): NOT in git branch --merged main, so the rule forbids deleting it. Owner decides.
- Lab: no GitHub remote, so no push. learn already contained save-system; main fast-forwarded to learn (6f3d3dd); both deleted. Lab submodule pointer is still an uncommitted change (not mine, left alone).

## git branch -a after
### /c/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary
    * main
      remotes/origin/HEAD -> origin/main
      remotes/origin/main
### /c/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/../..
    * main
### /c/Users/avig7/Desktop/AllUnity/ActiveProjects/ProjectRallyShift
      Cyberpunk-level-v2
      backup/pre-5a-sample-cleanup
    * main
      splashscreen
      steaminput-experimental
      trailer-experimental
      remotes/origin/Cyberpunk-level
      remotes/origin/Cyberpunk-level-v2
      remotes/origin/HEAD -> origin/main
      remotes/origin/main
      remotes/origin/splashscreen
      remotes/origin/steaminput-experimental
      remotes/origin/trailer-experimental

## Rally merged output before delete
      game-management-rework
    * main
      scene-system-rework
      scene-system-rework-3c
      splashscreen
      steaminput-experimental

## Rally console (after recompile: up_to_date)
0 compile errors. 97 UDR0005 warnings (old). 1 error: 'Failed to handle /api/exec request: Main thread operation timed out after 30000ms' (pipeline timeout, not compile).

## Owner hashes after: 19/19 files identical to rally-owner-hashes-before.txt (sha256sum -c all OK)

## Later delete (2026-12-02, owner asked)
- Rally `splashscreen` (local and GitHub), tip 6a5cff282b41d8e55ac4e776c29965efc1e731fc, was in `git branch --merged main`. Restore: `git branch splashscreen 6a5cff282b41d8e55ac4e776c29965efc1e731fc`
