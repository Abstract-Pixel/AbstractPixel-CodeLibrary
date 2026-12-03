using System.Runtime.CompilerServices;

// The test assemblies check internal parts of the save system directly.
[assembly: InternalsVisibleTo("AbstractPixel.SaveSystem.Tests")]
[assembly: InternalsVisibleTo("AbstractPixel.SaveSystem.PlayModeTests")]
// The Settings tests start a save system on memory storage, like the save system's own tests.
[assembly: InternalsVisibleTo("AbstractPixel.Settings.PlayModeTests")]
// Settings starts before the first scene too, and makes sure the save system has started before it reads (SaveStartup.EnsureStarted).
[assembly: InternalsVisibleTo("AbstractPixel.Settings")]
// The editor menu's Load All re-reads save files through the internal session.
[assembly: InternalsVisibleTo("AbstractPixel.SaveSystem.Editor")]
// The sample tests expect the save system's messages without printing them (SaveLog.Expect).
[assembly: InternalsVisibleTo("AbstractPixel.SaveSystem.Samples.Tests")]
// The docs try-it lessons run the real disk writer, serializer and upgrade chain.
[assembly: InternalsVisibleTo("AbstractPixel.SaveSystem.Editor.Documentation")]
