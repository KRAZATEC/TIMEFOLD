<a href="https://github.com/KRAZATEC/TIMEFOLD/releases/tag/v1.1"><img src="Docs/Media/timefold.svg" alt="TIMEFOLD v1.1 · One station. Two eras. Twenty years apart." width="100%"></a>

<p align="center">
  <a href="https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Windows-x64.zip"><strong>Play on Windows</strong></a> &nbsp; · &nbsp;
  <a href="https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD.apk"><strong>Android test APK</strong></a> &nbsp; · &nbsp;
  <a href="https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Trailer.mp4">Trailer</a> &nbsp; · &nbsp;
  <a href="https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Field-Guide.html">Interactive field guide</a> &nbsp; · &nbsp;
  <a href="https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Source.zip">Source ZIP</a>
</p>

You’re Mira Sen. The shutter at Aster Research Station has been stuck for twenty years. Your companion ORI remembers the day it worked. Stand in the cyan rings, fold time, and find out what a single change in the past can do.

**New in v1.1** &nbsp; Jump with <kbd>Space</kbd> and move the mouse freely to look all the way around Mira. Press <kbd>Esc</kbd> to pause and release the pointer.

<p align="center">
  <a href="https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Field-Guide.html"><img src="Docs/Media/orbit.gif" width="850" alt="Captured gameplay showing a full camera orbit and a jump in the Archive Lobby"></a><br>
  <sub>Click the capture to download the field guide. Open the HTML file locally to orbit Mira, scrub the jump and compare eras with a slider.</sub>
</p>

<p align="center">
  <a href="#play">Play</a> &nbsp; / &nbsp; <a href="#controls">Controls</a> &nbsp; / &nbsp; <a href="#station-map">Station map</a> &nbsp; / &nbsp; <a href="#saves">Saves</a> &nbsp; / &nbsp; <a href="#build">Build</a> &nbsp; / &nbsp; <a href="#verification">Verification</a>
</p>

## Play

| Platform | Get started |
|---|---|
| [Windows x64](https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Windows-x64.zip) | Extract the complete folder. Launch **TIMEFOLD.exe** beside **TIMEFOLD_Data** and choose **New game**. |
| [Android ARM64](https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD.apk) | Private development APK for authorized test devices. Install using the Android installer or `adb install -r TIMEFOLD.apk`. Physical-device testing remains open. |
| [Offline field guide](https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Field-Guide.html) | A standalone visual companion using genuine game frames. Open it in a browser and drag the view or use the arrow keys on the slider. |

The game is single-player and runs offline. The controls are designed so you can solve every puzzle without jumping.

<details>
<summary><strong>First minute at Aster</strong> · Open for a spoiler-free introduction</summary>

1. Walk toward the illuminated rings. Move the mouse to inspect the station. Hold <kbd>R</kbd> if you lose your bearings.
2. Step onto the rings and fold time. Watch the machinery, signs and lighting change.
3. Approach a control to see its current action. Once you change something, revisit the same spot twenty years later.
4. Open the journal to check recovered records. Ask ORI for a hint if you get stuck.

</details>

## Controls

<details open>
<summary><strong>Keyboard and mouse</strong> · Jump, orbit and interact</summary>

| Action | Input |
|---|---|
| Move / run | <kbd>W</kbd> <kbd>A</kbd> <kbd>S</kbd> <kbd>D</kbd> / hold <kbd>Shift</kbd> |
| Jump | <kbd>Space</kbd> while grounded |
| Look around | Move the mouse in any direction. Horizontal rotation is continuous. |
| Recenter camera | Hold <kbd>R</kbd> |
| Use a control / skip the ending | <kbd>E</kbd> |
| Fold time at an anchor | <kbd>Q</kbd> |
| Journal / ORI hint | <kbd>J</kbd> / <kbd>H</kbd> |
| Pause and release the pointer | <kbd>Esc</kbd> |

</details>

<details>
<summary><strong>Gamepad</strong> · Stick and face-button layout</summary>

Use the left stick to walk and tilt it fully to run. Use the right stick to orbit and press it to recenter. The east button (B on Xbox) jumps. South operates, the right shoulder folds time, north opens the journal and west asks ORI. Menu pauses.

</details>

