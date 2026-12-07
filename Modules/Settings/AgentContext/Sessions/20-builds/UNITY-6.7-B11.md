# Unity 6000.7.0b11 move (GmStrangerTest, SettingsStrangerTest)

Library for both: Lab main 3b3ecf13. Both projects now say 6000.7.0b11. 6000.7.0b4 not touched (not uninstalled).

## What changed
- Upgrade with `unity projects upgrade --to 6000.7.0b11 --no-cloud` (no Unity Cloud link made). The owner accepted the b11 Software Terms in the Editor.
- Both projects had an **embedded copy of `com.unity.render-pipelines.core` from b4**. On b11 it no longer matches URP 17.7.0 (15 errors: missing `IUpscaler`, `AbstractUpscaler`, `UpscalerOptions`, `Upscaling`, `ReactiveMaskSource`). I moved the embedded copy out of `Packages/` (backups: `SettingsStrangerTest-b11-move-backup`, `GmStrangerTest-embedded-core-b4-backup`). The built-in core is used now. Compile is clean, and the `com.unity.pipeline` CLI link still works, so the old "CliCommand" patch is not needed on b11.
- Gotcha: while the upgrade compile was broken, GmStrangerTest's Settings Registry fell out of Project Settings > Player > Preloaded Assets, so the first b11 player showed a Settings menu with no rows (log: "No Settings Registry was found"). I added it back and rebuilt. A stranger who upgrades with a broken compile could hit this.

## Results
| Check | SettingsStrangerTest | GmStrangerTest |
|---|---|---|
| Clean compile | 0 errors, 0 warnings | 0 errors |
| Settings EditMode tests | 241 passed (needs `com.unity.test-framework` and `testables` in the manifest; added only for the run, then removed) | 241 passed |
| Release build (Development OFF) | n/a | Succeeded, 0 errors, 1 warning |
| Player: menu, 5 tabs, labels | n/a | PASS (b11-gm-01, b11-gm-tab-*) |
| One value kept after relaunch | n/a | PASS: brightness -1% (also 1600x900 from before) (b11-gm-02, b11-gm-03) |
| Player.log errors | n/a | none (Player-b11-run1.log, kept local: logs are git-ignored) |
| Onboarding not run | PASS (no keys set) | n/a |

## DirectX 12 on b11 (SettingsStrangerTest)
Switched Windows to Direct3D12, reopened the Editor (title shows DX12, `SystemInfo.graphicsDeviceType` Direct3D12). Selected the Settings Registry template with the Inspector open and opened the Settings Page 3 times, then captured the Inspector and the Settings Page window (b11-dx12-*.png): **no crash, Editor kept answering, 0 console errors. DX12 looks fixed on b11.** Left on DX12. Committed as `b72be48` in that project.

## Not checked
- Settings from the pause menu (Esc from the OS does not pause the player, same as on b4).
- The b11 DX12 result is three rounds plus two captures; a long session was not tried.
