# Cold read 2: Game Management docs

Reader: a developer who wants menus, pause, win and lose screens.
Read only the guide pages, daily-api and the glossary.
Verdict: mostly clear. The structure is good. The gaps are about win/lose setup and a few names that mean two things.

Ranked by how much each slows a beginner. 19 items.

## 1. No page says how to get a Win state (or any state the window does not offer)
Page: set-up-a-game, "Which menus". Also concepts "Rank".
Quote: "Main Menu, Pause and Game Over are the usual three."
Why: My goal includes a win screen. Concepts shows "Game Win" at the top of the rank list.
Nothing says whether the window makes it, or how to add it and where to place it.
"New state..." is in the States card reference only, with no steps.
Better: add 4 short steps under "What to do after the setup":
1. New state... in the States card.
2. Drag it in the list: above Game Over for a win, so the win screen can never be covered.
3. Give it a menu with a State Menu.
4. Trigger it (link to the trigger section).
Also say in "Which menus" whether Game Win is offered.

## 2. Get-started code step: the snippet is not a whole script
Page: get-started, "Ask for a state from a script".
Quote: "Make a script with this code and add it to any object"
Why: The snippet shows a field and Start() with "// ...". No class line.
A beginner must guess it is a MonoBehaviour, that the file name must match the class, and that `using` goes on top.
Better: show the whole class once (using line, `public class MinimalGameSceneFlow : MonoBehaviour`).
Say "the file name must equal the class name".

## 3. Get-started: where is the Play state asset?
Page: get-started step 2.
Quote: "Drag the Play state asset (the setup window made it)"
Why: The setup window's pages list menus (Main Menu, Pause, Game Over). They do not list Play.
I cannot tell if Play exists or where. I will guess or make my own.
Better: "The window creates Play, Pause, Main Menu and Game Over in <the settings folder>/States. Search `t:StateSO Play` in the Project window if you cannot find it." (Check this is true.)

## 4. The pause key is missing after setup, and the page that says so is deep
Page: set-up-a-game, "Setup paths".
Quote: "the window cannot choose your pause key."
Why: A beginner who builds pause presses Esc and nothing happens, with no Console line.
The fact sits in a bullet on the 2nd section. Get-started never mentions it.
The "What to do after the setup" list also skips it.
Better: make it step 3 of "What to do after the setup" and of get-started: "Add your pause key: open the Pause state, Open and close, add your action. [How](requesters.md#which-one-for-a-key)".
Add the same symptom to troubleshooting, "A key does nothing" (see item 9).

## 5. Two different "simplest ways" to ask, no single default
Pages: get-started vs requesters.
Quotes: get-started teaches `GameStates.Request(play, name)`. Requesters says "This is the simplest way for win and lose."
Why: I get two answers to "which one do I pick". Q3 is only half answered.
The pick-list has five bullets. Nothing separates "Derive from StateRequesterBase and call Fire" from "GameStates.Request in your code".
Both mean "my code knows the moment". The key option is missing from the list (it is a section lower).
Better: one decision table, in this order:
| Your game moment is... | Use |
|---|---|
| a script of mine already knows (died, timer ended) | `GameStates.Request(state, name)` (default) |
| I want to pick the state in the inspector | derive `StateRequesterBase`, call `Fire()` |
| a value becomes true each frame | derive Poll Requester |
| a UnityEvent or animation | Event Requester |
| a button | State Button Requester |
| a key | state's Open and close group, or Input Toggle Requester |
| one state follows another | Next State Requester |
Say what Fire does differently from Request (I assume: the same, with the state from the inspector). Say it.

## 6. Who decides WHEN and IF: right idea, wrong place
Pages: requesters (good text), concepts, get-started.
Quote: "The machine never decides when the player wins or loses."
Why: This is the clearest sentence in the docs, but it sits halfway down requesters.
Concepts only links to it in the first paragraph. Concepts has no section of its own.
Get-started links it in one sentence under the heading "No code, after the setup", which is the wrong heading for code.
Its list also reads wrongly: "in its own code, a Poll Requester, an Event Requester or a UnityEvent". A Poll or Event Requester is a library component, not "your code".
Better:
- Add a concepts section "Who decides what": "Your game decides WHEN (health is zero). The system decides IF it is allowed (rank and parents). Ask with one call."
- In get-started add a heading "Win and lose screens" with a link.
- Reword: "Your game decides when. It tells the system in one of these ways: ..."

