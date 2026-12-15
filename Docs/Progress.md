# TIMEFOLD · local playtest
Private first playable. The four-room game has a validated Windows progression path. It has not cleared production art, accessibility or device qualification. This record uses the supplied scope in Reference/Timefold-Codex-Master-Prompt.md. Keep the original planning CSVs unchanged.

| Phase | Evidence | Remaining acceptance |
|---|---|---|
| 0 · PLAY-TESTED | [Audit](EnvironmentReport.md), [probe](QA/Probe.xml), native probe startup | No live interactive editor control claimed |
| 1 · BUILT on Windows | Seven generated scenes, six runtime assemblies, package lock, [build record](QA/WindowsBuild.md) | Native device and Apple gates |
| 2 · PLAY-TESTED | [Earlier](QA/02-Earlier.png), [later](QA/01-Archive.png) | Lightmapping, profiling and reference approval |
| 3 · PLAY-TESTED with simulated keys | CharacterController, orbit and camera obstruction, action maps, articulated explorer | Physical controller, touch, slopes, occlusion and 30/60 fps manual review |
| 4 · PLAY-TESTED | [Rules and persistence tests](QA/EditMode.xml), durable facts, auto-journal, checked writes and backup | Exhaustive storage fixtures, cross-version migrations, suspension and forced shutdown |
| 5 · PLAY-TESTED | [Blocked preflight, interrupted postflight and paired shift](QA/PlayMode.xml) | Full physics and lighting snapshot stress matrix |
| 6 · PLAY-TESTED | Archive latch and later crossing in [traversal](QA/WindowsTraversal.txt) | Unfamiliar-player evaluation and mobile input |
| 7 · PLAY-TESTED | End-to-end synthetic keyboard route through all four rooms, coast ending and restored calibration | Human timing and alternative path tests |
| 8 · AUTHORED and compiled | Blender kit, generated prefabs, animator, 21 clips, [register](../Licenses/AssetRegister.csv) | Finish rig, planted feet, hand reach, traversal, story animation, dressing, UV2 and LOD pass. Below the 28–36 shipping target |
| 9 · AUTHORED and compiled | Real-time key, fill and ambient light, moving machinery, shadow, anchor effects and foliage | No authored lightmap bundles or paired reflection probes. Complete environment lighting and VFX |
| 10 · PLAY-TESTED in part | Menus, settings, scripted sound, captions, three hints per puzzle, final replay | Synthesized mix is provisional. Mixer routing, more Foley, remapping, localization and physical readability tests remain |
| 11 · BLOCKED for qualification | [Performance targets](PerformanceBudgets.md) | No Android test device, Apple host, thermal run or visible ten-minute benchmark |
| 12 · PLAY-TESTED in part | NUnit XML and [source validation](QA/Content.json) | Fresh machine, deliberate input/lifecycle stress, user study and accessibility combinations |
| 13 · BUILT for local Windows testing | [README](../README.md) and [platform steps](Release/Platforms.md) | No signed release candidate or publication |
| 14–15 · deferred | All hints work offline | Optional hosted service, web preview and expansion wait for native gates |

## Defects found while testing
- Restarting a puzzle reset the revision counter. Fixed by incrementing from the old snapshot. Regressed through WrongChoicesAndEnding.
- The first traversal stopped between the two inner core panels. The original gap was 0.51 m. Widened the passage to 1.16 m, added a generator assertion and completed the route including replay.
- Hidden-window screen grabs were black. Replaced them with actual camera render targets. The QA camera uses a screen-space camera canvas for capture. The regular build keeps the overlay canvas.
- Shortcuts lost contrast against the sky. Added a dark backing and adjusted instrument colors and character fill.

## Next gates
Check the build record for current Android packaging status. Prioritize touch, gamepad and interruption tests on real hardware, then review movement/contact quality and both lighting states against the art bible. Do not count the hidden QA run as a GPU benchmark or the synthetic route as a first-player time.


## Final local build check · 15 December 2026
- Windows x64 BUILT. The separate native QA route finished again with the revised motion and lighting. See [recording log](QA/Recording.txt), camera captures 00 through 12 and Builds/TIMEFOLD-Walkthrough.avi. The first successful normal build launched locally. See [the build notes](QA/WindowsBuild.md).
- Android ARM64 BUILT. [Package inspection](QA/AndroidPackage.txt) passed signature and alignment checks with metadata warnings. No connected phone. Installation and play remain unverified.
- Edit Mode 5/5 and Play Mode 2/2 passed. Content audit found no issues in its implemented checks across 118 unique GUIDs, six runtime assemblies, 21 authored clips and four room scenes. These checks do not certify the complete asset targets.
- [Inventory](Inventory.md) maps all 72 asset sets and 50 tasks to review locations or remaining work. Source and playback archives are in Builds. See Builds/Manifest.json for local artifact hashes.
- Both native builds are private playtests. No public release. Unity Hub may show Android as the current target after packaging. Select Windows for desktop development.
