# GameWatchdog

<!-- layout new -->

A class. Warn-only observer: compares the real game with what the top state wants and logs one warning when they differ for too long. It only warns. It never changes the game.

<!-- type-header AbstractPixel.GameManagement.GameWatchdog -->

<!-- action select "Packages/com.abstractpixel.library/Modules/GameManagement/Runtime/Watchdog/GameWatchdog.cs" "Select the script" -->

Part of [Debugger](../guide/debugger.md).

<!-- members AbstractPixel.GameManagement.GameWatchdog -->

## WatchdogFrame

A struct. Everything the watchdog rule needs for one frame.

<!-- members AbstractPixel.GameManagement.WatchdogFrame -->

## WatchdogReading

A struct. What the game does and what the top state wants for one effect (cursor, HUD or input maps), as plain words.

<!-- members AbstractPixel.GameManagement.WatchdogReading -->

## WatchdogWarning

A struct. One watchdog warning: which rule fired and what differs, in plain words.

<!-- members AbstractPixel.GameManagement.WatchdogWarning -->
