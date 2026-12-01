# Game Management docs: cold read and review (ticket 14, stage 4)

Stage 4 ran in a shortened form because the weekly plan was nearly used. No new pictures were taken.

## What the cold read found (top 8)

The reader was a developer who had never seen the module. Forty items were ranked by how much each slows a beginner.
1. The get-started script example has no setup around it: no note on where the script goes or how to fill the field.
2. "Open sample 01" gives no path, so a beginner cannot find the sample.
3. The pause key is described two ways (state inspector and Input Toggle Requester). Nothing says which to use.
4. The rank list puts Settings between Game Over and Pause, but the text later says a sub-state has no rank.
5. "Refused" is described as kept in one place and as changing nothing in another.
6. The state words (Entered, Applied, Left, Refused) are used before they are explained.
7. The get-started page uses words it only teaches on later pages.
8. "Requester" means three things: a text label, a component, and an optional object.

## What was applied, partly applied, or declined

Source: `Sessions\14-mega-docs-and-final\stage-4\BUILD-NOTES.md`.
- Applied (17): steps and namespace on get-started; sample path; "Which one for a key?" in requesters; Settings out of the rank list; the pending rule; a "What happens to a state" section; a four-word intro; the asker name on daily-api; a no-code recipe; folds opened (only "machine stopped" folded); plain-sentence causes; one line per wizard page; others. Owner request, done: new requesters section "Trigger a state from your game rules (win, lose, bonus)".
- Partly applied (8): key note under the first message; "what to do after" (page not split); state list and Leave wording; input-card wording; seconds and reason in the API text.
- Declined (15): changes that need code, a UI label or a topic-id change. Example: renaming "Software Effects", the real UI label.

## Pictures

The checker took three 760 px stills; the 480 and 1200 px stills were not taken, for budget. The folder holds five 760 px PNGs, so the owner should confirm which are the checker's:
- `Sessions\14-mega-docs-and-final\stage-3-check\still-home-760.png`
- `Sessions\14-mega-docs-and-final\stage-3-check\still-api-gamestates-760.png`
- `Sessions\14-mega-docs-and-final\stage-3-check\still-set-up-a-game-760.png`
- `Sessions\14-mega-docs-and-final\stage-3-check\still-troubleshooting-760.png`
- `Sessions\14-mega-docs-and-final\stage-3-check\still-troubleshooting-760-after.png`

## Read these first (owner)

1. guide/get-started
2. guide/set-up-a-game (about 99 lines, over the 80-line guide; no test fails on it)
3. guide/requesters, the new section "Trigger a state from your game rules (win, lose, bonus)"
4. api/daily-api, then 5. guide/troubleshooting

The 760 px toolbar overlap is still open (shared docs engine); see HANDOFF.md.

## Round 2 (added after the first hand-off, on the owner's request)
- Second cold read (a fresh reader): `COLD-READ-2.md`, 19 items, verdict "mostly clear". Applied in 14-4b: steps to add a Win state, a whole paste-able class in Get started, where the Play asset is, the pause key note near the top, one decision table for "which way do I ask for a state", and a small numbered flow picture (game event, Fire(), rules check, opens or Refused) on Requesters. Notes: `stage-4b/BUILD-NOTES.md`.
- Layout stills at 480 and 1200 px for 8 pages (16 stills): `stage-4-stills/`. Requesters was fixed (a table broke words at 480 px). All other pages passed.
- Engine problems seen, not changed: the history text in the toolbar is unreadable at 480 px (worse than at 760 px), and the Next / Previous button text overlaps its box. They are in the shared engine and the Scene docs window probably has them too: your yes is needed.
- Set up a game is now about 107 lines (asked: about 80). It was not split, because a split needs new topic ids.
- Tests after round 2: 573 of 573 module tests, Scene docs tests green.
