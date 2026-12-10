# VibroSort modified source files

This patch is designed to be copied over the original `VibroSort-main` project you uploaded.

## Apply the patch

1. Extract your original `VibroSort-main` project ZIP.
2. Extract this patch ZIP.
3. Copy the `VibroSort-main/Assets/...` folders from this patch into the matching locations in the original project, allowing files to be replaced.
4. Open the project using the Unity version specified in `ProjectSettings/ProjectVersion.txt` in the original project.

The patch keeps the original `.meta` files and GUIDs untouched. It replaces the source files and the main `Game.unity` scene.

## Haptic design

Touching an object plays a category identity cue. Touching a bin plays the same cue for that bin's category. The bin-category cue is important because bin assignments are randomized at the start of each run.

| Category | Cue |
|---|---|
| Concrete | 1 short pulse |
| Squishy | 2 short pulses |
| Chalky | 3 short pulses |
| Bruisy | 4 short pulses |
| Alien | 5 short pulses |

Each pulse is 100 ms, with a 100 ms silent gap between pulses. The cue is finite and plays once on initial touch. Touching a different object or bin starts that item's cue on that controller.

The cue communicates category identity only. It does not read the scoreboard and does not report correct/incorrect sorting.

## Other source changes

- Fixed the random object selection so all five categories can appear in the additional random spawns.
- Added a guard against invalid object-generator settings.
- Reset scoreboard trial state when starting another run.
- Prevented the scoreboard from ending a trial when it is not running.
- Set `Debug Without Lightsout` to false in the main `Game` scene, as required for final videos/submission.
- Made bin trigger lookup more defensive.

## Required final generator settings

The supplied `Game.unity` scene already has:
- `Num Objs To Spawn = 12`
- `Min Per Cat = 1`

These settings should be checked in the Unity Inspector after opening the patched project.

## Important verification note

These are modified Unity source/project files, not a compiled APK. The project has not been compiled in Unity or tested on a physical Quest headset in this environment. Before submission, the project still needs to be opened and built with the course's supported Unity version, then tested on the Quest 2. Check the Unity Console for compile errors and verify the five category patterns by touch.

## Files included

- `Assets/Vibro Sort Game/Scripts/HapticHand.cs`
- `Assets/Vibro Sort Game/Scripts/HapticInteractable.cs`
- `Assets/Vibro Sort Game/Scripts/HapticsManager.cs`
- `Assets/Vibro Sort Game/Scripts/SortInteractable.cs`
- `Assets/Vibro Sort Game/Scripts/BinCheck.cs`
- `Assets/Vibro Sort Game/Scripts/ObjectGenerator.cs`
- `Assets/Vibro Sort Game/Scripts/Scoreboard.cs`
- `Assets/Vibro Sort Game/Scenes/Game.unity`
