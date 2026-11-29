# Docs quality bar (owner, 2026-11-29)

The main risk in documentation is wording. A page that is not worded simply, or that leaves out what the reader needs at
that moment, is where confusion starts. Formatting that information well is part of the same bar. Tickets 12c to 12h
follow this list, and checkers use it as their checklist.

## Wording the reader can follow

| # | Rule | How it is checked |
|---|---|---|
| 1 | One idea per sentence, in plain words. Sentences over about 25 words are split. Words on the unslop list ("utilize", "leverage", "facilitate" and similar) are not used. | Test over every page (sentence length, banned words). |
| 2 | No design words on user pages: seam, adapter, sink, reconciler, deep module and the like. Pages use glossary words only: state, catalog, requester, reactor, rank. | Test with a list of internal words. |
| 3 | No old names. "Condition" is now Requester, "priority" is now rank. | Test with a list of old words. |

## What the reader needs at that moment

| # | Rule | How it is checked |
|---|---|---|
| 4 | Four reader moments: first setup, adding a state, something broke, looking up a call. Each page serves one moment and says which in its first line. Each "?" and "Learn more" opens the page for its moment. | Page review; Learn more coverage test. |
| 5 | Prerequisites sit at the top ("You need a settings asset and one state"). | Page review. |
| 6 | Every step names the exact place to click and says what the reader should see afterwards. | Page review; cold-reader test. |
| 7 | Defaults are stated: what happens with no state active, what the 3-second watchdog does when left alone. | Page review. |
| 8 | The rank rule ("higher in the list wins") appears early with one picture. | Page review. |

## Accuracy, checked by tests

| # | Rule | How it is checked |
|---|---|---|
| 9 | Menu paths, field labels and button text are copied from the code. | Test: every quoted label exists in the UI source. |
| 10 | Console messages, refusal reasons and problem texts appear word for word on the Troubleshooting page. | Test: each quoted message exists in a source string. |
| 11 | Every code block is real code from a sample (`source=` fence). | Test, as the Scene docs do. |

## Review by a person

| # | Rule | How it is checked |
|---|---|---|
| 12 | Cold-reader test: a fresh agent follows each guide with no source reading and lists every place it had to guess. Each guess is a docs bug. The owner reads the first-setup page cold. | Checker session; owner at ticket 12g. |
| 13 | Images: one image per instruction, not a screenshot dump. Every numbered mark is explained in the text. | Page review. |

## Format rules for Game Management pages

- A guide page is about three screens (roughly 80 lines). A longer page is split in two.
- The level pill sits on the page title only, never on a section.
- A type page opens with a short description, then the members, then "Try it" and "If it goes wrong". Small enums and
  small types sit on their parent's page.
- Get started has the four-level table and a one-script quick start with a "Show the result" box. Type pages have a
  "Part of" link and a kind and file block. A sample README has "The lines that matter" and "Next steps".
- At most two emphasis colors on a page. Plain Unity-style headings and spacing.
- The Scene docs are not changed by any of this (DECISIONS.md, 2026-11-29).
