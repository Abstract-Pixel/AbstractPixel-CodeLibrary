# 09b Settings as a sub-state of the Main Menu and Pause menu, in and out by keyboard and controller

Type: implement      Blocked by: 09
Risk: big (game management onboarding and state flow; Rally uses game management save v1 on its branch)
Models: builder claude-sonnet-5-5, low · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 220000 · checker 220000 · fix reserve 80000
Owner request (2026-12-04): game management onboarding's "include a Settings menu for Start and Pause" must do what
Settings' own setup does, and embed Settings as a sub-state that works coming in and going out with controller and
keyboard. Coupling: not direct references, and not only events either (events alone are hard to debug).
Closes DESIGN.md 11.4 gap 1 (no Back Requester for an own Settings menu).

## Coupling rule (the owner's middle way)
- Settings never references game management; game management never references Settings types.
- They meet through ONE small, named interface in Core (editor side for setup, runtime side only if needed), found
  with `TypeCache`, plus game management's existing, inspector-visible parts: the Settings state, a Back Requester and
  the On Click entries onboarding wires. Every link can be seen in the Inspector and in game management's state
  debugger, so a broken path can be found by looking, not by tracing events.
- Write the chosen shape and why in DECISIONS.md before coding; the checker reviews it as a pass/fail row.

## Must-have rows
| # | Row | Verify by | Proof |
|---|---|---|---|
| 1 | Onboarding with "include Settings for Start and Pause" builds the menu through Settings' Create Settings (ticket 09 hook), not the old placeholder | TEST + PLAY | GM onboarding tests; GmStrangerTest fresh onboarding |
| 2 | Settings is a sub-state of the Main Menu state and of the Pause state: opening from either enters it, Back returns to the state it came from | TEST + PLAY | state tests; Play both paths |
| 3 | In and out by keyboard and controller: the Settings button opens it with the first row selected; Back/Cancel (Esc, pad B/East) closes it and selection returns to the Settings button; pause input while in Settings does not break the stack | PLAY | GmStrangerTest Play with real keys (os_input.ps1) and the virtual pad |
| 4 | "Use my own menu" also gets its Back Requester (11.4 gap 1) | TEST + PLAY | test; Play |
| 5 | Coupling rule above holds: no asmdef reference either way; the links show in the Inspector and state debugger | REVIEW | asmdef check; still of the debugger |
| 6 | Rally untouched on its save v1 branch rules (library-branch-rules); Lab and Rally compile | TEST | compile logs |
| 7 | Owner clip: GmStrangerTest, Main Menu -> Settings -> Back, then Play -> Pause -> Settings -> Back, by controller then keyboard (480p, under 2 MB, inside Unity) | OWNER | videos/ |
