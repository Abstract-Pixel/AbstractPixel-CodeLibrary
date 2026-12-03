using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("AbstractPixel.Settings.Tests")]
[assembly: InternalsVisibleTo("AbstractPixel.Settings.PlayModeTests")]
// The debug toolbar edits the saved Settings file through the internal save adapter.
[assembly: InternalsVisibleTo("AbstractPixel.Settings.Editor")]
