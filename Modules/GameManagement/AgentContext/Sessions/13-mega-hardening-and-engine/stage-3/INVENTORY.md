# Stage 3 inventory (owner rule: move only what the engine does not have yet)

Engine = `EditorModules/Documentation` (E). Scene docs = `Modules/SceneManagement/Editor/...` (S). State after commit 5fe8a96.
(a) in the engine already, do nothing. (b) only in the Scene, move. (c) both, keep the engine's, delete the Scene copy.

| Piece | (a) Engine already has | (b) Only in the Scene | (c) Duplicated |
|---|---|---|---|
| 12a services (page cache, search, glossary, contents, topics, source, member reading, type index/header, decisions, locate) | Nothing before stage 3 | Were all in S; MOVED in 5fe8a96 to `E/Services` and `E/Reflection` | none left |
| Window: history, trail, page rail, rail resizer | `E/Window/DocsHistory, DocsTrail, DocsPageRail, DocsRailResizer` (S window already uses them) | Toolbar, tree, search box, split view, scroll restore, keys, resize: `S/Documentation/Window/SceneDocumentationWindow.cs` (693 lines) | none |
| 12b item 1 window base | pieces above only | the shell above | none: extract only the shell, reuse the four engine classes |
| 12b item 2 host base | `E/Rendering/IDocsHost.cs` (interface), `DocsChip`, `DocsLinkEvents`, `DocsIcons`, `DocsTypeColours` | link/term/tooltip/image/source-path logic: `S/.../Content/SceneDocsHost.cs` (~325 lines) | none |
| 12b item 3 actions | `DocsChip.Create` draws the chip only | all of `S/.../Content/SceneDocsActions.cs` (select, ping, open script, play, stop are generic; open-sample, select-in-scene, picker, settings stay) | none |
| 12b item 4 directives | `E/Rendering/DocsDirective.cs`, `MarkdownParser` (takes a known-name set), `DocsRenderer` | the name list: `S/.../Content/SceneDocsDirectives.cs` mixes core and Scene names | none: put the core names in E, keep Scene extras in S |
| 12b item 5 help bases | `E/Window/DocsHelpButtons.cs` already has Button, LearnMore, HelpRow, TabBarButton, TitleBarButton (ALREADY IN THE ENGINE) | `S/Help/SceneSystemDocs.cs` (open by topic through a handler), `S/Documentation/HelpEditors/SceneDocsHelpEditor.cs` | `S/Help/SceneSystemHelp.cs` is already a thin wrapper over `DocsHelpButtons`: keep as is |
| Cleanups: Scene words in engine | none | engine strings still carrying Scene words: `Window/DocsRailResizer.cs` key `AbstractPixel.SceneDocs.RailWidth`, `Rendering/DocsNewLayout.cs:146` key `scene-docs-foldout:`, `Rendering/DocsStepList.cs:43` tooltip "scene system reports" (the log prefix is already out) | |
| Cleanup: SearchNamespaces per host | `E/Rendering/DocsTypeColours.cs` has a shared list | `SceneDocsHost` fills it in an `InitializeOnLoadMethod` | shared mutable list to make per host |
| Cleanup: per-module title, prefs prefix, accent | `DocsModuleSettings` exists (extend it, do not add a second settings type) | window title constant in S window | |
| Cleanup: search/FileFor refresh | done in 5fe8a96 (`DocsAssetWatcher`) | | |
| Cleanup: delete `SceneDocsMembers.cs` | done in 5fe8a96 | | |

So already done or already in the engine: 12a in full, the help buttons (item 5 except SceneSystemDocs handler and SceneDocsHelpEditor), the four window helper classes, the log-prefix, search refresh, FileFor, SceneDocsMembers delete. Left to build: window shell, generic host part, generic actions, core directive names, SceneSystemDocs/HelpEditor bases, three string cleanups, SearchNamespaces per host, settings title/prefs/accent.
