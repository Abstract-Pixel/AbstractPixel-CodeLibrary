using System.Runtime.CompilerServices;

// The editor reads data game code has no use for, such as which Own values the developer picked.
[assembly: InternalsVisibleTo("AbstractPixel.GameManagement.Editor")]
// The debugger reads the applied effects and whether the journal moved.
[assembly: InternalsVisibleTo("AbstractPixel.GameManagement.Debugger")]
// The BroAudio trigger lives in its own assembly and uses the loop book and loop handle.
[assembly: InternalsVisibleTo("AbstractPixel.GameManagement.BroAudio")]
// The BroAudio PlayMode test hands the trigger a fake loop handle.
[assembly: InternalsVisibleTo("AbstractPixel.GameManagement.BroAudioPlayModeTests")]
// The tests build the watchdog and read the effects it compares.
[assembly: InternalsVisibleTo("AbstractPixel.GameManagement.Tests")]
