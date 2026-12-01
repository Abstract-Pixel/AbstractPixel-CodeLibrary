# Cold read of the Game Management docs

Reader: a developer who has never seen the module.
Pages read: get-started, set-up-a-game, daily-api, troubleshooting, concepts, requesters, reactors, debugger, StateSO, GameStates, StateButtonRequester, GLOSSARY.md.
Not read: the generated member lists on the api pages (only the hand-written intro text), Home, Contents, find-a-problem, glossary page.
Ranked by how much each item slows a beginner. 40 items.

Format: page, quote, why it is confusing, better wording or order.

---

## A. Blockers (a beginner stops or guesses wrong)

### 1. get-started: the script example has no setup around it
Quote: "[SerializeField] private StateSO play;"
- Where does the script live? How does `play` get its asset? What is `name`?
- The page promises "one script asks for it" but never says: create a script, add it to an object, drag the Play state into the field.
- Better: add three numbered steps before or after the snippet.
  1. Make a script, paste this, add it to any object in the first scene.
  2. Drag the Play state asset (made by setup) into its Play field.
  3. Press Play. Open the Game State Debugger to see the row.
- Also show the `using AbstractPixel.GameManagement;` line. No page gives the namespace.

### 2. get-started: "Open sample 01" gives no way to open it
Quote: "Open sample 01 for a working game with five menus."
- No path, no menu, no scene name. Samples are not in Assets, so a beginner cannot browse to them.
- Better: "Sample 01 is at Packages/Abstract Pixel Library/Modules/GameManagement/Samples/01 Minimal Game. Open the scene X." Or a button.

### 3. requesters + set-up-a-game: two ways to bind the pause key, never compared
Quotes: "Add it in the Pause state under Open and close." / "Both need an input action in their Action field."
- Set-up says the key goes in the state inspector (Open and close). Requesters says add an Input Toggle Requester component with an Action.
- A beginner cannot tell if these are the same thing, two options, or both needed.
- Better: one short section "Which one for a key?" in requesters. Say which is the default and what the other is for.

### 4. concepts: the rank diagram contradicts the sub-state text
Quote: "Settings" in the rank list, then later "A sub-state has no rank."
- The list puts Settings between Game Over and Pause as if it had a rank. Two paragraphs later Settings is the example sub-state that has none.
- Better: remove Settings from the rank list, or mark it "(sub-state, no rank)". Show it indented under Pause.

### 5. concepts: refusal is "kept", troubleshooting says "changes nothing"
Quotes: "The refusal is kept and runs again when Game Over leaves." / "A refused request changes nothing."
- Reads as a contradiction. The truth (only rank refusals wait) is in the glossary as "Pending request" and in requesters under the Scene Start heading.
- Better: in concepts, add the rule once: "Refused because a higher state is active: the request waits and runs when that state leaves. Every other refusal is dropped." Use the same sentence in troubleshooting. Use the word "pending" once so the glossary matches.

### 6. The state life words are never defined together
Quote: "a row for Play with the event Entered, then Applied once its delay has passed."
- Entered, Applied, Left, Refused first appear in get-started, are used again in reactors and the debugger filter, and are only explained in the last section of reactors.
- Better: add a section to concepts, "What happens to a state". Order: Requested, Entered, delay, Applied, Left. Or Refused. Link to it from get-started.

### 7. get-started: the page uses words it teaches on the next page
Quote: "Listen to `GameStates.Changed` and write your own requesters and reactors."
- State, requester, reactor, delay, journal, machine, Refused all appear before Concepts.
- Better: put a 4-line "Words you need" box under the intro: state, request, requester, reactor. Or link each first use to concepts.

### 8. "requester" means three things
Quotes: "The requester is a short name that shows in the journal." / "A requester is a scene script" / "any `UnityEngine.Object`"
- It is a string label (daily-api), a component class (requesters), and an optional object (the third argument, "requester object").
- Examples pass `name`, a long string concat, and `null`. Nothing says which to pick.
- Better: call the string the "reason label" or "asker name", with a rule: "pass `name` from a MonoBehaviour, or your class name". Keep "requester" for the component. Keep "requester object" for the third argument.

