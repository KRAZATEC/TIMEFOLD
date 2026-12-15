# TIMEFOLD
An offline third-person puzzle adventure set in Aster Research Station. Mira and ORI visit the same four rooms twenty years apart. Progress is local. There is no account, timer, combat, or server requirement.

## Local artifacts · 15 December 2026

| Output | Status |
|---|---|
| Builds/TIMEFOLD-Windows-x64.zip | Playable local Windows build. A dedicated QA build completed the game and replay. |
| Builds/Android/TIMEFOLD.apk | ARM64 development APK. Signature and alignment checked, device execution pending. |
| Builds/TIMEFOLD-Walkthrough.avi | Silent recorded walkthrough. Contains all puzzle solutions. |
| Builds/TIMEFOLD-Source.zip | Project, editable assets, scripts and QA records. No caches or build outputs. |
| Builds/Manifest.json | Sizes and SHA-256 hashes of local artifacts. |

The source archive contains the project and documentation. The other downloads are separate. See [progress](Docs/Progress.md) and [inventory](Docs/Inventory.md) for remaining production gates.

## Play on Windows
Extract the complete **Builds/TIMEFOLD-Windows-x64.zip** into a folder. Open **TIMEFOLD.exe** beside TIMEFOLD_Data. In this workspace the unpacked executable is at Builds/Windows/TIMEFOLD.exe. Choose New game and walk toward the illuminated floor rings. Use the round stations, and return to your own time before crossing an opened route.

| Action | Keyboard and mouse | Controller | Touch |
|---|---|---|---|
| Move / run | WASD / hold Shift | left stick / full tilt | lower left drag / full deflection |
| Look | right mouse drag | right stick | drag upper right |
| Recenter | R | press right stick | drag |
| Operate or skip ending | E | south | Use |
| Shift at an anchor | Q | right shoulder | Shift |
| Records | J | north | Log |
| Ask ORI for the next hint | H | west | Hint |
| Pause | Escape | Menu | Pause |

Input bindings for phones and gamepads are provisional. Settings include sensitivity, inversion, caption and type options, reduced motion, audio, handedness, and quality. A full solution with spoilers is in [the test route](Docs/QA/Route.md).

## Saves
The standard Windows player uses %USERPROFILE%/AppData/LocalLow/Aster Works/TIMEFOLD/Aster1. Checkpoints use run.json with a rotating backup and a separate pre-final.json for replay. New game asks before replacing progress. Pause can reset the current unsolved room. Continue offers backup recovery if the primary is damaged. A failure notice means progress in memory may be lost on exit. Settings are in PlayerPrefs. The QA player uses a disposable path.

## Develop
Open **Game** in Unity Hub with **6000.2.6f1**. Use Git LFS when cloning the original editable Blender file. Packages and their lock are in Game/Packages. Open Assets/_Timefold/Scenes/Boot.unity and press Play. The URP template sample scene is outside the build list. Persistent owns the session. Individual additive rooms are for editing.

On this Windows host close the editor first and use PowerShell from the repository root. The script resolves the editor in its Hub installation directory. For other locations change $exe in Tools/Build/Unity.ps1. Scratch holds local logs and is ignored by Git.

```powershell
./Tools/Build/Unity.ps1 EditMode
./Tools/Build/Unity.ps1 PlayMode
./Tools/Build/Validate.ps1
./Tools/Build/Unity.ps1 Windows
./Tools/Build/Unity.ps1 Android
```

Windows writes Builds/Windows/TIMEFOLD.exe and companion files. Android needs matching Build Support, OpenJDK, SDK, NDK and access to Gradle dependencies. It targets a private ARM64 development APK. The two tasks change the active build target. See [platform notes](Docs/Release/Platforms.md) for qualification requirements.

**Regeneration is optional.** The seven scenes and prefabs are already in source control. Commit edits before running the following. Bake replaces generated scene content and assigns the build scene list. For the original geometry, run Blender in background with SourceAssets/Environment/Aster.py to regenerate Kit.json and Aster.blend first. Unity consumes the exported kit. See [architecture and extension notes](Docs/Architecture.md) before adding a puzzle or room.

```powershell
./Tools/Build/Unity.ps1 Bake
./Tools/Build/Unity.ps1 Traverse
```

Traverse creates a separate synthetic-input Windows QA player, Builds/Traversal/Route.exe. Run that player locally for the automated route. It uses its own save path, captures game views to Docs/QA, and records silent frames to Scratch/Frames. Use the argument -logFile with the full path to Scratch/Film.log. Once the PASS line appears and the player exits, run Tools/Build/Recording.py with Python 3 to mux the clip. This capture run fixes the simulation rate and must not be used for profiling.

Hosted ORI and the browser preview are deferred. Hints use three authored steps per room. No service configuration or keys are needed. No public distribution has been made.

## Evidence
[Progress and known gaps](Docs/Progress.md) · [Environment](Docs/EnvironmentReport.md) · [Design](Docs/Reference/Timefold-Game-Blueprint.md) · [Assets](Licenses/AssetRegister.csv) · [Budgets](Docs/PerformanceBudgets.md) · [QA](Docs/QA)

