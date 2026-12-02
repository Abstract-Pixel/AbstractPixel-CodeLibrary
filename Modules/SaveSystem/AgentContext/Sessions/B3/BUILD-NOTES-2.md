# B3 build notes 2: file format from two settings
Library commit 606d3c00. Fields `EditorFileFormat` (default Readable) and `BuildFileFormat` (default Compact) in SaveSystemConfigSO; `GetFileFormat(isEditor)` is the tested choice. `SaveJson(format)` no longer takes the dev-build flag. Docs: SaveFileFormat.html, SaveSystemConfigSO.html, glossary.
Tests (Lab): `unity recompile` first (Editor had stale code), then
`unity command test run --mode editor --filter AbstractPixel.SaveSystem.Tests --filter-type Assembly` -> all pass.
Rally (game-management-rework): submodule fast-forwarded to 606d3c00 (removed one untracked HANDOFF.md.meta that blocked it); SaveSystemConfig.asset now Editor=1, Build=2 (compact).
`unity recompile`, then `unity command run_tests --mode editor --filter Assembly-CSharp-Editor --filter_type assembly` -> 192/202 (baseline).
Dev build: `unity command run_script --file AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs --entry BuildOneLevelPlayer.Run --args '["Dev"]'` -> Builds/GmDogfood/Dev (client times out at 30s; the build still finishes; Assembly-CSharp.dll 11:00:59 and the SaveSystem dll contains BuildFileFormat). Player NOT run.
