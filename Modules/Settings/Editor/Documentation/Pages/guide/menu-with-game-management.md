# Moving the menu to game management <!-- level 1 -->

<!-- layout new -->

Game management can open and close the menu for you. Move the menu from your own open and close to it in six steps.

## Steps

1. Make sure the menu is a **prefab inside Assets**. Drag it from the scene into the Project window if needed.
2. Open game management's setup window, go to the Settings screen step, choose "Use my own" and pick the prefab. It adds a **State Menu Reactor** that shows the first child (Content).
3. Remove your own open and close: the SetActive entries in On Click, and the Escape or B script.
4. Point the button that opened Settings at a **State Button Requester** for the Settings state.
5. Add a **Back Requester** for the Settings state to the menu, and point the Back button's On Click at `BackRequester.Back`.
6. Check that the State Menu Reactor's Content is the **Content** object.

Press Play: the button opens Settings, Back and Escape leave it, and the gamepad lands on the first Row.

> [!NOTE]
> The words state, requester and reactor are explained in the Game Management documentation. Open it from **Tools > External Project Tools > Game Management > Open Game Management Documentation**.
