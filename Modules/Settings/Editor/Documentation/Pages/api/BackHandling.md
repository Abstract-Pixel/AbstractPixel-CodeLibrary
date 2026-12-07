# Back handling

<!-- layout new -->

How the player leaves the menu: the Back button, and Escape or the gamepad's cancel button. The library does not close the menu itself, so you pick one of two ways.

## When you use it

Every menu needs one of the two ways below.

## Main parts

- **Without game management**: the Back button's On Click turns Content off, and a small script of yours does the same on cancel.
- **With game management**: a Back Requester for the Settings state. The Back button calls `BackRequester.Back`.

## Related

- [Menu without game management](../guide/menu-without-game-management.md)
- [Moving the menu to game management](../guide/menu-with-game-management.md)
