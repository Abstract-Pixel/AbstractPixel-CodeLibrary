# 21b Editor ease of use (owner requests, 2026-12-07)

Type: implement      Blocked by: 21 (shares the Lab Editor)      Split out of ticket 21.
Owner items (detail in `21-production-ready.md`, "Found 2026-12-07"):
1. Preset table: a "−" button inside a set cell clears it back to "+".
2. "Fill Rows" findable: "Add its Row to your menus" after "+ Add Setting", "Fill Rows on every tab" on the Menus card, then docs with a select action and a still.
3. The scene Settings toolbar button greys out when the scene is fully set up.
4. A Current value row: locked by default (`[ReadOnly(true)]` look), editable on purpose, live in Play mode through `SettingsActions.Set`.
5. Option lists named "[1] Low", "[2] Medium", … instead of "Element 0".
6. Check the range-slider drag is smooth now (fixed in 86492065), plus other Settings Page drags.
Models: builder Opus low; checker Sonnet high (stability first, then a novice-readability review).

## From stranger round 2 (Haiku high, 2026-12-07; SettingsStrangerTest/REPORT.md)
7. **D03:** a game's own Setting class without `[System.Serializable]` fails with a `[SerializeReference]` error. Make it hard to get wrong: "+ Add Setting" (and the Settings Page) names the missing attribute and how to fix it, or the base class handles it. Docs: "Make your own Setting" shows the attribute in its first code block.
8. **D05:** `[Scene system] Start-up: no scene system settings asset was found` is logged in a game that doesn't use scene groups. It's noise: make it quiet unless the game uses the scene system. Check with the scene module's owner rules: a library change outside Settings.
9. **D08:** menu labels are light grey over a bright sky and hard to read. The Row prefabs need readable text on any background: a subtle panel behind the menu, or a text outline/shadow.
10. **D04:** TextMesh Pro text didn't draw until TMP Essentials were imported. If the Settings menu needs TMP Essentials, onboarding checks for them and offers to import them.
Not proven by the stranger (it wrote "NOT TESTED" against its brief): rules 2 to 6. The final audit (23) covers them.

## From stranger round 3 (Sonnet low, 2026-12-07): read SettingsStrangerTest/REPORT.md section 2 in full
Rules 1 and 3 to 6 passed; rule 2 passed except that volume couldn't be heard (no sound in the project) and resolution NEEDS BUILD. Fix every difficulty in its table. The new ones:
- D01: the menu had no text until TMP Essentials were imported, with no Console hint. The 6.7 menu path differs, and the import logged 3 errors. Onboarding checks for TMP Essentials and imports them with one button (the same as item 10 above).
- D03: Camera Shake logs a red error on every Play when Cinemachine 3 is missing. Make it one warning, or untick the Setting by default without Cinemachine.
- D04 / D05: Fill Rows is hard to find, and the wizard's Next doesn't fill rows. Make Next do it, or disable Next until it's done (with item 2).
- D06: the Settings Page card 1 still shows "Add Ultra" after the wizard already added Ultra.
- D08: "Reset to Defaults" in the menu resets only the open tab. Decide on purpose: label it "Reset this tab", or reset all with a confirm. Document whichever you choose.
