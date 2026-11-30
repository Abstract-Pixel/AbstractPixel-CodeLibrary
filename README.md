# Abstract Pixel Code Library

Framework for Unity projects, focusing on core utilities, architectural foundations, and robust feature modules.
A lot of it has been tranferred and rwefactored from past AbstractPixel Studios Projects

## Installation

### Via Local Disk
1. Open the **Package Manager** in Unity.
2. Click the `+` icon and select **"Add package from disk..."**.
3. Select the `package.json` file in your local repository.

### Via Git URL
1. Open the **Package Manager**.
2. Click the `+` icon and select **"Add package from git URL..."**.
3. Paste the repository URL: `https://github.com/Abstract-Pixel/AbstractPixel-CodeLibrary.git`

## Packages your project needs

The library's `package.json` installs Newtonsoft Json and the Input System for you. Install the rest from the Package Manager
(Unity Registry) when you use the part that needs it:

| Package | Needed by |
|---|---|
| Input System (`com.unity.inputsystem`) | Game Management, Input Rebinding, Rumble |
| Unity UI (`com.unity.ugui`) and TextMeshPro | The menus that Game Management and Settings make. After the first install open **Window > TextMeshPro > Import TMP Essential Resources**, or text does not show |
| Timeline (`com.unity.timeline`) | The launch scene release marker (Scene Management). Without it that one part is skipped and everything else compiles |
| BroAudio (`com.ami.broaudio`) | `GameStateAudioTrigger` and the BroAudio Timeline module. Optional |
| Addressables, Steamworks | Optional, behind the module that uses them |

Unity 6.7 beta: a brand new 6.7 project can fail to compile in Unity's own `com.unity.pipeline` and URP core packages. That
comes from the beta packages, not from this library. Use a 6.7 beta that has fixed them or a 6.3 project.

A package added by path (`file:`) is read-only for you, but Unity still writes `.meta` files into it. Git shows them as
untracked files in the library; do not commit them to your game, and leave the library's own `.meta` files alone.

## Usage
Refer to the `CHANGELOG.md` for version history and upgrade notes. 
For internal documentation, check the `Modules/SaveSystem` and `Core/Runtime` folder headers.

---
*Maintained by Abstract Pixel Studios.*