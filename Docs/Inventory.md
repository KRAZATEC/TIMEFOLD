# Production inventory

The supplied plans are unchanged. These are review locations for the current implementation. A location may contain only a provisional element of a requested set. No quantity target, production acceptance or device test is inferred. See Progress.md for gate status.

## Assets

| ID | Requested set | Review location under Game/Assets/_Timefold |
|---|---|---|
| ENV-001 | Structural wall and column kit | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-002 | Floors ramps stairs and thresholds | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-003 | Door frame and window kit | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-004 | Railings grilles and safety barriers | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-005 | Pipes cables vents and conduits | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-006 | Station signage and wayfinding | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-007 | Damage rust dust and water-mark decals | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-008 | Ruined-era debris kit | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-009 | Plants moss and hanging vine kit | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| ENV-010 | Glass inspection surfaces and broken panels | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R01-001 | Archive shutter and latch assembly | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R01-002 | Archive reception desk terminal and records | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R01-003 | Time-device discovery dock | Excluded from this route. See QA/v100/Production.md |
| R02-001 | Maintenance lift and present bridge | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R02-002 | Lift brake lever and indicator | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R02-003 | Lift motor counterweight and cable assembly | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R03-001 | Botanical irrigation routing apparatus | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R03-002 | Authored mature root bridge | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R03-003 | Botanical benches seed trays and specimen cases | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R04-001 | Chronal core central assembly | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R04-002 | Power cooling and phase calibration controls | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| R04-003 | Ending reveal and exit assembly | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| PROP-001 | Safe time-anchor landmark | Editor/Rooms.cs, Dressing.cs and Finish.cs |
| CHAR-001 | Player explorer body outfit and backpack | Editor/Forms.cs, Finish.cs and Prefabs |
| CHAR-002 | Player humanoid skeleton and interaction sockets | Editor/Forms.cs, Finish.cs and Prefabs |
| CHAR-003 | Caretaker companion drone | Editor/Forms.cs, Finish.cs and Prefabs |
| CHAR-004 | Drone antenna lens and hover rig | Editor/Forms.cs, Finish.cs and Prefabs |
| CHAR-005 | Player time device | Editor/Forms.cs, Finish.cs and Prefabs |
| ANIM-P01 | Player idle | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-P02 | Player locomotion | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-P03 | Player start and stop | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-P04 | Player planted turns | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-P05 | Player mechanism interactions | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-P06 | Player time-device action | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-P07 | Player object handling | Excluded from this route. See QA/v100/Production.md |
| ANIM-P08 | Player short traversal | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-P09 | Player story reactions | Animations/Resources and Editor/MotionLibrary.cs |
| ANIM-D01 | Companion drone expression and movement set | Runtime/Bootstrap/Session.cs and UnityAdapters/DroneMotion.cs |
| ANIM-M01 | Archive shutter and latch motion | Runtime/UnityAdapters/StationRoom.cs |
| ANIM-M02 | Maintenance lift brake and machinery motion | Runtime/UnityAdapters/StationRoom.cs |
| ANIM-M03 | Irrigation valves pump and indicators | Runtime/UnityAdapters/StationRoom.cs |
| ANIM-M04 | Mature root bridge reveal and ambient sway | Runtime/UnityAdapters/StationRoom.cs |
| ANIM-M05 | Chronal core rings and calibration sequence | Runtime/UnityAdapters/StationRoom.cs |
| ANIM-M06 | Doors fans hanging cables and display loops | Runtime/UnityAdapters/StationRoom.cs |
| VFX-001 | Portable time-wave transition | Runtime/UnityAdapters/Airborne.cs and StationRoom.cs |
| VFX-002 | Era arrival and settling detail | Runtime/UnityAdapters/Airborne.cs and StationRoom.cs |
| VFX-003 | Selection ready unavailable and completion feedback | Runtime/UnityAdapters/Airborne.cs and StationRoom.cs |
| VFX-004 | Electrical sparks mechanical dust and power pulses | Runtime/UnityAdapters/Airborne.cs and StationRoom.cs |
| VFX-005 | Water flow and steam presentation | Runtime/UnityAdapters/Airborne.cs and StationRoom.cs |
| VFX-006 | Dust motes leaf drift and environmental wisps | Runtime/UnityAdapters/Airborne.cs and StationRoom.cs |
| SHD-001 | Shared PBR and trim-sheet material family | Art/Materials, Editor/Finish.cs and Shaders |
| SHD-002 | Time-wave sweep and device emission shader | Art/Materials, Editor/Finish.cs and Shaders |
| SHD-003 | Readable interaction highlight shader | Art/Materials, Editor/Finish.cs and Shaders |
| SHD-004 | Vegetation and simplified glass shaders | Art/Materials, Editor/Finish.cs and Shaders |
| UI-001 | Input action objective era and settings icons | Runtime/Presentation/Overlay.cs |
| UI-002 | Gameplay HUD and touch controls | Runtime/Presentation/Overlay.cs |
| UI-003 | Journal inspection and hint panels | Runtime/Presentation/Overlay.cs |
| UI-004 | Focus panels objective journal loading and save motions | Runtime/Presentation/Overlay.cs |
| UI-005 | Typography contrast captions and input-prompt styles | Runtime/Presentation/Overlay.cs |
| LGT-001 | Room-era lighting profiles | Lighting, Editor/Lighting.cs and StationRoom.cs |
| LGT-002 | Room-era static bake bundles | Lighting, Editor/Lighting.cs and StationRoom.cs |
| LGT-003 | Room-era reflection and probe configuration | Lighting, Editor/Lighting.cs and StationRoom.cs |
| AUD-001 | Exploration discovery and finale music stems | Runtime/Presentation/Soundscape.cs and Audio/Resources/Aster.mixer |
| AUD-002 | Room-era ambient beds | Runtime/Presentation/Soundscape.cs and Audio/Resources/Aster.mixer |
| AUD-003 | Footsteps on metal stone vegetation and shallow water | Runtime/Presentation/Soundscape.cs and Audio/Resources/Aster.mixer |
| AUD-004 | Shutter lift irrigation and core mechanism sounds | Runtime/Presentation/Soundscape.cs and Audio/Resources/Aster.mixer |
| AUD-005 | Player gear cloth handling and traversal sounds | Runtime/Presentation/Soundscape.cs and Audio/Resources/Aster.mixer |
| AUD-006 | Focus accept reject journal objective and save cues | Runtime/Presentation/Soundscape.cs and Audio/Resources/Aster.mixer |
| AUD-007 | Time device anticipation commit reveal and rejection | Runtime/Presentation/Soundscape.cs and Audio/Resources/Aster.mixer |
| DIA-001 | Authored caretaker dialogue and hint cue pack | Runtime/Bootstrap/Menus.cs and Session.cs |
| HAP-001 | Interaction mechanism and time-device haptic patterns | Runtime/Bootstrap/Session.cs |
| BRAND-001 | Title mark splash and loading illustrations | Runtime/Presentation/Overlay.cs |