## 7. "requester" means four things
Pages: daily-api, requesters, get-started.
Quotes: "`GameStates.Request(state, requester)`" (requesters). "It is not the requester component and not the requester object below." (daily-api)
Why: In the same call, `requester` is a text name. The next section's "requester object" is a third argument.
Get-started calls the text the "asker". The debugger column says "requester". The component is also "requester".
Requesters.md uses the parameter name `requester` while the sample passes `name`.
Better: pick one name for the text: "asker name". Use it in all three pages. Write the signature as `Request(state, askerName)` and `Request(state, askerName, askerObject)`. Say once that "requester" always means the component.

## 8. Troubleshooting has no "start here" for silent failure
Page: troubleshooting.
Quote: "Something broke: find the symptom, read the Console line, apply the fix."
Why: The most likely beginner problem is "my Game Over never shows when I die". There is no Console line.
A working request is silent. A refusal is only in the journal. A request my code never sent leaves no row at all.
The page assumes the Console message exists.
Better: add section 0, "Nothing happens and the Console is quiet":
1. Open the Game State Debugger.
2. Row says Refused: go to "A request is refused".
3. No row: your code or component never asked. Check the condition fires, the state is filled in, the component is enabled.
Also add symptoms in the beginner's words: "Pause key does nothing", "Game Over screen does not appear", "Menu stays after I leave the state".

## 9. Troubleshooting key messages have no cause or fix line, and one dead end
Page: troubleshooting, "A key does nothing".
Quote: "See the README, NAME."
Why: The three key messages are bare. Elsewhere each message has a cause and a Fix bullet.
The first one sends me to a README that is not in the in-editor docs.
Also "call SkipDelay" is never explained or linked.
Better: link to requesters.md#which-one-for-a-key. Add a bold cause and fix for each message. Link SkipDelay to its API page.

## 10. Get-started: two ways to do the same thing, no "pick one"
Page: get-started.
Quote: "No code, after the setup" (a section after the code section)
Why: A script that requests Play and a Scene Start Requester that requests Play do the same job.
A beginner does both and gets two rows.
The no-code path is the easier one, but it comes second.
Also "Add a State Menu to a menu object" clashes with set-up-a-game, where copied menus already have a State Menu.
Better: put the no-code way first. Say "Do one of the two, not both." In the menu step: "If you copied the library's menu it already has a State Menu. Just add it to the scene and check its state."
Also give the Debugger menu path in step 3 of the script steps.

## 11. Copied menus: where do they land, and what do I wire?
Page: set-up-a-game, "Setup paths".
Quote: "Buttons that need your scenes are removed."
Why: I do not know if the menu is in the scene or a prefab, or which buttons are gone (Play? Quit?).
I need to know what to wire by hand.
Better: "Copied menus are prefabs in <folder>. Drag them into your scene. Buttons that load your own scenes (for example Play) are removed. Add a State Button Requester or your own On Click." List which ones.

## 12. Concepts uses words before it defines them
Page: concepts.
Quotes: "Rank is a main state's place in the state catalog." "Such a request is pending"
Why: "main state" is only defined two sections later ("A state with no parents is a main state").
"Refused" and "pending" are used in Rank before "What happens to a state".
Better: order: State, Main and sub-states, State catalog, Rank, What happens to a state, then pending. Or add a short line in Rank: "(main state: see Sub-states below)".

## 13. "Refused" and "waits" sound contradictory
Pages: requesters, concepts, troubleshooting.
Quote: "the ask is refused. It waits only when a higher state is the reason"
Why: "Refused" reads as final. The same sentence says it waits.
The example "Game Over while you ask for a bonus" is also odd: the bonus would run after Game Over leaves.
Better: "The ask is turned down for now and kept (a pending request). It runs when the higher state leaves." Use a clearer example: Game Over is active and something asks for Play. Play waits until Game Over closes.

