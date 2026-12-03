# 15 Docs window hookup

Type: implement      Blocked by: 14
Risk: small
Models: builder claude-sonnet-5-5, medium · checker none (the orchestrator runs the lint and tests) · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 120000 ≤ BUILDER_CAP · checker 0 · orchestrator 20000 ≤ ORCHESTRATOR_CAP · fix reserve 40000
Estimate basis: registering one module's pages with a shared window, plus help buttons.
Usage guide: about 6% of a 5-hour window.

This ticket stays `open` until game management's 12b is done. A mega run skips it and reports it; the plan is
finished without it.

## Read first

- Game management's 12a and 12b hand-offs: how a module registers its pages with the shared engine.
- Ticket 14's pages and contents tree.

## Must-haves

1. The Settings pages open in the shared docs window, with search and links working, using only the shared engine
   (no copied Scene docs code).
2. A "?" help button on the Settings Page opens "Start here"; each Setting's detail panel links to its page where one exists.

## Done and verified

- Lint clean; stills of the docs window on two pages; a link from the Settings Page opens the right page.

## Stale if

LIB/Modules/Settings/Editor/Documentation LIB/EditorModules/Documentation

## From ticket NN

## From planning 2026-12-03

No longer waits for game management's 12b: the Documentation editor module exists now (owner). Hook the Settings
pages into it, and make each `?` button on the Settings Page open its page.
