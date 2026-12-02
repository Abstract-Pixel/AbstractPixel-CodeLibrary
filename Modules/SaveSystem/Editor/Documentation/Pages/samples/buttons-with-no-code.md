# Sample 02: Buttons with no code <!-- level 0 -->

<!-- layout new -->

A level saved with no code at all: three ready-made saver components and buttons wired in the Inspector. It needs uGUI and the Input System's UI input module.

## Find it in <!-- level 0 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/02 Buttons With No Code/Buttons With No Code.unity" "Crate" "SaveTransform" -->

The Save button is nested under Canvas, so its path has more steps. Each step is a button that selects that object:

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/02 Buttons With No Code/Buttons With No Code.unity" "Canvas/Buttons/Save Button" "Button" -->

## Try it in Play mode <!-- level 0 -->

Open `02 Buttons With No Code/Buttons With No Code.unity` and press Play.

1. Drag the Crate somewhere else in the Game view. Press Turn the lamp off and Pick up the coin.
2. Press Save. "Saved!" appears, sent by the On Saved event.
3. Stop, then press Play again.

You should see: The crate is where you left it, the lamp is off and the coin is gone. A picked-up coin stays gone in this game profile.

## What to look at in the code <!-- level 0 -->

This sample has no script of its own. Select each button and read its On Click list: Save calls `MonoSaveActions.SaveAll`, the lamp buttons call `GameObject.SetActive`, and Pick up the coin calls `SaveDestroyed.DestroyAndForget`. Never use a plain Destroy on a saved object: the coin would come back. The Crate has `SaveTransform`, the Lamp has `SaveActiveState` and the Coin has `SaveDestroyed`.

Each saved object has a Savable Bridge. The editor adds one when you add a saver component.

## Read more

The guide: [Save objects](../guide/save-objects.md).

Previous: [Sample 01: Save a field](save-a-field.md) · Next: [Sample 03: Save slots and Continue](save-slots-and-continue.md)
