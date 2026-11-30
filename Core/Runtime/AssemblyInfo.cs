using System.Runtime.CompilerServices;

// The Core tests reset the input device tracker between cases.
[assembly: InternalsVisibleTo("AbstractPixel.Core.Tests.Editor")]
