# Settings catalog <!-- level 0 -->

<!-- layout new -->

Every Setting the package comes with, by [Category](term:category). Keep the ones your game needs and switch off or remove the rest.

The Template [Registry](term:registry) lists all of them, so Create Settings gives you every one. A [Setting](term:setting) that your game doesn't need can be switched off (not [Enabled](term:enabled)) or removed: see [Add or remove a Setting](add-and-remove.md).

**32 built-in Settings:** Graphics 11, Display 9, Audio 5, Gameplay 7.

Kinds: **slider** (a number between two limits), **options** (a dropdown with a fixed list), **on/off** (a toggle).

## Graphics

**11 Settings**

| # | Setting | What it does | Kind |
|---|---|---|---|
| 1 | [Graphics Preset](graphics-preset.md) | Picks Low, Medium, High… and sets the other Graphics Settings to match. | options |
| 2 | [Upscaler](upscaler.md) | Draws the game smaller and scales it up with FSR, STP or DLSS. | options |
| 3 | [Upscaler Quality](upscaler.md#upscaler-quality) | Names the render scale: Native, Quality, Balanced, Performance. | options |
| 4 | [Render Scale](render-scale.md) | How big the 3D picture is drawn compared to the screen. | slider |
| 5 | [Hardware Anti-aliasing (MSAA)](anti-aliasing.md) | Smooths jagged edges with MSAA. | options |
| 6 | [Software Anti-aliasing](anti-aliasing.md#software-anti-aliasing) | Smooths jagged edges with FXAA, SMAA or TAA. | options |
| 7 | [Shadow Quality](shadow-quality.md) | Shadow distance, sharpness and cascades. | options |
| 8 | [Lighting Quality](lighting-quality.md) | How many extra lights can light one object. | options |
| 9 | [Texture Quality](texture-quality.md) | Full, half, quarter or eighth size textures. | options |
| 10 | [Terrain Quality](terrain-quality.md) | Terrain detail, grass and tree distances. | options |
| 11 | [Motion Blur](motion-blur.md) | How much the picture blurs when the camera moves fast. | slider |

## Display

**9 Settings**

| # | Setting | What it does | Kind |
|---|---|---|---|
| 1 | [Resolution](screen.md) | The window or screen size. | options |
| 2 | [Display Mode](screen.md#display-mode) | Exclusive fullscreen, borderless window or windowed. | options |
| 3 | [Monitor](screen.md#monitor) | Which monitor the game shows on. | options |
| 4 | [Frame Rate Limit](frame-rate.md) | The most frames per second the game draws. | options |
| 5 | [VSync](frame-rate.md#vsync) | Waits for the screen's refresh, to stop tearing. | options |
| 6 | [Field of View](fov.md) | How wide the camera sees. | slider |
| 7 | [Brightness](brightness.md) | Makes every level lighter or darker. | slider |
| 8 | [UI Scale](ui-scale.md) | How big menus and the HUD are. | slider |
| 9 | [FPS Counter](fps-counter.md) | Shows frames per second in a corner. | options |

## Audio

**5 Settings**

| # | Setting | What it does | Kind |
|---|---|---|---|
| 1 | [Master Volume](volumes.md) | The loudness of all sound. | slider |
| 2 | [Music Volume](volumes.md) | The loudness of music. | slider |
| 3 | [SFX Volume](volumes.md) | The loudness of sound effects. | slider |
| 4 | [UI Volume](volumes.md) | The loudness of menu sounds. | slider |
| 5 | [Ambience Volume](volumes.md) | The loudness of background sound. | slider |

## Gameplay

**7 Settings**

| # | Setting | What it does | Kind |
|---|---|---|---|
| 1 | [Mouse X Sensitivity](camera-look.md) | How fast the camera turns left and right with the mouse. | slider |
| 2 | [Mouse Y Sensitivity](camera-look.md) | How fast the camera turns up and down with the mouse. | slider |
| 3 | [Controller X Sensitivity](camera-look.md) | How fast the camera turns left and right with a stick. | slider |
| 4 | [Controller Y Sensitivity](camera-look.md) | How fast the camera turns up and down with a stick. | slider |
| 5 | [Invert Horizontal](camera-look.md#invert-the-camera) | Flips which way the camera turns left and right. | on/off |
| 6 | [Invert Vertical](camera-look.md#invert-the-camera) | Flips which way the camera turns up and down. | on/off |
| 7 | [Camera Shake](camera-shake.md) | How much the camera shakes on hits and crashes. | slider |

The Controls Category has no built-in Settings. It holds your game's key rebinding Rows.

## Which ones a small game keeps

> [!NOTE]
> A first-person or third-person 3D game keeps almost everything. A 2D game usually switches off Field of View, Motion Blur, Terrain Quality, Shadow Quality, the camera Settings and Camera Shake. A game without Cinemachine can leave out the camera Settings and Camera Shake: they change nothing without it.

## Related

- [Add or remove a Setting](add-and-remove.md)
- [Make your own Setting](../guide/make-your-own-setting.md)
- [Settings Page and Settings setup](../guide/settings-page.md)
