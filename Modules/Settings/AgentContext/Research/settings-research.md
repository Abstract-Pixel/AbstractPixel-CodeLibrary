# Settings menu research

Date of research: 2026-11-29. Web research only. Nothing in the repo was changed except this file.

Source quality key: **[official]** Unity/Microsoft/Valve/FCC docs. **[vendor]** the asset publisher's own words. **[blog]** developer write-up or press. **[mirror]** third-party copy of a store page. Anything not confirmed is marked "unconfirmed".

---

## 1. Asset: "Settings & Options Menu Creator - Complete Bundle" (CitrioN)

### What it is
- Store page: https://assetstore.unity.com/packages/tools/gui/settings-options-menu-creator-complete-bundle-275522 [vendor]
- Publisher: CitrioN. Bundle price $29.99 (listed 50% off from $59.99). Version 1.9.0, released 2026-11-25. Original Unity 2022.3.62. 17 ratings, 407 favourites. [vendor]
- The bundle = Pro + every add-on:
  - Pro: 100+ settings (graphics, audio, camera, gameplay).
  - Built-in Post Processing add-on: 80+ settings.
  - URP & HDRP Settings add-on: 100+ settings.
  - Input Rebinding add-on (New Input System).
  - Source: https://assetsale.herokuapp.com/en/contents/122777 [mirror of store text]
- Free "Lite" edition has 4 settings. https://assetstore.unity.com/packages/tools/gui/settings-options-menu-creator-lite-268863 [vendor]
- Fetching the live store page returned only metadata. The description, reviews and docs links were JS-rendered. I used the vendor's own forum thread and a store-text mirror instead.

### Settings it ships
- The vendor's pipeline-support doc lists them by name. Source: Google Doc linked from the forum thread (https://discussions.unity.com/t/released-settings-menu-creator/938009). [vendor]
- General: anisotropic filtering, anti-aliasing, LOD bias, VSync count, max queued frames, streaming mipmaps, skin weights, soft vegetation, realtime reflection probes.
- Shadows: shadow distance, shadowmask mode (and quality/resolution/cascades, Built-in only).
- Terrain: detail density, distances, tree limits (many).
- Audio: audio on/off, global listener volume, speaker mode, sample rate, voice counts, mixer volume, mixer pitch.
- Application: target framerate, run in background.
- Screen: full screen mode, monitor, screen resolution.
- Camera: field of view, near/far clip, MSAA allow, HDR allow, occlusion culling, many more.
- Render: ambient, reflection, fog.
- "Extra": Apply Changes, Load Settings, Save Settings, Reset To Default, Revert Changes, Open/Close Panel.
- URP/HDRP add-on list (vendor Google Doc): ambient occlusion, bloom, channel mixer, color adjustments (post exposure, contrast, hue, saturation), contact shadows, depth of field, film grain, fog, lens distortion, lift/gamma/gain, motion blur, panini, tonemapping, vignette, white balance, split toning. Also "Dynamic Resolution" with DLSS and FSR 2 entries, which are HDRP features.
- Observation: it is a "expose every Unity property" catalogue (280+). That is the opposite of what the owner wants.

### How a developer sets it up
- No-code, based on ScriptableObjects and prefabs. [vendor, forum thread]
- "Elements can be swapped by changing a reference on a ScriptableObject". [vendor]
- Edit-mode prefab creation from a `SettingsCollection` since v1.3, so you preview the layout without entering Play mode. [vendor]
- Manager window at Tools > CitrioN > Settings Menu Creator > Integrations. [vendor]
- Automatic keyboard and gamepad navigation set up at runtime, old and new Input System. [vendor]
- A `StyleProfile` asset reskins colours, fonts, text size in real time. [vendor]
- UI components: previous/next selector, tab menu, UI panel system, dropdown with autoscroll. [vendor]
- A quickstart video exists: https://www.youtube.com/watch?v=GKPSzXpWobI (page text not retrievable, so exact steps unconfirmed).
- Written step-by-step guide: unconfirmed. The store page points to a Quickstart Guide and docs, but the docs URLs were not retrievable.

