# Settings, seen by someone who just bought it

Owner (2026-12-07): "Think of a user who is buying the settings asset. What do they care about, and what do they want to know about using it and setting it up?" The docs and the onboarding follow this order. Every page answers one of these questions, in the buyer's words.

## The buyer's questions, in the order they ask them
1. **Is it right for my game?** (before setup)
   - What you get: a working settings menu with about 30 Settings, controller support, saving, graphics presets and upscalers.
   - Stills of the menu and the Settings Page.
   - Needs: Unity 6.3+, URP, Input System, the Save System. Optional: BroAudio.
   - What it does NOT do: it doesn't make your UI art, it has no consoles yet, and it's URP only.
2. **How fast can I see it working?** A 5-minute Quick start:
   - import, then onboarding, then press Play, and a menu works;
   - one page, one action button per step.
3. **Which Settings do I get, and which should I keep?** The catalog (ticket 22b), by Category, with "use it when / leave it out when".
4. **How do I make it look like my game?**
   - Restyle the menu: Rows, tabs, fonts, colours, the prefabs to copy (Make a Copy).
   - Put it in my main menu and pause menu: with or without game management.
5. **How does my game use the values?**
   - Read a value; react to the `Changed` event; an Applier on an object;
   - my own Setting in 10 lines.
6. **Will players on controller, keyboard and Steam Deck be fine?** Navigation, Back, device rows, UI scale, 1280x800.
7. **Where are values saved, and what happens when I update my game?**
   - Reset to Defaults; adding or removing a Setting after release; values that are out of range or from a broken save.
8. **Graphics: presets, upscalers (DLSS, FSR, STP), render scale, performance.** What the player gets on low-end PCs. The rules, like no MSAA with a temporal upscaler.
9. **Something is wrong: Troubleshooting and FAQ.** Every problem a stranger or checker hit, as "you see X, because Y, do Z".
10. **Reference: the API pages** (ticket 22), for when they write code.
11. **Limits and changes:** known limits (a Volume spawned at runtime), CHANGELOG, upgrade notes.

## How this changes the work
- **Docs contents order:** Overview, then Quick start, then Catalog, then Make it yours, then Use it from code, then Players and input, then Saving and updates, then Graphics, then Troubleshooting, then API, then Limits. The existing guide pages move under these headings. A page that answers no question merges or goes.
- **Home page:** questions 1 and 2, with stills. No internal words before the Quick start.
- **Onboarding** matches the Quick start step for step, ends with "press Play", and links to the catalog and "Make it yours".
- **The product, not just the docs:** wherever a buyer would need to read docs to avoid a trap, prefer fixing the tool:
  - a clear message in the Editor;
  - a default that just works;
  - a button that does the step.
  Every such case is listed for ticket 21 or 23.
- **The final audit (23)** walks this list as a buyer, from question 1 to question 11.