## Work packages

| ID | Requested work | Review location or remaining gate |
|---|---|---|
| G01 | Approve slice scope, release targets, devices, and planning assumptions | EnvironmentReport and QA |
| G01.1 | Prove native builds and lock the Unity/package compatibility matrix | EnvironmentReport and QA |
| G02 | Build the four-room graybox and paired era anchors | EnvironmentReport and QA |
| G02.1 | Author collision layers, target-era query proxies, and safe traversal volumes | EnvironmentReport and QA |
| G03 | Implement device-independent input actions and base bindings | Controls, Explorer and InteractionCoordinator |
| G03.1 | Validate touch layout, controller hot-plug, and input switching | Controls, Explorer and InteractionCoordinator |
| G04 | Implement collision-aware character locomotion and base camera | Controls, Explorer and InteractionCoordinator |
| G04.1 | Tune camera comfort, occlusion handling, and authored traversal entry | Controls, Explorer and InteractionCoordinator |
| G05 | Implement focus, action prompts, approach alignment, and interaction commands | Controls, Explorer and InteractionCoordinator |
| G06 | Implement canonical puzzle facts and directed causal evaluation | Station, Menus and EditMode |
| G06.1 | Validate stable IDs, definitions, schemas, and content references | Station, Menus and EditMode |
| G05.1 | Define interaction commit, cancellation, and movement-ownership rules | Controls, Explorer and InteractionCoordinator |
| G07.1 | Implement shift preflight, transaction snapshots, and full rollback | Shift and PlayMode |
| G14.1 | Build asset import and prefab validation rules | ArtAndMotionBible, Content.json and Craft |
| G14.2 | Build and prove era lighting-snapshot, lightmap and probe-bake exporter | ArtAndMotionBible, Content.json and Craft |
| G07.2 | Coordinate shift loading, commit timing, input locks, and cancellation | Shift and PlayMode |
| G07 | Accept the integrated safe-anchor era transition | Shift and PlayMode |
| G08 | Implement R01/P01 Service Shutter from entry to saved completion | Session and v100/Route.txt |
| G09 | Implement checkpoints, room-entry snapshots, continue and unsolved-puzzle reset | Checkpoints and EditMode |
| G09.1 | Test atomic saves, schema migration, corrupt-file recovery and app lifecycle | Checkpoints and EditMode |
| G10 | Implement R02/P02 Parked Lift and brake puzzle | Session and v100/Route.txt |
| G10.1 | Validate lift motion, docking, player contact and recovery cases | Session and v100/Route.txt |
| G11 | Implement R03/P03 irrigation and authored living-bridge puzzle | Session and v100/Route.txt |
| G11.1 | Validate bridge growth presentation, collider handoff and safe landing | Session and v100/Route.txt |
| G12 | Implement inspection UI, journal navigation and clue definitions | Station, Menus and EditMode |
| G12.1 | Auto-record essential calibration clues and validate knowledge progression | Station, Menus and EditMode |
| G12.2 | Ship deterministic ORI reactions and the three-level authored hint ladder | Station, Menus and EditMode |
| G13 | Implement R04/P04 calibration, complete ending and replay flow | Session and v100/Route.txt |
| G14.3 | Define graphics tiers and establish the benchmark-room profiler capture | ArtAndMotionBible, Content.json and Craft |
| G15 | Integrate player rig, locomotion blend tree and action animation states | MotionLibrary and Explorer |
| G15.1 | Align root-motion interactions, hand IK and bounded foot placement | MotionLibrary and Explorer |
| G17 | Produce state-driven shift, puzzle and environmental effects | ArtAndMotionBible, Content.json and Craft |
| G18 | Implement room ambience, footsteps, mechanism layers and feedback cues | Soundscape |
| G18.1 | Blend era audio, animation events and optional haptics | Soundscape |
| G14 | Approve one complete room as the cross-platform quality benchmark | ArtAndMotionBible, Content.json and Craft |
| G16 | Finish and integrate all four environments and hero mechanisms | ArtAndMotionBible, Content.json and Craft |
| G19 | Implement menus, settings, subtitles, safe areas and accessibility controls | Overlay and Menus |
| G19.1 | Polish UI motion, action feedback and reduced-motion presentation | Overlay and Menus |
| G20 | Integrate the bounded companion service and model adapter | Optional and deferred |
| G20.1 | Validate portable deadlines, stale replies, cancellation and authored fallback | Optional and deferred |
| G21 | Create clean-build automation, platform configuration and artifact manifest | Tools/Build and Release/Platforms |
| G21.1 | Rehearse iOS and macOS builds, signing and device installation | Tools/Build and Release/Platforms |
| G21.2 | Rehearse Windows and Android packaging and clean-device installation | Tools/Build and Release/Platforms |
| G21.3 | Run the reduced-tier browser compatibility and delivery spike | Optional and deferred |
| G22.1 | Measure device thermals, resident memory and repeated lifecycle behavior | PerformanceBudgets, qualification open |
| G22 | Close graphics, physics, loading and frame-pacing budget failures | PerformanceBudgets, qualification open |
| G23 | Run unfamiliar-player puzzle and control sessions | External playtest needed |
| G23.1 | Verify final touch readability, input alternatives and accessible puzzle cues | External playtest needed |
| G24 | Complete progression, save, physics, lifecycle and polish regression | QA and README, release gate open |
| G25 | Approve release candidates, asset records, documentation and source handoff | QA and README, release gate open |
