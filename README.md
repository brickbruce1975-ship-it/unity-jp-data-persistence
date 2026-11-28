# Data persistence in a new repo

Junior Programmer submission for [Data persistence in a new repo](https://learn.unity.com/tutorial/submission-data-persistence-in-a-new-repo).

This is a small, Orbit-themed greybox project written as a **code submission**. It was authored on a machine that does not have the Unity Editor installed. It has **not** been opened, play-tested, or run in Unity. Do not treat the scripts as a verified playable build.

## What it is meant to show

Two different persistence problems, following CAGE lesson `ul.scene-vs-session-persistence`:

1. **Between scenes.** A rider name entered on the Menu scene is stored on a `MainManager` singleton and read on the Main (ride) scene. `Awake` sets `Instance`, calls `DontDestroyOnLoad`, and destroys a duplicate if you return to the menu.
2. **Between sessions.** The best score and the name that earned it are serialized with `JsonUtility` into `savefile.json` under `Application.persistentDataPath`, loaded in `Awake`, and written when a ride beats the record or when Exit / Save now is used. If the file is missing, the app starts with defaults.

The OnGUI menu and ride screens are stand-ins for uGUI. Wire them in the Inspector if you prefer.

## How to open it (when you have Unity)

Target Editor version is **Unity 6000.0 LTS** (`ProjectSettings/ProjectVersion.txt` is `6000.0.36f1`), which is the version named in the Unity Learn starter brief. That is not the same configuration as the Orbit desktop project (Unity `6000.5.0f1`, HDRP). This submission is a Built-in / greybox project on purpose and does not import Orbit assets.

1. Add the project folder in Unity Hub and open it with a 6000.0 LTS Editor.
2. Confirm `Assets/Scenes/Menu.unity` is index 0 and `Assets/Scenes/Main.unity` is index 1 in File &gt; Build Settings.
3. Open Menu and press Play.
4. Enter a name, start a ride, press Space to add points, end the ride, quit, and reopen to see whether the best score returns.

`GameBootstrap` attaches `MainManager` and the UI handlers at runtime, so the scenes do not depend on Inspector wiring.

## Layout

- `Assets/Scripts/MainManager.cs` — singleton, scene state, JSON session state
- `Assets/Scripts/MenuUIHandler.cs` — name field, Start, Exit (`#if UNITY_EDITOR` around `UnityEditor`), debug Save/Load
- `Assets/Scripts/RideSession.cs` — shows the rider name next to the score, records a new best
- `Assets/Scripts/GameBootstrap.cs` — runtime component setup
- `Assets/Scenes/Menu.unity`, `Assets/Scenes/Main.unity`

## Honesty notes

- Existing Orbit and boxing code was reviewed first. Orbit uses `DontDestroyOnLoad` for tooling and reads a StreamingAssets file; it does not save a player name and best score with `JsonUtility`. The boxing demo stores career stats in `PlayerPrefs`. Those projects are also private, so they were not used as this public submission.
- No Unity Learn form was submitted from this repository by the authoring pass.
