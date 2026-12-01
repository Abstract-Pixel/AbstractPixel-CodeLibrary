START-READ: about 143k (ticket, CHECKER.md, PIPELINE.md, notes and the repo-status output)

# Checks: ticket 14, stages 1 to 3 (checker, one session)

Commits checked: db7e281, da0cac4, db68448 on library main, base 4c5fc9d. Lab, Unity 7 alpha.

| # | Check | Input | Result | Evidence |
|---|---|---|---|---|
| 1 | Module EditMode tests | real run | PASS | 573 of 573 (the builder said 574; the run lists 573 and 0 failures) |
| 2 | Scene docs guard | real run | PASS | `AbstractPixel.SceneManagement.Documentation.Tests.Editor` 31 of 31 |
| 3 | Docs engine tests | real run | PASS | 72 of 72 |
| 4 | `lint_gm.sh --since 4c5fc9d` | script | PASS | 70 files, 0 errors, 0 warnings |
| 5 | Links and anchors on all pages (new pages included) | test `EveryLinkAndAnchorResolves` over `AllTopics()` | PASS | Contents entries, terms and Learn more topics are tested too |
| 6 | Stills at 760 px: home, set-up-a-game, `api/gamestates`, troubleshooting | real window, EditorProbe.Grab, read by me | PASS with findings | `still-*-760*.png`. Layout, pill, foldouts and picture marks look right. See B1 (toolbar crowded) and "Found and fixed" |
| 7 | Five clicks: settings "?", find-a-problem "Learn more", state inspector "?", onboarding "Learn more", Preferences "?" | click sent to the real button (`Clickable` call), not a mouse | PASS for four; Preferences by call only | topics opened: `guide/set-up-a-game#the-project-settings-page`, `reference/find-a-problem#state-not-in-the-state-list`, `guide/set-up-a-game#the-state-inspector`, `guide/set-up-a-game#setup-paths`, `guide/set-up-a-game#preferences` |
| 8 | The five at 480, 760 and 1200 px | window sized before the click | PASS | every click opened the right topic at all three widths |
| 9 | The same after a script reload (`script recompile`) | simulated click | PASS | settings 480, problem 760, inspector 1200, onboarding 760, Preferences 480 |
| 10 | Window docked | | NOT POSSIBLE UNATTENDED | a dock layout changed by hand. The first still opened inside the main window (x 0, y 26), the rest floated |
| 11 | Preferences "?" is an IMGUI button | | NOT POSSIBLE UNATTENDED | a click cannot be sent to it. `GameManagementDocs.Open(Preferences)` opens the right page, so the target is right |
| 12 | Coverage test fails when a type page is removed | planted: removed `api/StateSO.md`, ran, restored | PASS | `EveryPublicRuntimeTypeHasAPage` failed naming `AbstractPixel.GameManagement.StateSO`; `EveryTypeThatOwnsAPageHasItsFile` and `EveryContentsEntryOpensAPage` failed too. Page restored, tests green, tree clean (git status) |
| 13 | Five `///` comments read cold | read next to the code | 3 wrong, 2 right | see Comments |
| 14 | Troubleshooting messages word for word | script: split each message at NAME, look in MESSAGES.md and in the Runtime and Editor source | PASS for all 18 | rows 1 to 4, 7 and 8 also match MESSAGES.md. The journal refusal reasons were missing (fixed) |
| 15 | Every code block is real code | Rule 11 test, plus reading | PASS | every block is a `source=lib:` fence except one `text` picture of the rank rule |
| 16 | Final full module run after the last edits | | NOT CHECKED | the Lab Editor opened a "Scene(s) Have Been Modified" dialog (scene Minimal Game) when the run started. I did not dismiss it: Save or Don't Save is a choice about unsaved Lab work, and the auto-mode check refused the click. The last edits are an attribute and comments; the Editor and Editor.Documentation assemblies compiled (FRESH) |
| 17 | Rally 6.3 compile | | NOT CHECKED | stage 5 covers it, as the task said |

## Comments (check 13)

| Member | Verdict |
|---|---|
| `StateSO.Parents` "Empty means a main state." | right (the machine tests `Parents.Count > 0`) |
| `GameStates.HasMachine` "Reading it never creates one." | right |
| `StateButtonRequester.Enter/Leave` "Opens/Closes the state." | wrong: it only asks and the rules can refuse. Fixed |
| `UnityEffectSink.Apply` "Sets the time scale, cursor, HUD and input maps to these effects." | wrong: null fields stay as they are, and a throwing step comes back as an AggregateException after the others ran. Fixed |
| `TransitionRecord.Time` "Real time of the step in seconds." | vague (it is seconds since start, from the clock). Fixed |

## Found and fixed (commits tagged 14-3c)

- The API types were not in the contents tree (49 pages reachable only by a few links). They now sit under the API heading, grouped like the Scene docs types.
- Troubleshooting had no section for the journal's Refused reasons, though Get started sends the reader there (DOCS-QUALITY-BAR rule 10). Added five reasons, each checked by the Rule 10 test.
- The coverage test crashed with a null error on a page deleted a moment ago. It now names the missing type.
- The three wrong comments above.
- `GameManagementHelp` (new in stage 1) and `GameManagementApiTypes` (new in stage 3) lacked `NoAutoStaticsCleanup`, so Unity 7 reported UAL0010 and UAL0013 for both. Added behind `UNITY_7000_0_OR_NEWER`. `GameManagementDocs.cs` carried two summary blocks on the class; merged into one.