### 9. troubleshooting: every placeholder is "NAME"
Quote: "'NAME' asked for NAME, but NAME is not in the state catalog."
- One line has four NAMEs of three kinds (object, state, settings location). Some are even the same as the one before. The page says NAME is "a name from your project", which is wrong for the location ones.
- Several lines need an extra line saying what NAME is.
- Better: use named placeholders: `<object>`, `<state>`, `<settings path>`, `<action>`. One key at the top.

### 10. troubleshooting: all content is folded
Quote: "<details><summary>A key does nothing</summary>"
- Every symptom body is hidden. The page lead says "find the symptom, read the Console line". A beginner has to click through nine foldouts to find their line.
- Better: show the symptom list open. Fold only the rare "machine stopped" items. Or put a flat table at the top: Console text starts with → go to.

### 11. troubleshooting: causes with a colon and nothing after it
Quotes: "No state on the requester:" / "The top state is in its execution delay:" / "No state list in the settings:"
- The cause label is followed directly by "The message." Reader has to infer the fix from the message text.
- Better: one plain sentence per cause: "You did not fill the State field on the requester. Fix: drag a state in."

### 12. set-up-a-game: seven wizard pages, only one explained
Quote: "Pages: Welcome, Settings folder, Which menus, Input, Setup paths, Ready, All set."
- Only Setup paths gets text. What to choose on Which menus, Input and Settings folder is not said. The beginner does not know which default is right.
- Better: one line per page, with the recommended choice. Move "never opens in batch mode, in Play mode or in tests" to the end or drop it.

### 13. set-up-a-game: the heading does not say what is under it
Quote: "# Set up a game"
- A beginner expects steps. It holds the wizard, then Project Settings cards, a state inspector reference and Preferences.
- Better: split. "Set up a game" = wizard + what to do next (add a requester, add a reactor). "Settings and inspector reference" = the cards and fields. Or rename the page "Setup window and settings".

### 14. No page says what to do after setup
- get-started ends at "Ask for a state from a script". The "no code" path (level 0) is one bullet: "add a requester ... and a reactor".
- Better: a 5-step recipe: after setup, add a Scene Start Requester to a scene object, add a State Menu to a menu, press Play. Put it in get-started under "No code".

---

## B. Two names for one thing, or one name for two things

### 15. "state list" vs "state catalog"
Quotes: "The state catalog is the one ordered list" / "The state list. The order is the rank."
- Same thing, two names, mixed in one paragraph. The API has `GameStateCatalog` too.
- Better: pick one for the UI and docs ("State list" is what the UI shows). Introduce "catalog" only on the API page: "the state list (class GameStateCatalog)". Update the Console messages the same way.

### 16. "Leave" means exit a state and also "don't touch this map"
Quotes: "each map is Leave, On or Off" / "GameStates.Leave(state, requester)"
- Same word, two actions, on the same inspector page. Also "Leave on scene change" and "Leave State input actions".
- Better: for maps use "Keep", "On", "Off". Keep "Leave" only for closing a state.

### 17. open / enter / request / register
Quotes: "Open a state" | "Request" | "asks for a state to be entered or left"
- Table says Open = Request, Close = Leave. The names are not a pair. Elsewhere it says enter, open, ask for.
- Better: say once, "Request opens a state. Leave closes it." Use "open" and "close" in headings and prose everywhere. Use "enter" only for the journal event Entered.

### 18. "Open and close" is both a button group and a verb
Quote: "**Open and close:** the actions that toggle or only close the state."
- The label says open and close but only toggle and close actions live there. It never "only opens". Also the glossary calls the same thing "Leave State input actions".
- Better: rename the group "Keys: open and close" or "Key actions", and describe each row.

### 19. Input choices have three names
Quotes: "Project-wide actions or Chosen asset" / "Project default or Own" (glossary) / "Project Wide Actions" (Console)
- Same pair of options, three spellings. The Input card also says "a generated input class needs this one", which means nothing to a beginner.
- Better: one pair of names, matched in UI, docs and messages. Say "needs this one if your code uses the C# class made from your Input Actions asset".

### 20. "Software Effects" and "Effects"
Quote: "**Software Effects:** Time Scale, Cursor, HUD and Input."
- "Software" is a mystery word. Concepts calls them "effects" only.
- Better: "Effects" (or "What this state changes").

