# Build notes: ticket 14 stage 2 (seven guide pages)

START-READ: not measured (the get_usage tool does not exist in this session).

## Built
- Seven pages in `Editor/Documentation/Pages/guide`: get-started, concepts, set-up-a-game, requesters, reactors, debugger, troubleshooting.
  Stage 1 headings and anchors are kept (set-up-a-game, concepts). Level pill on titles only; foldouts for "If it goes wrong".
- Three images in `Editor/Documentation/Images` (set up window Welcome page, debugger window with a real Sample 01 journal, state inspector of Pause) with numbered marks.
- Code blocks (`source=`): the Start method of `MinimalGameSceneFlow.cs` (get-started) and the Changed subscribe lines of `GameStateAudioTrigger.cs` (reactors).
- Troubleshooting has 17 Console messages copied from source strings. The 11c and 13 MESSAGES.md files are partly cut or older, so the source code was the reference.

## Commits
One commit `14-2: ...` on library main, by path. Not pushed.

## My one check
15 docs tests pass (all quality rules, rule 10 on every message). set-up-a-game opened in the docs window at 760 px with image and marks.

## Known gaps
- The pages are longer than 80 lines for set-up-a-game and troubleshooting (about 90 and 100 lines): many cards and many messages. A foldout holds most of it.
- Not looked at in the window: debugger, troubleshooting, requesters, reactors, get-started, concepts. 480 and 1200 px stills: stage 4.
- Setup image shows the Welcome page, not Which menus (the window opens there). It is a real capture, marks match it.
- The watchdog messages are listed as bullets, not under "The message.", because the text is built from several string parts and rule 10 matches whole parts.
- State Menu and HUD Toggle `Content`/`HUD` field labels and the Reveal and Hide while covered names are plain text, not bold, since I did not check them against the UI source.
- Two refusal reasons exist only in the journal (rank and delay); the troubleshooting page does not list them. Stage 3 daily-api may.

## Decisions made without you
- Set-up image is the Welcome page (no way to jump to a page without writing a probe).
- Message placeholders: NAME for any name or number, plus a line saying what NAME is where it matters (SettingsPlace, the README section).
- The "Input Toggle Requester no action" message ends with README, "The pause key"; the source string has escaped quotes, so the page shows NAME for it.
- Image import: Editor GUI texture, no mipmaps, no compression, copied from the Scene docs images.

## Repo and editor state
Library main: only the pages, three images with their metas, and this folder are mine. The remaining untracked and modified paths (AgentContext metas, ORCH-STATE, Settings/AgentContext) are the orchestrator's or older. Lab Editor is open, in edit mode, the docs window is open. Lab Assets/GameManagementUIPrototype untouched.

## Traps found
- Pages edited outside Unity render stale until you open another page first and come back (the page cache); the tests read the disk, so they are right.
- The shell tool refuses heredocs with apostrophes: use the Write tool.
- `unity command script run` needs the namespace `AbstractPixel.GameManagement.Editor` for `GameManagementDocs`.