### How settings are applied
- Each setting is a ScriptableObject-style entry that targets a Unity property (quality settings, camera, audio mixer, volume override etc.). Details beyond the settings list: unconfirmed.
- Post-processing: add-on has an "Active" toggle per effect plus per-parameter entries (see the list above). Whether it edits one global Volume, every Volume, or the URP default volume: **unconfirmed**. The vendor thread does not say.
- Upscalers: the developer said in Aug 2025 that no upscaling-filter setting exists yet (a user asked for FSR vs STP switching). He may add it to the URP/HDRP add-on "based on demand". [vendor] https://discussions.unity.com/t/released-settings-menu-creator/938009
- Localization: v1.5 added Unity Localization support. [vendor]

### Saving
- Automatic or manual. Formats: PlayerPrefs (free), JSON and XML (Pro). "Save On Close" option (v1.4). "Delete Save" menu item. [vendor]

### Public API shape and extensibility
- Custom settings without code: assign any method to a UnityEvent-based setting (example: slider drives a light's intensity). [vendor]
- Extra setting types: Boolean, Integer, Float, String, plus matching Event settings. [vendor Google Doc]
- Code API named in release notes: `SettingsCollectionUtility` (add/remove settings from code), `OnPrefabCreationActionInvoker`. Full API surface: unconfirmed. Source is included, so it is open to read once bought.

### Runtime UI system
- uGUI and UI Toolkit. UI Toolkit is flagged **BETA** with fewer features than uGUI. [vendor]
- Compatibility warnings: UI Toolkit can break in Unity 2022.1. Unity 2023.2.0 to 2023.2.6 are incompatible (TMP issues). Unity 6 recommended. [vendor via mirror]

### Reviews
- 17 ratings, no average shown. Review text could not be retrieved: **unconfirmed**. No independent Reddit or forum reviews found.
- The vendor thread shows no real complaints, only credited bug fixes. The vendor admits: some settings do nothing in some pipelines, UI Toolkit is beta, free version has few settings.
- Likely weak spots (my inference, not from sources): huge settings catalogue, many settings that are pipeline specific, no upscaler support in the URP add-on.

### Workflow ideas worth copying
1. Preview the layout in Edit mode (generate the menu prefab in the editor, not only at runtime). Source above.
2. One reskin asset (StyleProfile) for colours, fonts, text size. Cheap, and ties to text-size accessibility.
3. Setting types are tiny: bool, int, float, string, plus an "event" type that calls a method. Custom settings need no new class.
4. Auto-wire keyboard and gamepad navigation on build, so nobody sets Selectable links by hand.
5. Built-in "Apply / Revert / Reset to Default / Save / Load" as ready-made buttons.
6. Free version lets buyers try nearly everything. (Business point, not for the library.)
7. What NOT to copy: 280+ raw property settings. Players do not ask for these.

---

## 2. What players expect (PC and Steam Deck, 2024-2026)

Evidence base is mixed: Microsoft/Valve/FCC docs are solid. "What players want" is press and developer write-ups, so treat the ranking as informed judgement, not survey data. I found no hard survey numbers: **unconfirmed**.

### Graphics and display
| Setting | Priority | Evidence |
|---|---|---|
| Display mode (fullscreen / borderless / windowed) | Must have | Checklist https://gamedeveloper.com/design/create-better-game-settings-options-handy-checklist- [blog] |
| Resolution (and monitor choice) | Must have | same |
| VSync on/off | Must have | same; Unity prefers vSyncCount over software cap https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/application/targetframerate [official] |
| Frame-rate cap | Must have (PC), Steam Deck friendly | Silksong lists uncapped framerate as a headline PC feature https://www.pcgamer.com/games/action/silksong-pc-features-ultrawide-16-10-for-steam-deck-uncapped-framerate-and-more [blog, headline only] |
| Quality preset (Low/Med/High/Ultra) | Must have | checklist above wants one preset with at least four tiers |
| Upscaler + render scale | Must have if the game is GPU heavy; nice otherwise | Dragon Age offers DLSS 3, FSR 2.2, XeSS https://www.ea.com/games/dragon-age/news/pc-features [vendor]. A review praised showing the real pre-upscale resolution (HotHardware God of War, via search summary) |
| Anti-aliasing mode | Nice | checklist |
| Shadow quality / render distance | Nice | checklist |
| FOV slider | Must have for first/third-person. For a racing game: nice (chase-cam FOV) | XAG 117 https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/117 [official] |
| Brightness / gamma | Must have (old but still asked) | checklist "gamma adjustment"; Unity forum https://discussions.unity.com/t/is-there-a-standard-way-of-implementing-a-brightness-gamma-slider-in-unity/590975 |
| Motion blur toggle (or intensity) | Must have | XAG 117 and checklist |
| Camera shake / head bob intensity | Must have for a racing game (camera shake) | XAG 117 |
| Film grain, chromatic aberration, vignette toggles | Nice. Checklist says players want to disable "intrusive effects" | checklist |
| Bloom, DoF, AO toggles | Skip as separate options. Fold into preset or "effects" | checklist asks for them, but low player pull |
| Ultrawide / aspect ratio handling | Nice. Mostly a game-code task, not a settings entry | Silksong/God of War press |
| HDR output | Skip for small indie. Unconfirmed need | search summaries only |
| Show FPS counter | Nice, cheap | (common; no strong source) |

### Audio
| Setting | Priority | Evidence |
|---|---|---|
| Master + Music + SFX volume | Must have | https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/105 [official] |
| Separate voice/dialogue, ambience, UI | Must have only if game has them. For racing: engine/SFX vs music matters | XAG 105 |
| Mono toggle | Nice (accessibility, cheap) | XAG 105 |
| Mute when unfocused / run in background | Nice | Game Dev checklist (pause on focus loss) |
| Speaker mode, sample rate | Skip | vendor catalogue only |

### Controls
| Setting | Priority | Evidence |
|---|---|---|
| Rebind keys and gamepad buttons, reset bindings | Must have | Game Accessibility Guidelines https://gameaccessibilityguidelines.com/full-list/ [official-ish, community standard]; XAG 107 |
| Steering/camera sensitivity, deadzone | Must have for racing | checklist |
| Invert axis | Nice | checklist |
| Controller glyphs matching device | Must have for Steam Deck Verified | https://partner.steamgames.com/doc/steamdeck/compat [official] |
| Vibration/haptics on/off or slider | Must have (basic GAG tier "Haptics toggle/slider") | GAG full list |
| Steering assist / auto-brake toggles | Nice (GAG intermediate "assist modes"); racing-specific | GAG full list |

### Accessibility
- Game Accessibility Guidelines "basic" tier, relevant here: remappable controls, adjustable sensitivity, haptics toggle, readable default font size, high contrast UI, separate volumes, subtitles (if speech), no info by colour alone, adjustable FOV, **save and remember all settings**. https://gameaccessibilityguidelines.com/full-list/
- Text size: Xbox says PC minimum 18 px body height at 1080p, text scalable to 200%. https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101 [official]
- Steam Deck Verified: smallest text 9 px at 1280x800 required, 12 px recommended, with user-adjustable text size and contrast. https://partner.steamgames.com/doc/steamdeck/compat [official]
- Motion: option to disable camera shake, head bob, motion blur, speed lines. XAG 117.
- Colour-blind mode: GAG says no essential info by colour alone. A global colour filter is "nice"; for racing, test that position/flag colours have shape or text too.
- CVAA: FCC rules cover **communication features** (in-game chat and the UI that operates it), not gameplay. A solo/offline racing game with no chat is out of scope. https://www.fcc.gov/consumers/guides/accessibility-communications-video-games [official]. If there is online chat, text-to-speech or speech-to-text options may be needed.
- Photosensitivity: avoid flashing; XAG 118 (title seen in search summary; page content not read) [unconfirmed detail].

### Skip for a small indie racing game
- Ray tracing / path tracing options, raw terrain/LOD/streaming-mipmap sliders, audio sample rate, voice count, speaker mode, camera near/far clip, channel mixer, split toning, panini, lens distortion, contact/micro shadows.

---

## 3. Upscalers in Unity 6.x URP

Key finding: **Unity 6.7 changes this a lot.** Up to 6.6, DLSS and FSR 2+ were HDRP-only. 6.7 adds an "Upscaler Priority" system to URP with vendor packages.

### Support table, 6.6 versus 6.7
| Upscaler | URP in 6.6 | URP in 6.7 | HDRP |
|---|---|---|---|
| Bilinear, Nearest-neighbor | Yes | Yes | No |
| STP | Yes (not with dynamic res) | Yes (same limit) | Yes |
| FSR 1 | Yes | Yes | Yes |
| FSR 2 | **No** | Yes, needs AMD built-in package | Yes |
| FSR 3, FSR 4 | No | Yes, needs AMD built-in package | Yes, via package |
| DLSS 4 Super Resolution | **No** | Yes, needs NVIDIA built-in package | Yes |
| MetalFX Temporal/Spatial | No | Yes (Apple only), needs MetalFX package | Yes |
| Catmull-Rom, CAS, TAAU | No | No | Yes |

Sources:
- 6.6 table: https://docs.unity.com/en-us/engine/6000.6/manual/cameras/resolution-scale/introduction [official]
- 6.7 table (page last updated 2026-11-25): https://docs.unity.com/en-us/engine/6000.7/manual/cameras/resolution-scale/introduction.md [official]
- The 6.7 page says "6.7 Beta" in my fetch summary, but the page's own header says version 6000.7. Treat the 6.7 URP DLSS/FSR claims as documented but possibly still in flux. Final status at Unity 6.7 LTS release: unconfirmed.
- The Unity 7000.0 page has the identical table. https://docs.unity.com/en-us/engine/7000.0/manual/cameras/resolution-scale/introduction.md
- Package names/IDs for the NVIDIA and AMD "built-in packages" were not stated in the pages I could read. Install is via Package Manager (the Upscaler Priority "+" menu has an "Open Package Manager" item). **Unconfirmed: exact package ids.**

### Platform limits (6.7 URP)
- DLSS 4: Windows with D3D11, D3D12 or Vulkan. FSR 2: same. FSR 3 and 4: Windows D3D12 only. STP: compute-shader platforms, not OpenGL ES 3. FSR 1: shader model 4.5+. https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/upscaling-introduction.md [official]
- **Steam Deck**: Deck runs Linux/Proton with AMD GPU. DLSS is NVIDIA-only on Windows per the docs. FSR 3/4 are D3D12 Windows. Whether they work through Proton: **unconfirmed**. Safe set for Deck: FSR 1 and STP, plus bilinear fallback.
- Temporal upscalers need: Universal Renderer (not 2D), post-processing on, **MSAA off**, no camera stacking, camera "Allow Dynamic Resolution" off, `UniversalAdditionalCameraData` present. Reactive mask needs Opaque Texture on and Opaque Downsampling None. https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/upscaling-requirements.md [official]
- Temporal upscalers run during post-processing in place of TAA, before motion blur, bloom, tonemapping. Spatial ones (FSR 1) run in the final pass. https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/upscaling-introduction.md

### URP asset settings in 6.7
- Quality section: **Scaling Mode** (None / Supersampling / Upscaling), **Render Scale**, **Upscaler Priority** list. Runtime picks the first upscaler in the list that the platform supports. New URP assets start with STP then Auto. https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/upscaling-set-up.md and https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset.md
- DLSS 4 and FSR 2/3/4 have a **Resolution Mode**: Quality Mode (fixed render resolution, Render Scale ignored) or Custom Scaling (Render Scale used). DLSS quality modes: Maximum Performance, Balanced, Maximum Quality (default), Ultra Performance, DLAA. FSR 2/3/4 sharpness default 0.92. FSR 1 uses "Override FSR Sharpness" 0 to 1.

### Runtime API in 6.7 (exact names, from official page)
Source: https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/upscaling-change-at-runtime.md
- Prerequisite: URP asset **Scaling Mode = Upscaling**. Package must be installed for package upscalers.
- Get pipeline: `RenderPipelineManager.currentPipeline is UniversalRenderPipeline pipeline`. Exists only after the first frame renders.
- Switch: `pipeline.SetUpscaler(string upscalerId)` returns false if the id is not registered.
- List registered ids: `UniversalRenderPipeline.availableUpscalerIds`.
- Active name: `UniversalRenderPipeline.activeUpscalerName` (empty if none).
- Options: `(GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset).GetUpscalerOptions(id)` returns `UpscalerOptions` or null. Example sets `options.resolutionMode = UpscalerResolutionMode.QualityMode`. Options are shared by all cameras. In the Editor, changes write into the asset.
- `SetUpscaler` does **not** check device support. For fallback use the priority list, or check support yourself. The choice lasts until the pipeline is recreated (editing the asset or switching to a quality level with another URP asset).
- IDs: `unity.auto`, `unity.bilinear`, `unity.point`, `unity.stp`, `amd.fsr1`, `amd.fsr2`, `amd.fsr3`, `amd.fsr4`, `nvidia.dlss4`, `apple.metalfx-spatial`, `apple.metalfx-temporal`.
- `UniversalRenderPipelineAsset` also has `upscalerOptions` (list) and `isStpUsed` (read-only), per the 17.7 API page: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.7/api/UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.html [official]. URP 17.7 is assumed to be the 6.7 package (unconfirmed mapping).

### Older API (6.0 to 6.6)
- `UniversalRenderPipelineAsset.upscalingFilter` of type `UpscalingFilterSelection` (get/set), plus `renderScale`, `fsrOverrideSharpness`, `fsrSharpness`, `msaaSampleCount`, `supportsHDR`, `shadowDistance`, `shadowCascadeCount` (all get/set). https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/api/UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.html [official]
- Enum `UpscalingFilterSelection`: Auto, Linear, Point, FSR (FSR 1.0), STP. https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/api/UnityEngine.Rendering.Universal.UpscalingFilterSelection.html [official]
- `fsrSharpness` only matters if `fsrOverrideSharpness` is true.
- Whether `upscalingFilter` is obsolete or removed in 6.7: **unconfirmed**. My fetch of the 17.7 asset API page did not show it, but the fetch tool may have missed it. Check in the editor before relying on it. The library should probably branch with `#if` or reflection-free capability checks (see recommendations).
- The API docs do not say whether asset setters apply instantly or need a pipeline rebuild: unconfirmed. Changing `renderScale` at runtime is the long-standing common way and is widely used; I found no official statement.

### HDRP-only (not for this library)
- DLSS in HDRP via NVIDIA package, FSR 2, TAAU, CAS, Catmull-Rom. https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/deep-learning-super-sampling-in-hdrp.html [official]

### Before 6.7: third party
- Asset Store DLSS/FSR/XeSS wrappers for URP exist (for example "Upscaler" https://assetstore.unity.com/packages/tools/utilities/upscaler-280084, "NVIDIA DLSS - Upscaling for Unity" https://discussions.unity.com/t/released-nvidia-dlss-upscaling-for-unity-built-in-and-urp/925736). I only saw search summaries, not the pages. Not needed if the library targets 6.7+ only.

---

## 4. Global post-processing in URP

### What Unity says
- Volumes blend. Global volumes affect the camera everywhere. Priority and weight decide the winner. https://docs.unity.com/en-us/engine/current/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes [official]
- `Volume.priority`: higher overrides lower when they influence equally. `Volume.isGlobal`. `Volume.weight` 0 to 1. `Volume.profile` gives the volume its own cloned profile, `sharedProfile` is the shared asset (do not edit it at runtime). https://docs.unity3d.com/Packages/com.unity.render-pipelines.core@16.0/api/UnityEngine.Rendering.Volume.html [official]
- URP has two default global volumes: project **Default Volume Profile** and the **quality-level volume profile** (URP asset > Volumes). They have the lowest priority.
- **Pitfall**: editing a Default or Quality volume profile from script has **no effect**, because Unity caches those values. Unity's recommended fix: put a **Global Volume in the scene** with the override enabled, and change that from script. Alternative: call `VolumeManager.instance.OnVolumeProfileChanged(profile)`, which costs performance. https://docs.unity.com/en-us/engine/6000.6/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes-troubleshooting [official]
- Reading/writing overrides: `profile.TryGet(out ColorAdjustments c)`, then set `c.postExposure.Override(x)` or `.value`. (Pattern in the URP 17.1 ColorAdjustments API sample https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.1/api/UnityEngine.Rendering.Universal.ColorAdjustments.html and HDRP Volume API page which also shows `Add<T>` when the override is missing https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@8.2/manual/Volumes-API.html [official])
- Namespace trap: use `UnityEngine.Rendering.Universal`, not the old PostProcessing v2 namespace. (forum https://forum.unity.com/threads/urp-volume-cs-how-to-access-the-override-settings-at-runtime-via-script.813093/)

### Recommended pattern (my synthesis, consistent with the docs above)
- Create **one runtime Global Volume** (hidden GameObject, DontDestroyOnLoad), `priority` very high (e.g. 1000), `weight` 1, with a profile created in code: `ScriptableObject.CreateInstance<VolumeProfile>()`, then `profile.Add<MotionBlur>(true)` etc.
- Player options write only into that profile. Do not touch designers' scene volumes. Scene volumes keep their look; the override volume only overrides the parameters you set `overrideState = true` on.
- Turn effects **off** with the override: for example `MotionBlur.intensity.Override(0)` or `active = false` on the override. Because a higher-priority volume only wins for overridden parameters, "off" must be an explicit override, not an absent one.
- Caveat: a parameter-level override on the high-priority volume beats a local volume too (for example a tunnel with its own bloom). That is usually what the player wants for "off" options (motion blur, film grain, chromatic aberration), but it may not be for "brightness" (see below).
- Why not edit every profile: you can't find all of them (scene volumes, additive scenes, local volumes), edits to `sharedProfile` change assets on disk in the editor, and the default/quality profiles are cached.
- Whether this exact priority approach is documented as best practice: unconfirmed. The docs only recommend a scene Global Volume, which is the same idea.

### Brightness / gamma
- No built-in "brightness" in URP. Options seen:
  1. **ColorAdjustments.postExposure** (EV, applied right before tonemapping). Simple, one float, easy to explain as "brightness". Interacts with the tonemapper (it shifts exposure, so blacks stay black). Doc: ColorAdjustments page above.
  2. **LiftGammaGain.gamma** (Vector4 power curve on midtones). Closest to a "gamma" slider; lifts shadows without blowing highlights. API https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.1/api/UnityEngine.Rendering.Universal.LiftGammaGain.html [official]
  3. A final multiply in a custom full-screen pass. A very old Unity thread says players preferred this to changing exposure; it does not mention URP. https://discussions.unity.com/t/is-there-a-standard-way-of-implementing-a-brightness-gamma-slider-in-unity/590975 [forum]
- Practical advice (inference): use `postExposure` for "Brightness" (EV range about -1 to +1) and a small gamma lift through LiftGammaGain only if you need a separate gamma slider. Ship a calibration screen ("slider until the logo is barely visible"). Press guides say games usually ship their own calibration and ignore OS settings (search summary of https://allthings.how/best-hdr-settings-for-gaming-on-windows-11/, mixed quality [blog]).
- Tonemapping must be on for postExposure to behave as designed. Unconfirmed on how it behaves with tonemapping None; check in the editor.

### Which effects need a Volume override for player toggles
- Motion blur, film grain, chromatic aberration, vignette, bloom, depth of field, lens distortion, color adjustments: all are Volume overrides in URP (the vendor add-on list also treats them this way). https://docs.unity3d.com/Manual/urp/Volumes.html
- Anti-aliasing, MSAA, render scale, HDR, shadows are **not** volumes. They are on the URP asset or camera (`msaaSampleCount`, `renderScale`, `supportsHDR`, `shadowDistance` etc. are get/set on the asset).

---

## 5. Common UX patterns in settings menus

| Pattern | Finding | Source |
|---|---|---|
| Instant apply for most, confirm only for risky | Apply instantly and preview where possible (volume while dragging, brightness with reference image). Warn before anything needing a restart | https://bugnet.io/blog/how-to-design-a-good-options-menu [blog] |
| Apply vs save are separate | Sliders apply only; confirming or leaving the menu saves to disk. Load at launch then apply. "Apply instantly, save at boundaries" | https://uhiyama-lab.com/en/notes/unity/unity-game-settings-menu-integration/ [blog] |
| Revert timer on display changes | 10 to 15 second "keep these settings?" countdown for resolution/mode | both blogs above |
| Reset to defaults | Per tab and global | bugnet.io |
| Warn on unsaved changes when leaving | Checklist item | https://gamedeveloper.com/design/create-better-game-settings-options-handy-checklist- (2018) |
| Back button goes up one level; thumbstick and d-pad both navigate; mouse works too | Checklist | same |
| Reachable from main menu and pause menu | Don't force quitting a session to change volume | bugnet.io |
| Controller-only usable, readable at couch distance | Must for Steam Deck | bugnet.io; Steam Deck rules https://partner.steamgames.com/doc/steamdeck/compat |
| Defaults for the median player | Most players never open options | bugnet.io; Apple HIG similar |
| Store settings outside save files | New playthroughs must not reset them | bugnet.io |
| Preview filter effects inside the menu | Checklist ("Can players preview filter effects in the menu?") | Game Dev checklist |
| FOV and effect settings with plain explanation | Halo Infinite shows text explaining what higher FOV does (XAG 117) | https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/117 |
| Show performance impact next to settings | Not found as an established standard in my sources. Showing the true internal render resolution after upscaling was praised in a God of War PC review (search summary). Per-setting tooltips with a cost label: **unconfirmed** as a player-valued feature |
| Descriptions / preview images | Preview images in the menu for camera distance (Assassin's Creed Valhalla, XAG 117 example). No data on how much players value descriptions generally |

Unity technicals worth knowing:
- `Screen.SetResolution(w, h, FullScreenMode, RefreshRate)`: applied at end of frame, nearest resolution if exact missing, refresh rate only honoured in exclusive fullscreen, exclusive fullscreen is Windows-only. https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/screen/setresolution [official]
- `Application.targetFrameRate` is ignored if `QualitySettings.vSyncCount != 0` on desktop. Unity recommends vSyncCount over a software cap because the cap can microstutter. https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/application/targetframerate [official]
- Load settings in `Awake`, apply in `Start`: AudioMixer `SetFloat` may not take effect in `Awake`. (uhiyama-lab article above.)

---

## Recommendations for a small indie team

1. **Add a single "Upscaling" setting for Unity 6.7+, not a list of vendor options.** Show only upscalers that exist on this machine: use `availableUpscalerIds` and the platform table, always include `unity.auto`/bilinear. Why: Unity 6.7 adds an official runtime API (`SetUpscaler`) and players expect DLSS/FSR on PC; offering unsupported ones breaks trust.
2. **Pair it with "Render Scale" and a quality preset, and show the real render resolution.** Why: all temporal upscalers need Render Scale or Quality Mode, and showing actual resolution was praised in PC reviews. Keep sharpness internal (default 0.92 in Unity docs) rather than a player slider.
3. **Document and guard the temporal-upscaler prerequisites in one place** (MSAA off, post-processing on, no camera stacking, no dynamic resolution). Auto-switch AA when a temporal upscaler is chosen, or hide the option. Why: URP silently skips the temporal upscaler otherwise, so the setting would "do nothing".
4. **Use one hidden runtime Global Volume (high priority) for all player post-processing options.** Do not edit scene or default profiles. Why: Unity states edits to default/quality profiles have no effect (cached) and recommends a scene Global Volume. This also keeps "drag and drop" trivial, with nothing to place in scenes.
5. **Ship these post options only: Brightness (postExposure), Motion Blur, Camera Shake, plus one "Effects" toggle group (film grain, chromatic aberration, vignette).** Why: these are what XAG 117 and the settings checklist call out; bloom, DoF, AO as separate player options have little player pull.
6. **Display basics with a 15-second revert prompt on mode/resolution changes**: display mode, resolution, VSync, frame cap (with VSync/targetFrameRate rule handled for the player). Why: unviewable-resolution failures are the one thing players never forgive; Unity's own docs say `targetFrameRate` is ignored when VSync is on.
7. **Audio: master, music, SFX (engine/ambient) volumes + mono toggle; add voice/UI only if the game has them.** Why: XAG 105 and Game Accessibility Guidelines basic tier; the vendor's sample rate/speaker mode/voices settings are noise.
8. **Controls: rebind (keyboard and gamepad), reset bindings, steering/camera sensitivity, deadzone, vibration slider.** Why: GAG basic tier and checklist; Steam Deck needs controller-only menus and matching glyphs.
9. **UI scale/text size slider plus high-contrast option; never below Steam Deck's 9 px (aim 12 px at 1280x800).** Why: Steam Deck Verified requires it and XAG 101 expects scalable text up to 200%. A StyleProfile-like single asset (copied from the Asset Store package) keeps it cheap.
10. **Menu behaviour defaults: instant apply, apply-vs-save separated (save when leaving the menu), per-tab and global Reset, back = one level, reachable from pause menu, auto controller navigation, edit-mode preview of the generated menu.** Why: every item here is repeated across sources and costs little code; edit-mode preview and auto-nav are the best workflow ideas in the CitrioN package.

### Things to explicitly NOT add
- HDR output, speaker mode, sample rate, camera clip planes, terrain/LOD sliders, per-effect AO/DoF/bloom sliders, XeSS or vendor-specific sharpness sliders, frame generation. Why: no strong evidence players want them in a small racing game, and several are pipeline-specific.

### Open questions to verify in the editor
- Is `UniversalRenderPipelineAsset.upscalingFilter` obsolete in 6.7 and does `renderScale` still apply instantly? (unconfirmed)
- Exact NVIDIA/AMD built-in package ids, and whether FSR 3/4 or DLSS run on Steam Deck via Proton. (unconfirmed)
- How `postExposure` behaves when tonemapping is off. (unconfirmed)
- Whether the CitrioN add-on edits a global Volume or existing ones. (unconfirmed; source is included with the asset)
