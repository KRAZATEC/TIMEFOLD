# TIMEFOLD v1.1 · 15 December 2026

Mira can jump and steer in the air. The desktop camera follows the mouse continuously during play. Holding R recenters the view and Esc returns the pointer. Touch and gamepad layouts have a jump action. The save schema and v1.0 release remain unchanged.

See [what changed](Release/v1.1.md), [the verification record](QA/v110/Builds.md) and [the interactive README](../README.md). The field guide, preview, trailer, screenshots and full gameplay capture come from the new Windows QA run.

# TIMEFOLD v1.0 · 15 December 2026

The frozen release is private. See [the release notes](Release/v1.0.md) for launch instructions, deliverables and evidence. Earlier checkpoints and their measurements are historical.

## Production pass
| Area | Outcome |
|---|---|
| Art, lighting and shadows | Four room-specific sets, animated coastal sky and water, operating and reclaimed materials, glazing, dynamic key and fill, eight diffuse atlases, eight cubemaps and a 15-sample moving ambient field per wing. |
| Character, animation and camera | Mira's controller binds 31 clips, procedural foot and hand contact, turning and traversal. The camera retracts immediately, eases out after obstacles and resets pitch. ORI adjusts its offset to keep controls readable. |
| Physics and interactions | Arrival support, capsule clearance and line of sight are verified. Interrupted shifts restore the original shell, lighting and player position. The entire route uses ordinary movement to reach every required control. |
| Sound and presentation | Six mixer groups, surface and gear sounds, mechanical cues, blended era ambience and music. The final coast shot removes the old objective. The navigation panel, journal, help, settings and recovery flow support offline play. |
| Saves | Schema 2 protects both payload and format IDs. Prior saves upgrade on a successful write. The backup and pre-final slots provide recovery and replay. |
| Performance | The build combines static sections within each wing. Foliage has detail levels. Mobile and lower-memory configurations limit shadow resolution. Scene transitions discard embedded visual meshes and collect unused assets. See [measured timings](PerformanceBudgets.md). |
| Automated testing | [Seven Edit Mode tests](QA/EditMode.xml) and [three Play Mode tests](QA/PlayMode.xml) passed. Content checks found [no issues in their implemented rules](QA/Content.json). |
| Gameplay | [The Windows QA player](QA/v100/Route.txt) completed both eras of all four rooms, returned to title after the first puzzle, continued from disk, opened the journal, reached the coast and replayed calibration. |
| Distribution | [Windows startup](QA/v100/Windows.txt), [Android inspection](QA/v100/Android.txt), [screenshots](QA/v100), the walkthrough and trailer are separate pieces of evidence. |

## Corrections and release limits
The first native pass exposed stale local reflections during an unload and a background-input issue in the QA player. The move to one active custom cube and the QA-only focus policy corrected them. Earlier reviews showed ORI obscuring a calibration label and the completed objective persisting over the coast. Both were adjusted and checked in the revised recordings. The initial course revealed growing memory from embedded room assets. The final course records the regression check.

The release uses a rigid articulated suit and procedural reach. The route starts with the time device equipped. It has no separate discovery dock or carried-object puzzle. ORI uses authored text and tones. The optional hosted service and browser demo remain deferred. See [production review](QA/v100/Production.md), [asset register](../Licenses/AssetRegister.csv) and [inventory](Inventory.md) for boundaries. Physical phone, controller, audio and unfamiliar-player tests remain open. No Apple or public store release is claimed.

---

## Historical first playable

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
