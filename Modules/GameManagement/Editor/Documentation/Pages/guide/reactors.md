# Reactors <!-- level 0 -->

<!-- layout new -->

Adding a state: a reactor is a scene script that responds when a state changes. Add one to your menu, HUD or audio object.

Every component below is in Add Component > Abstract Pixel > Game Management.

| Component | When you add it | What it reacts to | What the player sees |
|---|---|---|---|
| State Menu | A menu belongs to a state | Its state entering, applying and leaving | The menu shows with its state and hides with it |
| HUD Toggle | The HUD should follow the states | The HUD effect of the top state | The HUD shows or hides |
| State Audio | A sound belongs to a state | Its state entering and leaving | A sound plays while the state is active |
| Game State Audio Trigger | You use BroAudio | Any state entering or leaving | Sounds on enter and exit, loops stop on leave |

## State Menu

It shows a menu while its state is active. The Content field holds the menu object, which must be a child, not the object the component is on.

- **Reveal:** show on enter, or once the effects have applied. The default is once they have applied.
- **Hide while covered:** a menu hides while a sub-state is on top, and shows again when it leaves. On by default.

## HUD Toggle

It switches its HUD object on or off as the HUD effect of the top state asks. The HUD must be a child, for the same reason.

## State Audio

It plays an Audio Source while its state is active and stops it when the state leaves. Play on enter starts it before the delay, not when the effects apply.

## Game State Audio Trigger

It needs the BroAudio package and lives in its own assembly. Without the package a scene shows Missing Script and the rest of the module works.

## The order reactors run in

Every reactor is built on a state watch. It tells the reactor three things, always in this order: the state entered, its effects applied, the state left.

- **Already active:** a reactor that starts late is told at once. A state past its delay reports Entered and Applied together.
- **Your own reactor:** listen to `GameStates.Changed`, as this library script does.

```cs source=lib:Modules/GameManagement/Runtime/Audio/BroAudio/GameStateAudioTrigger.cs
GameStates.Changed += HandleGameStatesChanged;
// ...
GameStates.Changed -= HandleGameStatesChanged;
```

## When a reactor throws

The machine logs the exception and carries on. The other reactors and the next steps still run. The Console line names the script and the method that threw.

<details><summary>If it goes wrong</summary>

- **A menu never shows:** the State Menu has no state or no content. The Console says which.
- **A HUD or menu switched itself off:** it was on the same object as the component. Move it to a child.

</details>
