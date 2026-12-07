# Settings catalog <!-- level 0 -->

<!-- layout new -->

Every Setting the package comes with, by [Category](term:category). Keep the ones your game needs and switch off or remove the rest.

The Template [Registry](term:registry) lists all of them, so Create Settings gives you every one. A [Setting](term:setting) that your game doesn't need can be switched off (not [Enabled](term:enabled)) or removed: see [Add or remove a Setting](add-and-remove.md).

Kinds: **slider** (a number between two limits), **options** (a dropdown with a fixed list), **on/off** (a toggle).

## Graphics

| Setting | What it does | Kind |
|---|---|---|
| [Graphics Preset](graphics-preset.md) | Picks Low, Medium, High… and sets the other Graphics Settings to match. | options |
| [Upscaler](upscaler.md) | Draws the game smaller and scales it up with FSR, STP or DLSS. | options |
| [Upscaler Quality](upscaler.md#upscaler-quality) | Names the render scale: Native, Quality, Balanced, Performance. | options |
| [Render Scale](render-scale.md) | How big the 3D picture is drawn compared to the screen. | slider |
| [Hardware Anti-aliasing (MSAA)](anti-aliasing.md) | Smooths jagged edges with MSAA. | options |
| [Software Anti-aliasing](anti-aliasing.md#software-anti-aliasing) | Smooths jagged edges with FXAA, SMAA or TAA. | options |
| [Shadow Quality](shadow-quality.md) | Shadow distance, sharpness and cascades. | options |
| [Lighting Quality](lighting-quality.md) | How many extra lights can light one object. | options |
| [Texture Quality](texture-quality.md) | Full, half, quarter or eighth size textures. | options |
| [Terrain Quality](terrain-quality.md) | Terrain detail, grass and tree distances. | options |
| [Motion Blur](motion-blur.md) | How much the picture blurs when the camera moves fast. | slider |

## Display

| Setting | What it does | Kind |
|---|---|---|
| [Resolution](screen.md) | The window or screen size. | options |
| [Display Mode](screen.md#display-mode) | Exclusive fullscreen, borderless window or windowed. | options |
| [Monitor](screen.md#monitor) | Which monitor the game shows on. | options |
| [Frame Rate Limit](frame-rate.md) | The most frames per second the game draws. | options |
| [VSync](frame-rate.md#vsync) | Waits for the screen's refresh, to stop tearing. | options |
| [Field of View](fov.md) | How wide the camera sees. | slider |
| [Brightness](brightness.md) | Makes every level lighter or darker. | slider |
| [UI Scale](ui-scale.md) | How big menus and the HUD are. | slider |
| [FPS Counter](fps-counter.md) | Shows frames per second in a corner. | options |

## Audio

| Setting | What it does | Kind |
|---|---|---|
| [Master, Music, SFX, UI, Ambience Volume](volumes.md) | The loudness of all sound or one kind of sound. | slider |

## Gameplay

| Setting | What it does | Kind |
|---|---|---|
| [Mouse X and Y Sensitivity](camera-look.md) | How fast the camera turns with the mouse. | slider |
| [Controller X and Y Sensitivity](camera-look.md) | How fast the camera turns with a stick. | slider |
| [Invert Horizontal and Vertical](camera-look.md#invert-the-camera) | Flips which way the camera turns. | on/off |
| [Camera Shake](camera-shake.md) | How much the camera shakes on hits and crashes. | slider |

The Controls Category has no built-in Settings. It holds your game's key rebinding Rows.

## Which ones a small game keeps

> [!NOTE]
> A first-person or third-person 3D game keeps almost everything. A 2D game usually switches off Field of View, Motion Blur, Terrain Quality, Shadow Quality, the camera Settings and Camera Shake. A game without Cinemachine can leave out the camera Settings and Camera Shake: they change nothing without it.

## Related

- [Add or remove a Setting](add-and-remove.md)
- [Make your own Setting](../guide/make-your-own-setting.md)
- [Settings Page and Settings setup](../guide/settings-page.md)