<details>
<summary><strong>Touch</strong> · Includes left-handed play</summary>

Drag low on the movement side to walk. Push farther to run. Drag higher on the opposite side to orbit. Use the **Jump**, **Use** and **Shift** buttons. Pause, Log and Hint are along the top. Settings can mirror the controls.

</details>

<details>
<summary><strong>Camera and accessibility</strong> · Adjust the feel</summary>

Settings include look speed, vertical inversion, larger text, reduced motion, left-handed touch, captions, separate volume controls and quality presets. **Controls → Swap Use and Shift** exchanges the two actions for keyboard and gamepad. While jumping you can steer. Land before operating a mechanism or folding time.

</details>

## Station map

Click a room to jump to its records. Each hint is folded away so you can choose how much to reveal.

| [01 · Archive Lobby](#archive-lobby) | [02 · Maintenance Gallery](#maintenance-gallery) |
|:---:|:---:|
| [![Archive Lobby](Docs/QA/v110/01-Archive.png)](#archive-lobby) | [![Maintenance Gallery](Docs/QA/v110/04-Gallery.png)](#maintenance-gallery) |
| [**03 · Botanical Lab**](#botanical-lab) | [**04 · Chronal Core**](#chronal-core) |
| [![Botanical Lab](Docs/QA/v110/06-Trellis.png)](#botanical-lab) | [![Chronal Core](Docs/QA/v110/08-Core.png)](#chronal-core) |

### Archive Lobby

The archive entrance is sealed. What kept it open in the past?

<details><summary>Ask ORI for a hint</summary>

Read the log beside the anchor. When the motor failed, the manual latch was still working.

<details><summary>Reveal the solution</summary>

Fold into the earlier station. Pull the lever on the left, return to the rings and shift back. The journal records **Power II**.

[View the open shutter](Docs/QA/v110/03-Shutter.png) · [Next room](#maintenance-gallery)

</details>
</details>

### Maintenance Gallery

A carrier can span the missing deck. Its position matters as much as its brake.

<details><summary>Ask ORI for a hint</summary>

Which destination lines up with the far gate? Check the dock names in the operating station.

<details><summary>Reveal the solution</summary>

Release the brake if needed. Select **SERVICE**, then lock the brake. Return to the later station and cross the carrier. The journal records **Phase I**.

[View the crossing](Docs/QA/v110/05-Carrier.png) · [Next room](#botanical-lab)

</details>
</details>

### Botanical Lab

What could grow strong enough to carry Mira over the next gap?

<details><summary>Ask ORI for a hint</summary>

Follow the irrigation pipe. Giving a plant water and choosing where the water goes are separate operations.

<details><summary>Reveal the solution</summary>

In the earlier lab, route the water to **TRELLIS** and open the flow valve. Shift back and walk across the mature roots. The journal records **Coolant III**.

[View the roots](Docs/QA/v110/07-Roots.png) · [Next room](#chronal-core)

</details>
</details>

### Chronal Core

The instruments survived. Did their instructions?

<details><summary>Ask ORI for a hint</summary>

Read the panel in the earlier station. Compare the names on the controls with the three journal records.

<details><summary>Reveal the final calibration and ending links</summary>

Return to the later Core. Set **Power II**, **Coolant III** and **Phase I**, then press **SYNC**. Walk through the gate. **Replay calibration** restores the checkpoint before stabilization.

[Journal](Docs/QA/v110/09-Journal.png) · [Coast](Docs/QA/v110/11b-Horizon.png) · [Complete walkthrough](https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Walkthrough.avi)

</details>
</details>

[↑ Station map](#station-map) &nbsp; · &nbsp; [All 15 screenshots](https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Screenshots.zip)

## Saves

**Continue** restores the local checkpoint. New game requests confirmation before replacing progress. Pause lets you restart an unsolved room.

<details><summary>Save files, backup recovery and upgrades</summary>

Windows uses `%USERPROFILE%/AppData/LocalLow/Aster Works/TIMEFOLD/Aster1`. The main slot is `run.json`, with a rotating backup and a separate `pre-final.json` for replay. Continue can offer backup recovery if the primary is damaged. A failed write leaves progress in memory. Settings use PlayerPrefs. The QA build uses a disposable folder.

v1.1 keeps the v1.0 save format and application identifier. Back up saves before changing installations. A different Android signing key can prevent an update. Removing the old installation can also remove local progress.

</details>

## Build

The project uses **Unity 6000.2.6f1** and URP. The [source archive](https://github.com/KRAZATEC/TIMEFOLD/releases/download/v1.1/TIMEFOLD-Source.zip) includes the editable Blender kit. Git clones need Git LFS.

```sh
git lfs install
git clone https://github.com/KRAZATEC/TIMEFOLD.git
cd TIMEFOLD
git lfs pull
```

In Unity Hub open **Game**, load `Assets/_Timefold/Scenes/Boot.unity`, then press Play.

<details><summary>Test and rebuild the players</summary>

Use PowerShell from the repository root with Unity closed. The build script looks for the pinned Editor in its standard Windows Hub location. Android requires matching Android Build Support, OpenJDK, SDK and NDK.

```powershell
./Tools/Build/Unity.ps1 PlayMode
./Tools/Build/Unity.ps1 EditMode
./Tools/Build/Validate.ps1
./Tools/Build/Unity.ps1 Windows
./Tools/Build/Verify.ps1 Windows
./Tools/Build/Unity.ps1 Android
./Tools/Build/Verify.ps1 Android
```

Outputs go under `Builds/1.1.0`. Verification reports go under `Docs/QA/v110`. The Android output is for development testing.

</details>

<details><summary>Recreate the walkthrough, trailer and interactive guide</summary>

The separate QA executable simulates input and uses its own saves. On Windows, install Python 3 and use the following commands.

```powershell
./Tools/Build/Unity.ps1 Traverse
./Tools/Build/Route.ps1 -Python python
python Tools/Build/FieldGuide.py
python -m pip install numpy
python -m pip install --target ./Scratch/TrailerTool imageio-ffmpeg==0.6.0
python Tools/Build/Trailer.py
python Tools/Build/OrbitPreview.py
```

The trailer has an original stereo score. The walkthrough preserves the uninterrupted silent game capture. To package the release in a Git checkout, run `./Tools/Build/Package.ps1 -Windows -Screenshots -Source` after staging all source files. The script creates new ZIP files. Preserve old outputs before running it again. Use `./Tools/Build/Handoff.ps1` to verify and assemble a clean distribution.

</details>

<details><summary>Change the art, add puzzles or extend ORI</summary>

- [Architecture and extension guide](Docs/Architecture.md) covers progression, rooms, collision layers, saves and lighting.
- [Asset register](Licenses/AssetRegister.csv) lists origins, bindings and verification status. The [Blender generator](SourceAssets/Environment/Aster.py) exports the kit used by Unity.
- The [scene builders](Game/Assets/_Timefold/Editor) rebuild the seven scenes and prefabs through `./Tools/Build/Unity.ps1 Bake`. Commit changes first because Bake replaces generated scene contents.
- ORI’s hints are authored locally in [Menus.cs](Game/Assets/_Timefold/Runtime/Bootstrap/Menus.cs). No account, network, API key or hosted service is required to play.

</details>

## Verification

[Release notes](Docs/Release/v1.1.md) · [Play Mode results](Docs/QA/PlayMode.xml) · [Edit Mode results](Docs/QA/EditMode.xml) · [Gameplay log](Docs/QA/v110/Route.txt) · [Build record](Docs/QA/v110/Builds.md) · [Performance history](Docs/PerformanceBudgets.md)

The Windows QA route exercises jumping, a full mouse orbit, both eras, the checkpoint, the ending and replay. The standard Windows player has a separate startup check. Physical Android and controller qualification remain open. The performance report documents the v1.0 course and its hardware limits.

<p align="center"><a href="https://github.com/KRAZATEC/TIMEFOLD/releases/tag/v1.1"><strong>v1.1 release</strong></a> &nbsp; · &nbsp; <a href="https://github.com/KRAZATEC/TIMEFOLD/releases/tag/v1.0">Original v1.0</a> &nbsp; · &nbsp; <a href="https://github.com/KRAZATEC/TIMEFOLD/issues">Report a bug</a> &nbsp; · &nbsp; <a href="#play">Back to play ↑</a></p>
