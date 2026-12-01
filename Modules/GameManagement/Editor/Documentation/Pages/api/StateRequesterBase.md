# StateRequesterBase

<!-- layout new -->

An abstract class. Base of the state requesters: a state, what to do with it, and an optional gate state that must be active. The gate state must be active for the request to work.

`Fire()` sends the request. Hook your own game events to it, for example `health.Died += Fire;`. See [Trigger a state from your game rules](../guide/requesters.md#trigger-a-state-from-your-game-rules-win-lose-bonus).

<!-- type-header AbstractPixel.GameManagement.StateRequesterBase -->

<!-- action select "Packages/com.abstractpixel.library/Modules/GameManagement/Runtime/Requesters/Shared/StateRequesterBase.cs" "Select the script" -->

Part of [Requesters](../guide/requesters.md).

<!-- members AbstractPixel.GameManagement.StateRequesterBase -->

## StateRequestKind

An enum. What a requester asks the machine to do with its state.

<!-- members AbstractPixel.GameManagement.StateRequestKind -->
