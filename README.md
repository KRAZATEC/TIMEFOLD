# TIMEFOLD v1.0
An offline third-person puzzle adventure set in Aster Research Station. Mira and ORI visit the same four rooms twenty years apart. Progress is local. There is no account, timer, combat, or server requirement.

## Private release · 15 December 2026

| Output | Status |
|---|---|
| Builds/1.0.0/TIMEFOLD-Windows-x64.zip | Playable local Windows build. A dedicated QA build completed the game and replay. |
| Builds/1.0.0/Android/TIMEFOLD.apk | ARM64 development APK. Signature and alignment checked, device execution pending. |
| Builds/1.0.0/TIMEFOLD-Trailer.mp4 | Gameplay trailer, 720p with an original stereo score. |
| Builds/1.0.0/TIMEFOLD-Screenshots.zip | Fourteen full-resolution camera captures, including puzzle spoilers. |
| Builds/1.0.0/TIMEFOLD-Walkthrough.avi | Silent recorded walkthrough. Contains all puzzle solutions. |
| Builds/1.0.0/TIMEFOLD-Source.zip | Project, editable assets, scripts and QA records. No caches or build outputs. |
| Builds/1.0.0/Manifest.json | Sizes and SHA-256 hashes of local artifacts. |

The consolidated private handoff is under Builds/TIMEFOLD-v1.0-Private. The source archive contains the project and documentation. The other downloads are separate. See [progress](Docs/Progress.md) and [inventory](Docs/Inventory.md) for remaining production gates.

## Play on Windows
Extract the complete **Builds/1.0.0/TIMEFOLD-Windows-x64.zip** into a folder. Open **TIMEFOLD.exe** beside TIMEFOLD_Data. In this workspace the unpacked executable is at Builds/1.0.0/Windows/TIMEFOLD.exe. Choose New game and walk toward the illuminated floor rings. Use the round stations, and return to your own time before crossing an opened route.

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

Controls lets you swap Use and Shift on keyboard and gamepad. The field guide and action prompts adapt. The listed bindings are defaults. Simulated input checks do not establish physical device usability. Settings include sensitivity, inversion, caption and type options, reduced motion, audio, handedness, and quality. A full solution with spoilers is in [the test route](Docs/QA/Route.md).

## Play on Android
The private APK requires an ARM64 Android device. Keep a copy of existing game data before switching installations. Transfer the APK to a trusted test device and open it through the system installer, or use `adb install -r Builds/1.0.0/Android/TIMEFOLD.apk` from an authorized development machine. An existing installation signed with a different key may prevent an update. Avoid removing it if you need to retain local saves. Installation, device performance and thermal behavior are unverified.

## Saves
The standard Windows player uses %USERPROFILE%/AppData/LocalLow/Aster Works/TIMEFOLD/Aster1. Checkpoints use run.json with a rotating backup and a separate pre-final.json for replay. New game asks before replacing progress. Pause can reset the current unsolved room. Continue offers backup recovery if the primary is damaged. A failure notice means progress in memory may be lost on exit. Version 0.2 reads the previous save format. The next successful write upgrades the envelope and retains the prior checkpoint as backup. Older builds will reject the upgraded file. Settings are in PlayerPrefs. The QA player uses a disposable path.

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

Windows writes Builds/1.0.0/Windows/TIMEFOLD.exe and companion files. Android needs matching Build Support, OpenJDK, SDK, NDK and access to Gradle dependencies. It targets a private ARM64 development APK. The two tasks change the active build target. See [platform notes](Docs/Release/Platforms.md) for qualification requirements.

**Regeneration is optional.** The seven scenes and prefabs are already in source control. Commit edits before running the following. Bake replaces generated scene content and assigns the build scene list. For the original geometry, run Blender in background with SourceAssets/Environment/Aster.py to regenerate Kit.json and Aster.blend first. Unity consumes the exported kit. See [architecture and extension notes](Docs/Architecture.md) before adding a puzzle or room.

```powershell
./Tools/Build/Unity.ps1 Bake
./Tools/Build/Unity.ps1 Traverse
```

Traverse creates a separate synthetic-input Windows QA player, Builds/1.0.0/Traversal/Route.exe. Run that player locally for the automated route. It uses its own save path, captures game views to Docs/QA/v100, and records silent frames to Scratch/Frames100. Use the argument -logFile with the full path to Scratch/Film100.log. Once the PASS line appears and the player exits, run Tools/Build/Recording.py with Python 3 to mux the clip. This capture run fixes the simulation rate. Use Tools/Build/Route.ps1 -Course to sample wall time for the repeated QA course without readbacks. See the scope of this measurement in Docs/PerformanceBudgets.md.

After installing Python 3, the following commands capture a fresh run and make the trailer. The encoder needs FFmpeg with libx264 and drawtext on PATH, or imageio-ffmpeg in the specified temporary directory. The original soundtrack is generated from the score in Trailer.py. The trailer contains puzzle spoilers.

```powershell
./Tools/Build/Route.ps1 -Python python
python -m pip install numpy
python -m pip install --target ./Scratch/TrailerTool imageio-ffmpeg==0.6.0
python Tools/Build/Trailer.py
./Tools/Build/Verify.ps1 Windows
./Tools/Build/Verify.ps1 Android
```

Use Tools/Build/Package.ps1 -Windows -Screenshots -Source after a successful build and Git staging. It creates private archives in the version directory and writes Manifest.json. Move existing archives to your own backup directory before repackaging. Run without switches to refresh sizes and hashes only. Once all six artifacts exist, Tools/Build/Handoff.ps1 assembles a new private distribution folder, verifies digests and reads each ZIP entry.

Hosted ORI and the browser preview are deferred. Hints use three authored steps per room. No service configuration or keys are needed. No public distribution has been made.

## Future work
The local version tag is `v1.0`. Start future changes on a new branch and keep the release tag intact. The source ZIP includes Unity scenes, prefabs, generated lighting and editable C# authoring tools, the Blender source, export script, kit data and animation curves. The ZIP excludes intermediate Library data, raw frames, compiled games and signing credentials. The runtime remains offline.

## Measured performance
In the Windows QA player on Intel UHD at 1280 × 720, nine laps completed in 644.9 seconds. Median frame time was 19.44 ms and P95 was 27.16 ms. The 16.7 ms desktop target was missed. Phone performance has not been measured.

## Evidence
[Progress and known gaps](Docs/Progress.md) · [Environment](Docs/EnvironmentReport.md) · [Design](Docs/Reference/Timefold-Game-Blueprint.md) · [Assets](Licenses/AssetRegister.csv) · [Budgets](Docs/PerformanceBudgets.md) · [QA](Docs/QA)