### 21. "Input" is an effect, an input source, a group, and "input maps"
- Concepts: effects include "input maps". Set-up: "Input card", "Input maps" group, "Input source".
- A beginner cannot tell which one decides which Unity Input System map is on.
- Better: add one picture or two lines: "Input source = which Input Actions asset Game Management controls. Input maps = which of its maps a state turns on or off."

### 22. "on top", "top state", "active", "suspended", "covered"
Quotes: "while it is on top" / "Hide while covered" / "It is still active, but not in control."
- "Top state" has a glossary entry but no concepts heading. "Covered" in reactors is not defined anywhere. "State stack" appears in the debugger.
- Better: add a concepts heading "Top state": the one state in control. Say "covered = suspended" once. Use one word.

### 23. Reactor components do not end in "Reactor", requesters do
Quotes: "State Menu" | "HUD Toggle" | "State Audio" (api pages: StateMenuReactor, HudToggleReactor)
- Requesters are "State Button Requester". The Add Component names for reactors give no hint. Guide and API use different names for the same thing.
- Better: in reactors, show both: "State Menu (class StateMenuReactor)". Check the Add Component names match.

### 24. Two near-identical pages: Troubleshooting and Find a problem
Quote: "Setup mistakes ... are on [Find a problem]"
- Titles do not say the split. A beginner picks one, may be wrong.
- Better: rename "Troubleshooting (Console and Play mode)" and "Setup problems (state list and inspector)". Put the one-line split at the top of both.

### 25. "Setup", "Setup paths", "Menu paths", "Which menus"
- "Setup paths" = choose copy or own, "Menu paths" = where to click in Unity, "Which menus" = game menus, plus a "Setup card". Four words with the same root, four meanings.
- Better: rename "Setup paths" to "Copy or use your own". Rename "Menu paths" to "Where to find things". Rename "Setup card" to "Settings asset card".

---

## C. Terms used before explained, or hidden

### 26. set-up-a-game: the inspector fields are inside a foldout
Quote: "The fields and the \"over each parent\" table"
- The only explanation of Execution delay, Is sub-state, Leave on scene change is folded. A beginner needs this first.
- Better: show the field list open. Fold only the "over each parent" table.

### 27. "Execution delay" comes without a unit or reason
Quote: "how long the state waits before its effects apply."
- Seconds? Why wait? Troubleshooting then says "call SkipDelay", which is never explained on any page I read.
- Better: "Seconds the state waits (for example a fade) before it applies its effects. Skip it with GameStates.X." Add `SkipDelay` to the API pages, or remove it from the message.

### 28. "Is sub-state" tick box vs Parents list
Quotes: "a state with parents opens over them. With none, it stays a main state." / "is a sub-state, but its Parents list has no state"
- Says a state without parents is main. The Console says a ticked state with no parents is an error. Which one is the rule?
- Better: say what the tick box does. "Tick Is sub-state, then add at least one parent."

### 29. Machine, steps, journal, records, transitions
Quotes: "React to every step" / "The machine stopped" / "No transitions yet."
- "Machine", "step", "journal", "record", "row", "transition" are used with no definition on these pages. "State machine" has no glossary entry.
- Better: add "State machine" and "Step" to concepts. Use "journal row" (UI) and "transition record" (API) as the only two terms.

### 30. "Time can be scaled with an ease"
Quote: "Time can be scaled with an ease, the cursor shown or hidden"
- "An ease" is a noun nobody uses. The reader does not know what is meant.
- Better: "Time can slow down or stop, smoothly. The cursor can show or hide."

### 31. "Between scenes" heading
Quote: "### Between scenes card"
- The content is "what time does when no state is active". Between scenes is only one example.
- Better: "No state active card". Say "Set time to 1" = normal speed.

### 32. reactors: Entered/Applied used in the table, defined at the bottom
Quote: "Its state entering, applying and leaving"
- The table and the State Menu bullets lean on Entered/Applied. The explanation is the last section.
- Better: move "The order reactors run in" above the table, three lines, as in item 6.

### 33. reactors: "for the same reason" with no reason
Quote: "The HUD must be a child, for the same reason."
- The reason is only in the foldout at the bottom: hiding it would switch the component off.
- Better: say it where it first appears. "Put it on a child. If the menu is the same object, hiding it turns the component off too."

