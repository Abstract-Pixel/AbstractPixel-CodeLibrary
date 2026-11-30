# Owner walk: Game Management, mega ticket 13 (stage 4)

This is the list of things no machine could check. A person has to press real keys, hold a real gamepad, look with eyes and listen with ears.
Time: about 90 minutes in all. Do group A and B first (about 35 minutes). Each group stands alone, so you can stop after any group.

Bring: a real mouse, a real keyboard, a real gamepad (Xbox type is fine), headphones or speakers.
Keep the Unity Editor window in front (focused) while you press keys. If it is not in front, Unity drops the key and you see nothing.

Words used here:
- **Lab** = the Abstract Pixel Lab Unity project. **Rally** = ProjectRallyShift.
- **Sample 01** = the Minimal Game sample scene of Game Management.
- **Stack** = the list of open states. Play is at the bottom, Pause sits on top of it, Settings on top of Pause.
- **Dev player** = a Windows build marked "Development" (it keeps the debug tools).
- **Overlay** = the small debug box drawn over the game (key F8 in Sample 01).
- **Refusal** = the machine says "no" to a state request. It shows in the debugger journal.

How to fill it in: write `PASS`, `FAIL` or `NOTE` in the Result column (a note can be one short line). Details at the end of this file.
Row text ends with a short tag in [ ] that says where the row came from.

## A. Sample 01 with real mouse, keyboard and gamepad (about 20 min)

Open Sample 01 in the Lab and press Play. Do each row once with keyboard, once with gamepad, once with mouse where the row says so.
First check the real keys in the sample's input asset: Pause = Esc, gamepad Start, left Share/Select. Back = Backspace, gamepad East. Write the real ones in a NOTE if they differ.

