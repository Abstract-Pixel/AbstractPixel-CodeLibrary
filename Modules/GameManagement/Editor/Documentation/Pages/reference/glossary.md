# Glossary <!-- level 0 -->

The words of Game Management. The full list is in the module GLOSSARY.md file.

- **State**: one named situation of the game, such as Main Menu, Play, Pause or Game Over. It is an asset.
- **State catalog**: the ordered list of every state. Higher in the list wins.
- **Rank**: a main state's place in the state catalog.
- **Top state**: the state in control now. Its effects apply.
- **Sub-state**: a state that opens over one of its parents and returns to it on close.
- **Parent**: a state that a sub-state may open over.
- **Requester**: something that asks the state machine to enter or leave a state.
- **Reactor**: something that reacts when a state is entered or left.
