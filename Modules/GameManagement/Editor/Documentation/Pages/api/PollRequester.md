# PollRequester

<!-- layout new -->

An abstract class. Checks a yes-or-no question each frame and sends its request once each time the answer turns to yes. Override `IsMet` to write your own. It asks once each time the answer turns true, not every frame.

<!-- type-header AbstractPixel.GameManagement.PollRequester -->

<!-- action select "Packages/com.abstractpixel.library/Modules/GameManagement/Runtime/Requesters/PollRequester.cs" "Select the script" -->

Part of [Requesters](../guide/requesters.md).

<!-- members AbstractPixel.GameManagement.PollRequester -->

## PollBecameTrueCheck

A class. True once when a value turns from false to true, so a poll does not send a request every frame.

<!-- members AbstractPixel.GameManagement.PollBecameTrueCheck -->
