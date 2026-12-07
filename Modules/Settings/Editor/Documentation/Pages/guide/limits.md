# Known limits <!-- level 1 -->

<!-- layout new -->

What Settings doesn't do today, and what to do about it. The library's CHANGELOG lists what changed in each version.

## By design

- **URP only.** Built-in and HDRP are not supported.
- **PC and Steam Deck.** Consoles are not supported yet.
- **No menu art.** The menu is plain, made to be restyled: see [Make a copy](make-a-copy.md).
- **No open and close script without game management.** About ten lines of your own: see [Menu without game management](menu-without-game-management.md).

## Known gaps

- **A local Volume that is off when its scene loads** doesn't get the Brightness offset when it turns on later. Keep such Volumes on and set their weight to 0 instead.
- **Saved slider values are not checked against the slider's range.** A hand-edited settings file can hold a volume of 50. Players who don't edit files never see this.
- **The Graphics Preset swaps Unity's quality level.** Graphics Settings that are not in the Preset table can go back to that quality level's own values. Put every Graphics Setting you offer into the Preset table.
- **A Unity quality level has its own VSync Count.** Keep it the same in every quality level, or a Preset change also changes VSync.

## Related

- [Troubleshooting](troubleshooting.md)
- [Saving and game updates](saving-and-updates.md)
