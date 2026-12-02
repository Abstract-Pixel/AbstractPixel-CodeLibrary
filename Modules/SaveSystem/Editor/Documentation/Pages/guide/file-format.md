# Save file format <!-- level 2 -->

<!-- layout new -->

Save files are JSON text. One setting decides if that text is easy to read or small. By the end of this page you know which to pick and where to set it.

## Two choices <!-- level 2 -->

| Format | What the file looks like | Use it for |
|---|---|---|
| Readable | Indented, one field per line. | Looking at a file by hand while you build the game. |
| Compact | One short line. | Players' machines: smaller and faster to write. |

Nothing is compressed in either format. The data is the same.

## Where to set it <!-- level 2 -->

Two settings on the `SaveSystemConfigSO` choose the format:

- **Editor File Format** applies when the game runs in the Unity Editor. Default: Readable.
- **Build File Format** applies to every build, development or release. Default: Compact.

A config from an older version that still holds "Auto" is not an error. Each setting reads it as its own default: Readable in the Editor, Compact in a build.

## Try the formats <!-- level 2 -->

Pick a value, and pick which setting you mean. The file text and size below come from the same serializer the game uses.

<!-- format-preview -->

## Changing it later <!-- level 2 -->

The library reads both formats, so you can switch at any time. A file keeps its old format until the next save writes it again in the current one.

> [!TIP]
> To look at a build's files, set Build File Format to Readable for a test build, then back to Compact before you ship.

See [Platforms](platforms.md) for where save files live on each platform.