## 14. Requesters page table promises more than the sections give
Page: requesters.
Quote: "Add one to an object in your scene."
Why: The table title says "When you add it". Poll Requester is abstract, so it cannot be added without code.
Event Requester, Back Requester and Next State Requester have no section ("Raise" is never shown).
"Choose the state to watch and the state to open when it closes" is too thin to follow.
Better: mark Poll Requester "needs a small script". Add a 2-line section for Event, Back and Next State, with the fields to fill in. Show how Next State is used for "Main Menu after Game Over".

## 15. Set-up-a-game mixes a how-to and a long reference
Page: set-up-a-game (about 6 KB).
Quote: "The sections below are reference: look up a card or a field when you need it."
Why: The how-to is the first 3 sections. The rest (Project Settings cards, state inspector, preferences) is reference.
"Menu paths" sits after the how-to, so I search for the window path in the middle.
"Setup paths" as a name is confusing: it is about menu copy or your own, not file paths.
Better: split into "Set up a game" and "Settings reference". Move "Menu paths" to the top. Rename the window page "Menus: copy or use my own".

## 16. Daily API examples are test or internal code
Page: daily-api.
Quote: "Every example below is real code from a sample or from the library."
Why: The IsActive example is an `Assert`. Top is `step.TopState = ...`. Leave uses `_press.State` and a `null` third argument.
"Real" is true but they are hard to copy. There is no `Request(gameOver, name)` and no usage of `Leave(pause, name)`.
Also: how do I know in code that a request was refused? The page says it only shows in the journal.
Better: add 3 tiny hand-written lines (Request gameOver, Leave pause, `if (GameStates.IsActive(pause))`). Keep the real code as "where the library does it". Add one line: "To react to a refusal, subscribe to Changed."

## 17. "Leave" has three meanings; "key actions" is ambiguous
Page: set-up-a-game, state inspector.
Quotes: "Open and close: the key actions: ..." and "Here Leave means leave the map as it is."
Why: "Leave" is also the call that closes a state and "Leave on scene change". "key" can mean important or a keyboard key.
The page admits the clash in a note, which shows the problem.
Better: rename the map option "Keep" (or "Unchanged") in the UI and docs. Say "key presses" or "buttons" instead of "key actions".

## 18. Names drift for the same thing
Pages: concepts, get-started, troubleshooting, glossary.
Quotes: "Only the journal uses the word Entered." "state catalog" in a Console line, "state list" in the UI.
Why: A state is opened, entered, active, on top, in control. The list is catalog and state list. Effects are "Effects" and "Software Effects".
The glossary says Top state avoids "current state", but the guide uses "on top" and "active" for different things.
Better: Put a small table in concepts: say active (in the stack) vs top (in control). Pick "state list" for people and say "(called the state catalog in the Console)" once. Use "Effects" everywhere.

## 19. Small ones
- Concepts opens with "First setup: the words of Game Management". It is not a setup page. Use "Words:".
- Troubleshooting has two intro paragraphs that say the same ("Something broke..." and "Use this page when something breaks...").
- Concepts "Effects" does not say Pause, Game Over and Game Win set time to 0 by default. This is stated only in troubleshooting. Say it in concepts so I know pause stops time for free.
- The debugger page says "state stack" but concepts never defines a stack.
- Get-started's levels table puts "derive and write your own requesters" at Level 3, but requesters.md marks win/lose via StateRequesterBase as level 1.
- The success tip is a fragment: "The All set page, and a Game Management page...". Write "You are done when ...".

## Pages that are already clear
- reactors: clear, short, symptom block at the end matches the table.
- debugger: clear. Only "state stack" needs a word.
- concepts "What happens to a state": clear five-step list.
- requesters "Trigger a state from your game rules": the first paragraph is the best explanation of when vs if. Keep it, move it up.
- get-started "Show the result" block: good, tells me what to expect.

## Answers to the six questions
1. Get-started to working Play: almost. Items 2, 3 and 10 make me guess (class code, where the asset is, which path).
2. When vs if: the idea is explained well, but hard to find. Items 6 and 7.
3. Which way to ask: not answered with one default. Item 5.
4. Terms before use: mostly. Items 7, 12, 17, 18.
5. Symptom lookup: good for Console lines, missing for silent failures. Items 8 and 9.
6. Length and order: set-up-a-game is too mixed (item 15). Others are fine.
