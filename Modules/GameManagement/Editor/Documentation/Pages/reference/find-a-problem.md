# Find a problem <!-- level 0 -->

Each problem the state list or the inspector shows has a section here. Each section says what it means, where you see it and the fix.

## Empty slot in the state list

**What it means.** A slot in the state list has no state in it.

**Where you see it.** The state list in Project Settings, and its problem rows.

**The message.** `Rank N in the state list is empty: a state asset was deleted from the project, or the slot was never filled. It does nothing; remove the slot, then pick the state again wherever it was used.`

**The fix.** Press **Remove slot**.

## State listed twice

**What it means.** The same state is in the list two times. Only the higher place counts.

**Where you see it.** The state list, and the state inspector.

**The message.** `NAME is listed twice. Only its higher place counts.`

**The fix.** Press **Remove lower copy**.

## Parents in a loop

**What it means.** Two or more states list each other as parents, or a state lists itself. None of them can open first.

**Where you see it.** The state inspector, and the state list.

**The message.** `NAME lists itself as a parent, so it can never open.`

**The fix.** Press **Remove parent**.

## Empty parent slot

**What it means.** A state has a parent slot with nothing in it.

**Where you see it.** The state inspector.

**The message.** `NAME has an empty parent slot. It does nothing.`

**The fix.** Press **Remove slot**.

## Same parent twice

**What it means.** A state lists the same parent two times.

**Where you see it.** The state inspector.

**The message.** `NAME lists PARENT as a parent twice.`

**The fix.** Press **Remove copy**.

## Parent not in the state list

**What it means.** A sub-state opens over a parent that is not in the state list.

**Where you see it.** The state inspector, and the state list.

**The message.** `NAME only opens over PARENT, which isn't/aren't in the state list, so it can never open.`

**The fix.** Press the Add button on the row.

## State not in the state list

**What it means.** A state asset exists but is not in the state list.

**Where you see it.** The state inspector.

**The message.** `Not in the state list, so every request for it is refused.`

**The fix.** Press **Add to list**.

## Broken input action

**What it means.** A state has an input action slot that is empty or deleted.

**Where you see it.** The state inspector, in the input actions list.

**The message.** `NAME has an empty or deleted input action in slot 1: that slot does nothing; the other actions still work.`

**The fix.** Press **Remove broken actions**.

## More than one settings asset

**What it means.** The project has more than one Game Management settings asset.

**Where you see it.** The Project Settings page.

**The message.** `There is more than one game management settings asset.`

**The fix.** Press **Show other asset**, then delete the one you do not use.

## Input map rules without an input asset

**What it means.** A state has input map rules, but there is no input asset to find the maps in.

**Where you see it.** The state inspector.

**The message.** `NAME has input map rules, but no input asset to find the maps in, so the rules are ignored.`

**The fix.** Press **Open settings** and choose a project input asset in Setup.

## Time stops with no way out

**What it means.** A state stops time and has no key to leave it.

**Where you see it.** The state inspector.

**The message.** `NAME stops time (time scale 0) and has no key to leave it.`

**The fix.** Add a Leave action, or make sure a button in its menu asks to leave it.