### 34. "BroAudio" is not introduced
Quote: "It needs the BroAudio package and lives in its own assembly."
- A beginner may not know what BroAudio is. "Own assembly" is technical.
- Better: "Needs the BroAudio asset (a third-party audio package). Skip this row if you do not use it."

### 35. Debugger card: "Show or hide debugger" is unclear
Quotes: "turns the overlay on in any build" / "Include the debugger in release builds is the release opt-in."
- Is it a tick box? Does it control the start state in a built game? What key opens it in a build (F8 is Editor only)? "Release opt-in" is circular.
- Better: "Start with the overlay shown (all builds)." and "Release builds: tick to include the debugger. Off keeps the debugger out of your shipped game."

---

## D. Order and headings

### 36. get-started: "Four levels" and "Three ways in" say the same thing twice
- Levels are 0 to 3; ways are 3 with different grouping. Level 2 (edit an asset) is not in the three ways.
- Better: keep the level table and put the links in its cells. Delete "Three ways in".

### 37. Lead-in labels: "First setup:", "Adding a state:", "Something broke:"
Quotes: "Adding a state: a requester is a scene script..." (requesters and reactors)
- On the requesters page "Adding a state" is wrong. The page is about adding a requester. "First setup: you need..." reads as a sentence fragment. The same lead on get-started and set-up-a-game hides which page is first.
- Better: drop the labels, or use full sentences: "Use a requester when something in your scene should open or close a state."

### 38. debugger: tool order and heading
Quotes: "Something broke: three tools show what the state machine did." / "## The window"
- The overlay comes first, but get-started and troubleshooting send people to the window. The watchdog is a warning, not a "tool that shows".
- "The window" is ambiguous. Better: "The editor window", put it first, and say the overlay is for builds. Call the third part "Watchdog warnings".

### 39. requesters: dangling and misplaced text
Quotes: "Off by default, it asks once." / "A request refused only because a higher state is still active waits."
- "Off by default" has no clear subject (the fire-on-every-scene-change option). The "waits" rule applies to every requester, but sits under Scene Start Requester.
- Same page: Next State Requester "Its go-to state, when the first one leaves" does not say what the "first one" is or where it is set. Event Requester "when you call Raise" does not say how (UnityEvent? animation event?).
- Better: move the waiting rule to the top. Rewrite: "Scene Start Requester asks once. Tick Fire on every scene change to ask again at each scene change." For Next State: "Choose the state to watch, and the state to open when it closes."

### 40. api pages: where the reader is sent
Quotes: GameStates: "Part of [Concepts]". StateSO: "A class. One state of the game". StateButtonRequester: "drag it in and pick Enter, Leave or Toggle... Hook `Enter`".
- GameStates links to Concepts, not to the Daily API, which is the useful page. StateSO never says how to make one (Create menu) or that "SO" is a ScriptableObject asset.
- StateButtonRequester says the same thing twice in two sentences with different words, and "pass the state as the argument" is not clear to a non-programmer (it is the object field in On Click).
- Daily API: `Changed` shows `+=` and `-=` lines but no handler method, and does not list the Kind values; TransitionRecord is not linked. `Top` and `IsActive` examples are test lines (Assert, step.TopState), not code a game would write. `Request` gives no way to learn if it worked. The glossary file also opens with a developer note about "target design" and old "register" naming; if the editor glossary page shows it, hide it.
- Better: GameStates "See the Daily API first." StateSO: "A state is an asset. Create it with Create > ... and list it in the state list." Add one handler example for Changed. Replace test examples with a plain `if (GameStates.IsActive(pause))` line. State how to read the outcome (the journal, or `Changed`).

---

## Quick wins, in order
1. Add the 3 steps and namespace under the script example (items 1, 2).
2. Fix the Settings rank example (item 4).
3. Make NAME placeholders distinct and open the folds (items 9, 10).
4. Pick one name for state list, Leave-for-maps, input choices (items 15, 16, 19).
5. Add "What happens to a state" to concepts (items 5, 6, 22, 29).
6. Explain how the pause key relates to Input Toggle Requester (item 3).