| Id | What to do | What you should see | Result |
|---|---|---|---|
| W1 | Press Play. Look at the Game view and the Console. [scenarios W45] | The first state is active. HUD, cursor and time match it. No warning in the Console. | [ ] |
| W2 | Pause with Esc. Resume with Esc. Then pause with gamepad Start, resume with Start. Then pause with Share/Select. Then pause and click the Resume button with the mouse. [W46] | Pause menu shows (after its delay, if it has one). Time stops (0). Resume brings Play back. All 3 devices work the same. | [ ] |
| W3 | Pause, click Settings with the mouse. Close it with Backspace, then again with gamepad East, then again with the Back button. [W47] | Settings opens over Pause. The Pause menu hides while Settings is on top and comes back after Back. East and Backspace close Settings only, not Pause. | [ ] |
| W4 | With Pause open, press the Play key (if the sample has one). [stage 2 proof] | Nothing happens. The Console says one line: Play is active, but Pause is on top of it. | [ ] |
| W5 | Trigger Game Over (the sample's trigger). Press Pause during the wait. Then wait for the Game Over menu. [W48] | Menu shows after the delay. Pause is refused during the delay. | [ ] |
| W6 | Trigger Game Win. Click Retry. Then Win again and click Next. [W49] | Scene changes. The old state is left. Play is back on the new scene. | [ ] |
| W7 | Spam Esc, Backspace and Retry for 5 seconds, on keyboard, then on gamepad. [W50] | No error in the Console. Journal shows ordered refusals. Time ends at a sensible value (not stuck at 0). | [ ] |
| W8 | Press Pause while a scene is loading, and during a Game Over wait. [W51] | Refused (or gated), never opens a state while loading. | [ ] |
| W9 | Move the mouse, then touch the gamepad stick, then the mouse again, while paused and while playing. [W52] | Cursor shows or hides by the state's rule. No watchdog warning (the watchdog is the helper that warns about odd input or cursor). | [ ] |
| W10 | Open the debugger overlay (F8, and the gamepad action if there is one) in each state. [W53] | It opens in every state, also when the Player input map is off. It shows the stack and the last refusal. | [ ] |
| W11 | Open the Game State Debugger window from the menu. Click rows. Click a requester. Press Stop. [W54] | Rows and details work. No error after a scene change or Stop. No old rows after Stop. | [ ] |
| W12 | Press Esc in the Game view in Play (the Editor frees the cursor with Esc). Wait 5 seconds. Read the Console. [E: real Esc cursor unlock] | No `[Game management]` warning about the cursor. | [ ] |
| W13 | Play with a physical gamepad only for 10 seconds in Settings and in Play (no mouse). [ticket 10] | The cursor hides. No warning for over 5 seconds. | [ ] |

## B. Stage 1 rows that stayed open (about 25 min)

| Id | What to do | What you should see | Result |
|---|---|---|---|
| W14 | Open a state that has an input asset with 12 maps (or make one). Open it in the Inspector at 480 px wide. [stage 1 C1-12] | "Input maps" group does not clip. All 12 rows readable. | [ ] |
| W15 | Give a map a very long name (40+ letters). Look at the same group at 480 px. [C1-12] | Name is cut with "..." or wraps. Buttons stay visible. | [ ] |
| W16 | Open the Setup window (Project Settings, Game Management, set up). Go to the Input page. Look at 480, 760 and 1200 px. Do NOT press the "Add a Pause action" button on the Lab asset. [C1-13] | Text and the amber row fit. Button wraps at 480. Nothing is cut off. | [ ] |
| W17 | On the Setup last page, read the manual steps and the TextMesh Pro warning. [A4] | Numbered steps, warning icon, easy to follow. Nothing says "Nothing left". | [ ] |
| W18 | In the state inspector, turn "Is sub-state" off on a state that has parents. Then press Ctrl+Z. [e7, F29] | A note says N parents were removed and Ctrl+Z brings them back. Ctrl+Z really brings them back. | [ ] |
| W19 | In the Inspector, look at the "Toggle input actions" list note. [B6] | The note reads clearly. One note per list, not repeated. | [ ] |
| W20 | Break on purpose, case 3 (a state that is "by design" silent). Then cases 8, 11, 12 from `stage-1/MESSAGES.md`: do the break and read the first place you look (Problems row, Console, debugger). [C1-6] | The message says what is wrong, where, and how to fix it, with no code reading. (Cases 3 and 11 are meant to stay quiet: write NOTE if you disagree.) | [ ] |
| W21 | Row 14 with real keys: copy one Rally state into the Lab, give it input map rules (one map On, one Off), press Play, change states by key. [B2a-6] | Listed maps follow the rules. A map you did not list is never touched. | [ ] |
| W22 | Compile the library in a Unity 6.3 or Unity 7 project that does NOT have the Timeline package. [D01, A5, C1-2] | No compile error (the help editor must not need Timeline). Unity 6.7 cannot test this, because 6.7 has Timeline built in. | [ ] |
| W23 | With a real gamepad: menu navigation, Pause, Back and the Submit button with the overlay shown and hidden. [11h row 8] | Same result in both modes. Back leaves one step at a time. | [ ] |

## C. Stage 2: Rally (about 30 min, needs a new dev player build)

The old player build is stale. Build a new Development player first (Rally: BuildOneLevelPlayer, Dev). Back up your TMP font assets and `RallyGameStateCatalog.asset` before you open Rally (Unity rewrites fonts).
Reminder: Rally's library clone is on rally-save-v1 and does not have fix 8573468 (see Decisions 2). Rows W26 to W28 only work after that move, or with Rally's own pause request.

| Id | What to do | What you should see | Result |
|---|---|---|---|
| W24 | P8: in the dev player, repeat main menu to level select to level to Pause to Game Over, first with the overlay shown, then hidden. [11f P8, S2-14] | The game acts the same both ways. Mouse and gamepad menu moves are not blocked. | [ ] |
| W25 | P2 to P7 again in the new player: main menu to level (through loading); driving; Pause, Settings, Back, Resume with keyboard and then gamepad; a refused request; bomb timer Game Over then Retry; win then quit to main menu (do NOT press Next Level). [S2-14] | Stack and effects follow the states. Overlay is not doubled after a scene change. Last refusal shows its reason. | [ ] |
| W26 | Pause proof in the dev player: press Esc, then gamepad Start. Press each again to close. [owner addition 2, 2b] | Esc and Start both open Pause, and the same key closes it. | [ ] |
| W27 | With Pause open, press gamepad East (O). Then open Settings from Pause and press East. [2b] | East closes Settings only, then a second East closes Pause. East never opens Pause. | [ ] |
| W28 | In Play with no Pause open, press the Play key (if any). With Pause on top, press it again. [S2-21] | Pause on top: the Play key does nothing, and the Console says so. | [ ] |
| W29 | Open Rally in the Editor. Walk R1 to R8 in `Wayfinder/mega-07-09/RALLY-DOGFOOD.md`: R1 settings page, R2 state inspector, R3 state field drawer, R4 Scene System page, R5 onboarding (do NOT press Finish), R6 debugger card, R7 overlay in Play, R8 debugger window in Play. [S2-25] | Each R row looks and works as that file says. Write the R number of any row that fails. | [ ] |
| W30 | Rally dev player: in the Console log read for a watchdog warning at the main menu. [B2] | No watchdog warning. (If it shows, it is old Rally behaviour: PlayerInputProvider.Awake, not new.) | [ ] |

## D. Items marked NOT POSSIBLE UNATTENDED (stage 11b-E, about 15 min)

| Id | What to do | What you should see | Result |
|---|---|---|---|
| W31 | Listen: Sample 01 or Lab scene with a `GameStateAudioTrigger` that plays a looping sound on Pause. Open Pause, open Settings, press Back, then leave Pause. Needs BroAudio. [e19, F12] | Loop starts once when Pause opens. It keeps playing under Settings and after Back. It stops when Pause leaves. Never doubles. | [ ] |
| W32 | Listen in Rally: music ducking when Pause opens and closes. [11h row 9] | Music gets quieter on open and returns on close. | [ ] |
| W33 | Run a Development player of the Lab (Sample 01 build) and press F8. Also with the settings asset missing at first. [e18, F25] | The overlay opens in the player. | [ ] |
| W34 | In the Editor, click each Problems fix button with the mouse. Click one twice fast. Click after undoing a reorder. [W17, e-list] | Fix applies to the right row. No error. | [ ] |
| W35 | Undo and Redo (Ctrl+Z, Ctrl+Y) after each edit on the settings page and the inspector. [W18] | Page and inspector follow every step. | [ ] |
| W36 | Try to open Pause, then request a state that ranks lower, to cause a refusal. Read the F19 refusal box by eye. Also run Setup twice. [F19] | The box tells the reason and the fix. Setup adds nothing a second time. | [ ] |
| W37 | Settings page with 100 generated states: drag one state row to a new place with the mouse. [e12] | Stays smooth. No stutter. Rank text equals the Play result. | [ ] |
| W38 | Open Settings from Pause by mouse click in Sample 01. Check the cursor as a mouse player. [F26, e12] | Cursor shows and works. | [ ] |
| W39 | Start a Development build and cancel it with the progress bar Cancel button. Then look in Project Settings, Player, Preloaded Assets. [e17] | No debugger asset is left in Preloaded Assets after the cancel. | [ ] |
| W40 | Steam Deck only: show the overlay for the first time and look at the frame rate. [e16] | No big drop on first show. | [ ] |

## E. Stranger rules never played, and open stranger difficulties (about 15 min)

The stranger only played rule 1 (start screen). Build a tiny game from the README (about 10 minutes with the Setup window) and play rules 2, 3, 5, 6.

| Id | What to do | What you should see | Result |
|---|---|---|---|
| W41 | Rule 2: collect all 8 coins. [stranger rule 2] | Win screen with Retry and Main Menu. | [ ] |
| W42 | Rule 3: fall off the platform. [rule 3] | Game Over screen with Retry and Main Menu. | [ ] |
| W43 | Rule 5: open Settings from the start screen, Back; open it from Pause, Back. [rule 5] | Back returns to the screen you came from. | [ ] |
| W44 | Rule 6: click Retry, then Main Menu. [rule 6] | Retry restarts the game. Main Menu returns to the start screen. | [ ] |
| W45 | D22: do the stranger's case. The ball left the platform, then the game reset and no Game Over showed. Check the Game State Debugger journal. [D22] | Game Over shows. If not, copy the journal lines into a NOTE. (It was judged "not a defect" by reading code, never replayed.) | [ ] |
| W46 | D21: first click after Play says "NO ACTIVE BUTTON NAMED Start Game Button". [D21] | No such message. Say if you ever see it. (The text is not in the library.) | [ ] |
| W47 | D07: look at the two "Include a Settings screen" toggles in Setup. [D07] | You can tell them apart. If not, NOTE it. | [ ] |
| W48 | D17: the Start button says "Start" and the title says "Game Name". [D17] | NOTE: the Setup window does not ask for names. Decide if it should. | [ ] |
| W49 | D09: type `t:StateSO` in the Project search. [D09] | Each state shows once. (Known: Unity lists each twice. Not our bug.) | [ ] |

## F. Stage 3: shared docs window (about 10 min)

| Id | What to do | What you should see | Result |
|---|---|---|---|
| W50 | Close the docs window. Click a "?" or "Learn more" button. Watch for 3 seconds. [B1, old bug] | The right page opens. Known bug: after about 1 second it jumps to the last page you chose in the contents tree. Write PASS if it stays, FAIL if it jumps. | [ ] |
| W51 | Dock the docs window. Close the whole Unity Editor. Open it again. [C7] | The docs window is still docked, on the same page. | [ ] |
| W52 | In the docs window click the "Open script in IDE" chip. [C9] | Your IDE opens on that script. (Click it on purpose; tests only covered the code.) | [ ] |
| W53 | Open Rally in the Editor (Unity 6.3) and wait for the compile. [C4c] | Console has 0 compile errors from the docs engine. | [ ] |

## Decisions only you can make

1. **Port Rally to save v2, or keep a save v1 branch.**
   - Port: the clone on `rally-save-v1` goes away. Rally needs new save code in `RunLeaderboardManager`, `LevelGhostSaveLibrary`, `AchievementSaveOrchestrator`, `RallyLevelManager`, `RallylevelUIManager`, `InputSettingsSavable`. After that Rally compiles on library `main` (18 errors today) and uses all new fixes.
   - Keep v1: Rally keeps working with old saves. It stays on a local branch with old library modules and does not get new fixes unless you copy them. Two branches cost more care.
2. **Move Rally's library clone to a commit that has fix 8573468** (the input fix).
   - Yes: Start opens Pause even if Start is also a Leave key, with no Input Toggle Requester. You also get the rest of the stage 1 input work.
   - No: Rally keeps its own pause request. That setup works today, but without the fix a Pause from the state's own Start key fails.
3. **Fix the old docs bug B1** (about 20 lines in `DocsContentsTree`).
   - Yes: "?" opens the page you asked for and stays. Scene docs change slightly: the tree no longer opens the last saved page by itself on a cold open.
   - No: the page jumps after about 1 second when the window was closed. Nothing else changes.
4. **Rally data changes B1 to B3** (these are Rally files. The run did not touch them.)
   - B1: the main menu Settings page is drawn twice (two reactors on one state, one in `MainMenu.unity` and one in `GameManagment.prefab`). Fix: keep one reactor. Choose yes to remove the main menu one.
   - B2: the watchdog warns at the main menu (the Player map is switched on again in `PlayerInputProvider.Awake`). Fix: drop that Awake enable.
   - B3: "PlayState not in the state catalog" in a player (Addressables likely holds a second copy of the state asset). Fix: make the states and catalog Addressable in one group, or run Addressables Analyze.
   - Skip: all three stay as they are. B1 stays visible to players.

## How to give the findings back

Write `PASS`, `FAIL` or `NOTE` in the Result column of this file, plus one short line for each FAIL or NOTE (steps and what you saw).
Then tell the orchestrator for ticket 14: "OWNER-WALK is done" with the path of this file and your answers to the four decisions. Ticket 14 turns every FAIL and NOTE into one fix list.
