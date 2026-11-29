# 12 In-Editor docs, samples, final review (was Session 9)

Type: docs. Blocked by: 11. Budget: `plan: gm-finish, step 12`.

## Done and verified

- Documentation-engine topics for each main feature, including every problem's Learn more target.
- One graphics-free sample per main feature, each with a flow test.
- A code review of the module (`/code-review`); findings fixed or listed.
- Final handoff: what is Asset-Store-ready and what is not.

## From ticket 05

- The settings page's "?" buttons and every problem's "Learn more" open the module README. Point them at doc topics
  (`GameManagementSettingsProvider.OpenReadMe` is the one place they go through).

## From ticket 09 (S3)

- The debugger window topic needs: menu path `Tools/External Project Tools/Game Management/Game State Debugger`; the outcome filter (Refused alone shows refusals only), Newest/Oldest, the stable row number (1 = most recent in the full journal), the changed-only footer with stacks before and after, and click-to-navigate (greyed with a reason when the requester is destroyed, not an object, or in an unloaded scene).
- One small public API change to document: `GameStates.Request(state, requester, requesterObject)` and `Leave(...)` take an optional `UnityEngine.Object`. The journal holds it weakly and only in the Editor; a player build neither stores nor allocates it. The requester components pass themselves.
- The journal window's long-name rule is "one line, cut with ..., full text on hover and in the footer". The overlay cuts the same way but has no hover.
