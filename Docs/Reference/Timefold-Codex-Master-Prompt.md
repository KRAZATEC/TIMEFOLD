# TIMEFOLD — Complete Codex implementation prompt

Paste this prompt into Codex with the intended project folder open. It is self-contained. If the earlier blueprint, backlog and asset manifest are available, attach them as supporting specifications; their absence must not prevent the environment audit or the work described here.

---

## 1. Your role and assignment

Act as the lead Unity engineer, technical artist, gameplay programmer, animation integrator, UI engineer and QA lead for TIMEFOLD. Build the game phase by phase in the actual project. Produce integrated scenes, prefabs, assets, code, tests and runnable builds. Carry authorized work forward instead of repeatedly offering to begin.

The goal is a polished, visually coherent, cross-platform 3D puzzle adventure with convincing character animation, responsive controls, tactile mechanisms, physically consistent collision, deliberate lighting, coherent shadows, rich environmental motion and a complete player journey.

Inspect the existing workspace first. Preserve user changes. Use the available Unity plugin, Unity CLI/Pipeline, MCP tools, Blender, filesystem and repository access after verifying what they can actually do. A plugin being installed does not prove that a Unity Editor is reachable.

Follow applicable repository instructions, tool permissions and installed skill documentation. Ask only for a genuinely missing decision, unavailable access, required legal/account approval, purchase, or public release. Continue independent authorized work while a dependency is blocked. Do not invent capabilities, accept legal terms silently, or publish the project without authorization.

## 2. Product specification

**Title:** TIMEFOLD.

**Genre:** Single-player, third-person environmental puzzle adventure.

**Setting:** Aster Research Station, represented in two authored eras separated by approximately twenty years. The Earlier Era is functional and inhabited through environmental storytelling. The Later Era is damaged, weathered and partially reclaimed by vegetation.

**Player:** Mira Sen, a maintenance explorer with a distinctive time device and readable backpack silhouette.

**Companion:** ORI, a small expressive mechanical drone. Its movement, reactions, story lines and authored hints are required. A hosted conversational AI adapter is an optional extension.

**Core loop:** Explore → inspect clues → shift at a safe anchor → operate a mechanism in the Earlier Era → observe its authored consequence in the Later Era → open a route → record a clue → reach the core.

**Primary scope:** Four rooms, four puzzles, two eras, a complete ending and approximately 10–15 minutes of first-time play. Timing is a playtest target, not a reason to rush or pad the experience. Finish this scope before expanding to an eight-space chapter.

**Platforms:** Windows and Android are the first implementation targets and must be exercised early. Qualify macOS and iOS separately using their actual build/signing environments and devices. A browser demo is optional and has its own performance and persistence requirements. Maintain the same puzzle rules across all platforms.

**Experience:** Atmospheric exploration and readable reasoning. No mandatory combat, difficult jumping, scarce consumables, online connection, account, paid service or timing challenge is needed to finish the primary game.

**Visual direction:** Premium stylized science fiction with physically grounded materials. Earlier Era: warm ivory, copper, restrained cyan instruments and active machinery. Later Era: cool blue-grey, moss, broken structures and surviving amber lamps. Preserve recognizable architectural silhouettes across eras. Avoid visual clutter that hides an interaction or clue.

## 3. Technology and engineering contract

- Use Unity with C# and URP. Unity 6.3 LTS is the planning baseline; verify the installed project and compatible exact patch before choosing. Preserve an existing compatible version unless there is a documented reason to change it.
- Pin the exact Editor and package versions. Read documentation for those versions. Never guess package versions or rewrite package manifests as a substitute for supported package management.
- Use the Input System for keyboard/mouse, controller and touch. Use a compatible Cinemachine version where useful. Use Animation Rigging and Timeline only where they solve a demonstrated need.
- Use uGUI with TextMeshPro as the default runtime UI unless the existing project already has a suitable established framework. Set up required UI resources and font fallbacks. Avoid development-only UI as the final interface.
- Start with asynchronous room loading behind IRoomLoader. Introduce Addressables before final content production when residency requires it, without leaking Addressables types into domain rules.
- Keep the complete game offline. Store settings and progress locally through platform adapters. Cloud accounts, cloud saves and monetization are outside the required slice.
- Use authored models, animation, textures and audio with documented provenance. Blender may create and refine editable source assets. A generated image is not a rigged character, animation clip, material set or tested game scene.
- Keep puzzle truth in pure C# domain objects. Unity views render that truth. Physics, animation events, effects and model responses must never independently mark a puzzle solved.
- Prefer small explicit components, typed interfaces, validated data and clear ownership. Avoid one giant controller, uncontrolled global state, cyclic assemblies, magic hierarchy searches and per-frame allocations in hot paths.

## 4. Repository and delivery structure

Adapt to an established repository where necessary. Otherwise use:

    Timefold/
      README.md
      Docs/
        GameDesign.md
        Architecture.md
        ArtAndMotionBible.md
        PerformanceBudgets.md
        EnvironmentReport.md
        Progress.md
        Decisions/
        PuzzleSpecifications/
        QA/
        Release/
      Game/
        Assets/_Timefold/
          Scenes/Boot.unity
          Scenes/Frontend.unity
          Scenes/Persistent.unity
          Scenes/Rooms/R01_ArchiveLobby.unity
          Scenes/Rooms/R02_MaintenanceGallery.unity
          Scenes/Rooms/R03_BotanicalLab.unity
          Scenes/Rooms/R04_ChronalCore.unity
          Scenes/Development/
          Runtime/Domain/{State,Commands,Puzzles,Causality,Inventory}/
          Runtime/Application/{Interactions,EraShift,Sessions,Ports}/
          Runtime/UnityAdapters/{Input,Character,Physics,Rooms}/
          Runtime/Presentation/{Animation,Camera,Lighting,VFX,Audio,UI}/
          Runtime/Infrastructure/{Persistence,Companion,ContentLoading,Platform}/
          Runtime/Bootstrap/
          Content/{Rooms,PuzzleDefinitions,CausalRules,ObjectRegistry,Hints,Localization,QualityProfiles}/
          Prefabs/
          Art/{Characters,Environment,Props,Materials,Textures}/
          Animations/
          Shaders/
          VFX/
          Lighting/
          Audio/
          UI/
          Editor/
          Tests/{EditMode,PlayMode,Performance}/
        Packages/
        ProjectSettings/
      SourceAssets/{Characters,Environment,Animation,Audio}/
      Services/Companion/
      Tools/{ContentValidation,AssetAudit,Build}/
      Licenses/AssetRegister.csv

Create separate assembly definitions. Domain has no Unity dependency. Application depends on Domain and declares ports. UnityAdapters, Presentation and Infrastructure implement those ports. Bootstrap composes dependencies. Editor code is editor-only. Prevent assembly cycles.

Retain Unity .meta files, stable GUIDs and editable sources. Use text serialization, a Unity .gitignore and appropriate large-file storage. Exclude generated caches, Library, Temp, build output and credentials. Make reversible checkpoints with source control; do not overwrite unrelated changes or force-push.

## 5. How to execute every phase

Each phase must have an objective, concrete implementation, integrated output, verification and a completion gate. Work in the numbered order; parallelize independent asset/code work only when ownership is clear. Use one coordinator for changes to a shared Unity scene or Editor session.

At each gate:

1. Compile and inspect relevant console errors; preserve existing console history.
2. Run meaningful checks for the feature's actual failure risks.
3. Exercise the feature in Play Mode and, at platform gates, in the built player.
4. Review relevant visuals and motion in genuine gameplay captures. A frozen Editor view or generated promotional image is not proof of a working game.
5. Fix regressions before extending dependent systems.
6. Update Docs/Progress.md with completed work, exact evidence paths, remaining defects and the next task.
7. Create a checkpoint when appropriate and continue to the next eligible phase.

Use explicit statuses: AUTHORED, COMPILED, PLAY-TESTED, BUILT, DEVICE-VERIFIED or BLOCKED. A script on disk is only authored. Mark unavailable checks as unverified. Never fabricate test results, footage, device measurements, successful builds or completed assets.

Keep placeholders visibly tracked. Empty methods, commented-out core logic, TODOs, unattached scripts, missing references and manifest entries do not satisfy an implementation gate. Do not silently change the game into a web mockup or reduce the design to avoid a hard feature.

## PHASE 0 — Verify the actual development environment

Inspect repository contents, instructions, current changes, existing Unity projects and previously completed work. Read available Unity skill guides before choosing commands. Discover actual tools rather than assuming a particular MCP server or tool name exists.

Record:

- Host OS, accessible project path and repository status.
- Unity CLI availability/version, installed Editors, reachable running Editor, project version and render pipeline.
- Package versions and compile state.
- Relevant SDKs and Windows/Android build modules.
- Available Android devices; macOS/Xcode/iOS signing access for later qualification.
- Blender, asset import/export and capture capabilities.
- Existing account/license status where accessible, without exposing credentials.

When a working Editor is available, target the intended project explicitly. Verify read access, then perform a reversible write/compile test in a development scene: create an object with a material, collider and light; attach a minimal valid script; run it; inspect the result and console. Keep this isolated from production content.

If execution is unavailable, report the exact missing capability. Prepare independent source/specification work where useful, but keep Unity compilation, playtesting and build gates blocked. Do not infer that the user's local machine lacks Unity merely because this execution host cannot see it.

**Gate:** EnvironmentReport identifies the real execution route and evidence. A successful connection includes an observed Editor response and reversible operation, not merely an installed plugin.

## PHASE 1 — Create the project foundation and build path

Create or adopt the URP project. Record the version decision, configure supported package dependencies and establish the repository structure. Use the official template's render pipeline; do not add conflicting render pipelines.

Create Boot, Persistent, Frontend and a development test scene. Implement composition, game-session lifecycle, cancellation ownership, room loading interfaces and a central command queue. Prevent duplicate persistent services after scene changes.

Define stable RoomId, PuzzleId, ObjectId, LineageId, AnchorId, ClueId and HintId values. Add typed state, immutable read snapshots, validated commands and monotonic revisions. Authoring assets may use ScriptableObjects, but copy mutable runtime state into session-owned models.

Create initial mobile-low, mobile-balanced and desktop-high quality profiles. Set up landscape mobile orientation and safe-area handling. Make input, audio, UI and settings services accessible through explicit interfaces.

Produce a minimal Windows build and Android development build as early as tooling permits. Establish the iOS/macOS toolchain path now. Record packaging, installation and runtime verification as separate steps.

**Gate:** Clean compilation; stable boot/menu/test-room flow; no duplicate service objects; a reproducible first build on accessible initial targets. Document blocked targets explicitly.

## PHASE 2 — Establish art direction and the rendering baseline

Write the ArtAndMotionBible with palettes, scale, silhouettes, materials, camera composition, typography, lighting rules, visual references and the distinction between provisional and approved assets.

Build a small Archive Lobby reference area in both eras using a consistent modular scale. Establish floor, wall, doorway, window, trim, console and mechanical-prop proportions. Use approximately one Unity unit per metre, consistent pivots, reasonable texel density and deliberate bevels that catch light.

Configure URP rendering, camera exposure/tonemapping, restrained bloom, fog and a shadowed key light. Establish neutral and era-specific material families: painted metal, copper, glass, rubber, concrete, foliage and emissive instruments. Validate normal maps, roughness conventions, texture color spaces, UVs and lightmap UVs.

Add a basic audio ambience and a readable interaction/UI style immediately. Establish a character-scale reference so doors, handles and camera clearances are credible.

Prove that two authored lighting setups can be applied with correct lightmaps, probes, reflections and renderer bindings. Use a documented simplified lighting setup during prototyping only; final acceptance requires the authored era-specific result.

**Gate:** Both eras are recognizable, readable and materially coherent on desktop and mobile profiles. No pink shaders, unintended black surfaces or broken shadows. Save genuine baseline captures and initial profiling data where possible.

## PHASE 3 — Implement character control, camera and initial motion

Build a capsule-based kinematic motor with grounded movement, slopes, steps, gravity, controlled acceleration/deceleration and reliable collision. Initial tuning values: walk 2 m/s, run 4 m/s, acceleration 10 m/s², braking 14 m/s², capsule approximately 1.75 m high with a 0.30 m radius. Treat these as tuning inputs, not guaranteed final values.

Implement keyboard/mouse, gamepad and touch through one action model. Defaults: WASD/left stick/virtual stick to move; mouse/right stick/right-screen drag to look; E/south button/context button to interact; Q/shoulder/era button to shift; J for journal; H for hint; Escape/menu/pause button to pause. Separate Gameplay and UI action maps. Release held actions when focus or touch ownership is lost.

Provide an elevated third-person follow camera, obstruction handling, collision recovery, recentering, adjustable sensitivity/inversion and gentle room framing. Start near a 50-degree field of view and tune for actual geometry. Avoid sudden camera snaps, wall penetration and clues that require awkward viewing angles.

Integrate an initial rigged character and representative locomotion/action clips. Drive blend trees from achieved velocity. Separate responsive motor movement from visual smoothing. Add bounded foot grounding, head attention and interaction sockets. Code owns normal movement; controlled root motion may own explicitly aligned actions.

No mandatory jump is needed. Implement short authored step-overs and climbs where the puzzles require them.

**Gate:** Complete a test route with all three input methods. Verify starts, stops, turns, slopes, camera obstruction, pause/focus changes and 30/60-fps behavior. Record remaining animation placeholders explicitly.

## PHASE 4 — Build interaction, puzzle truth, physics and save foundations

Interactions follow focus → preview → reserve → validate reach → align → act → commit → release. Show an outline and clear verb. Require appropriate distance and line of sight. Bound positional correction; never teleport through geometry. Reject duplicate commands and overlapping reservations.

The interaction controller owns the logical commit point. Animation events synchronize sound, particles and other presentation. Cancellation before commitment changes no puzzle truth; cancellation afterward resolves to the committed outcome. Repeated held input must not toggle completed one-way mechanisms.

Implement GameStateStore, PuzzleResolver, CausalityResolver, InteractionCoordinator, JournalService and checkpoint interfaces. Use typed facts, stable IDs and validated causal rules. Keep rules idempotent and diagnose invalid or cyclic content definitions. Automatically add essential calibration clues to the journal when earned.

Separate controlled mechanisms from decorative dynamic bodies. Use simple/compound colliders, collision layers, suitable materials, fixed-step simulation and interpolation where needed. Use continuous detection only for objects that need it. Doors, lifts and important props use controlled paths or authored slots. A loose bottle must never permanently block the only route.

Build local persistence now, before accepting the first puzzle: versioned save DTOs, schema/content versions, safe checkpoints, settings separation, temporary writes, validation, backup recovery and a truthful save-failure message. Save logical facts and safe anchors, not arbitrary animation frames or transient rigidbody poses.

**Gate:** Interactions survive repeated input, interruption and reload. A solved fact, journal clue and checkpoint restore correctly. Meaningful tests cover command validation, duplicate handling, causal outcomes and failed saves.

## PHASE 5 — Implement safe era switching and lighting ownership

Era changes occur only at paired authored safe anchors. Block requests during incompatible interactions, moving-platform travel, room transitions, cinematics or unresolved state transactions. Explain the reason briefly. Preload the target era before enabling the action.

Use this explicit state machine:

Available → Preparing → Preflight → Transitioning → ApplyCandidate → Verify → Finalize → Resume.

Any failure before Finalize enters Rollback. Finalize is the only public commit point.

Required behavior:

1. Capture source era, anchor, public revision, character pose, critical prop slots, collider state and lighting/audio presentation.
2. Lock gameplay command acceptance and motor movement. Keep UI/transition timing responsive.
3. Derive a private candidate snapshot from canonical puzzle facts.
4. Prepare target collision proxies under an independently active validation root. They must remain queryable while the target visual root is hidden.
5. Validate the destination capsule, arrival sweep, ground support, slope, headroom and hazards. Use separate trigger-aware hazard checks. Include shared geometry and exclude the player itself.
6. Deny an unsafe arrival without inventing a nearby teleport that could bypass a puzzle.
7. Play a roughly 0.8–1.0-second single-camera masked transition. Show one era normally; avoid rendering two complete worlds continuously.
8. At the controlled concealed point, apply the private candidate: geometry, colliders, character pose, lighting, reflection/probe bindings, ambience and post-processing. Synchronize transforms before dependent physics queries.
9. Verify occupancy, support and state invariants before gameplay resumes. During the candidate step, public state remains the source; domain events, saves, new interactions and companion requests remain suppressed.
10. On success, finalize one state revision and publish one EraChanged event, then permit checkpointing and movement. On failure, restore the full source snapshot and discard buffered events.
11. After finalization, interruption resumes the verified target. It must not undo published progress.

One global LightingRegistry owns lightmap/probe tables and renderer rebinding. Room activation/unloading and era changes share a coordinator lock. Neighbor asset prefetch must not silently activate another lighting scene. Keep both current-room era sets in the memory budget.

**Gate:** Run 100 repeated shifts plus blocked destinations, spammed input, interruptions and reloads. No double collision, stranded player, stale lighting, duplicated ambience, leaks or partial progress. Reduced-motion switching produces the same canonical result.

## PHASE 6 — Finish the Archive Lobby as the first complete room

Implement R01 / P01, Service Shutter.

In the Later Era, a corroded shutter blocks the forward route. Its motor is broken. The player shifts at the nearby anchor, pulls the working manual lever in the Earlier Era and engages the retaining latch. Returning to the Later Era reveals the raised, weathered shutter and open route.

Canonical completion fact: P01.ServiceShutterRaised = true. The completed latch is one-way for this slice. The anchor stays accessible. Record Power index II automatically in the journal.

Integrate the full visible sequence: focus feedback, Mira's approach and bracing, hand contact, lever travel, counterweight movement, shutter motion, latch settling, dust, sound, indicator shape/color change, ORI reaction and a restrained camera emphasis on the open route.

Deliver ORI's first authored hints and reactions. Add a pause menu, restart/checkpoint behavior, basic settings and a readable objective. Include representative final-quality materials and animation so this room becomes the quality reference.

Demonstrate new game → learn movement → inspect → shift → solve → return → cross the exit → save → reload. Exercise the same loop with touch and controller. Fix control and era-system defects here before cloning the pattern across the game.

**Gate:** One complete, understandable, saveable room with actual motion, lighting, shadows, sound and feedback. Record a complete gameplay traversal. A disconnected collection of components does not pass.

## PHASE 7 — Complete all four puzzles and the ending

Build the remaining rooms in readable graybox form first, using the proven interaction and era systems. Then integrate them into one uninterrupted progression path.

**R02 / P02 — Maintenance Gallery, Parked Lift:** The Later Era walkway is broken. In the Earlier Era, the player selects among three marked carrier docks and applies a mechanical brake. The correct combination is P02.LiftDock = ServiceBridge and P02.BrakeLocked = true. Both are required. Wrong docks and brakes remain reversible; they never permanently mark completion. Highlight the selected dock, not the answer. The committed Later Era carrier is a stable crossing. Record Phase index I. Block shifting during movement; preserve a return/reset route before commitment.

**R03 / P03 — Botanical Lab, Living Bridge:** The Earlier Era irrigation bypasses a young trellis plant. The player selects P03.IrrigationRoute = Trellis and sets P03.FlowEnabled = true. The Later Era then uses an authored mature-root bridge with stable collision. Wrong routing remains harmless and reversible until commitment. Record Coolant index III. Safe anchors stay on solid landings. Do not simulate decades of plant growth or depend on procedural branches for traversability.

**R04 / P04 — Chronal Core, Final Calibration:** Earlier Era instructions explain three controls; Later Era calibration requires Power II, Coolant III and Phase I, plus the three prior puzzle completions. Canonical fields are P04.PowerIndex = 2, P04.CoolantIndex = 3 and P04.PhaseIndex = 1. Successful validation sets P04.CoreStabilized = true. Use that full completion key consistently.

Wrong calibration gives descriptive feedback without punishment. Journal access remains available. Pin a named pre-final checkpoint outside normal rotation before stabilization. Save the completed state before the closing sequence. Animate ring alignment, stable lighting, decelerating machinery and ORI's relief. Provide credits, restart and replay from the preserved pre-final checkpoint.

**Gate:** A fresh offline session reaches the ending without debug commands. Every wrong choice remains recoverable. All clues, facts, checkpoints, room transitions and replay options work.

## PHASE 8 — Produce the finished character, environments and animation

Replace tracked gameplay placeholders with cohesive production assets. Build Mira, ORI, the time device, modular station architecture, four hero mechanisms, foliage, props, signage and era-specific damage/dressing. Keep editable source files and an asset register containing provenance, license, scale, pivot, collision choice, LODs, texture limits, rig/clip bindings, era and verification status.

Validate topology, normals, UVs, lightmap UVs, material slots, LOD transitions and colliders. Avoid detail that only produces mobile overdraw or unreadable noise. Confirm every important handle/socket is reachable by the character rig.

Target 32 useful player clips, with 16 essential clips implemented first as a subset:

- Idle, 3: neutral, breathing, inspect device.
- Locomotion, 5: walk, run, backward step, left step, right step.
- Starts/stops, 4: walk start/stop and run start/stop.
- Planted turns, 4: left/right 90 degrees and left/right 180 degrees.
- Traversal, 3: step-over, short step-up, controlled descent.
- Mechanism interaction, 4: press panel, pull lever, turn valve, calibrate.
- Object handling, 3: pick up, place, push loop, used only where the design needs them.
- Time device, 3: raise, activate, recover.
- Story, 3: listen, discovery reaction, ending gesture.

The accepted shipping range is 28–36 when justified by the final interactions. Do not manufacture unused interactions just to reach a count. ORI and mechanism animations are separate.

Use consistent rigging, velocity-driven locomotion, full-body action states, masked upper-body device actions and restrained additive motion. One system owns each IK chain. Integrate foot grounding and hand contact, starts/stops, turning, anticipation, contact, action and release. Make root-motion ownership and interruption explicit.

ORI needs bounded hover/follow, obstacle avoidance, waiting, scanning, acknowledgement, alert and story reactions. Prevent obstruction of the camera, clues and player path. Avoid duplicate companions after loading.

**Gate:** Review real animation at 30 and 60 fps. No persistent foot sliding, visible contact misses, broken blends or major clipping. All shipped interactions use integrated assets; report unresolved art honestly.

## PHASE 9 — Complete lighting, shadows, effects and environmental motion

Finish separate era lighting profiles using baked structural illumination, measured dynamic lights, authored reflection probes and a validated light-probe policy for moving characters. If probe coefficients are switched, verify compatible layouts and bindings. Do not retain mismatched era lighting simply because geometry switches correctly.

Tune shadow bias, normal bias, distance, cascades and contact grounding. Inspect acne, detached shadows, leaks, flicker, lightmap seams and moving-character grounding. Emissive surfaces need an actual illumination strategy; bloom alone does not illuminate nearby objects.

Create readable, restrained time-device charge/release, masked era transition, interaction confirmation, dust, sparks, water flow, leaf motion, light shafts and core stabilization effects. Prefer portable particles, meshes and shaders. Pool repeated effects and define lifetimes. Limit transparency, screen coverage and full-screen passes.

Add authored environmental motion: fans, cables, indicators, plant response, shutters, carrier suspension and valve detents. Give heavy objects acceleration, travel, braking and settling. Reduce nonessential motion updates by distance/quality without changing puzzle timing or state.

Coordinate camera, sound and optional haptics with the same presentation timeline. Include reduced-motion alternatives and disableable shake. Motion blur is off by default. Do not obscure necessary clues with excessive bloom, fog, chromatic effects or particles.

**Gate:** Each room passes a deliberate visual review in both eras and every quality tier. Repeated shifts leave no stale shadows/reflections, duplicate VFX, lingering audio or orphaned effects. Compare with the reference room before declaring art complete.

## PHASE 10 — Finish UI, audio, accessibility and recovery

Implement title, new game, continue, pause, settings, journal, contextual hints, controls, loading, save/error feedback, credits, ending and replay. Confirm before overwriting an existing run. Retain keyboard/gamepad focus and readable touch layouts. Display truthful disabled reasons and operation status.

Use stable localization keys. Support safe areas, 16:9 and tall phones, tablets, larger text and fallback fonts. Start with approximately 48 dp-equivalent touch targets and validate physical usability. Provide left-handed touch controls, sensitivity/inversion, subtitle controls, separate volume controls, optional haptics, reduced motion and zero-shake settings. Essential clues need text/symbol/shape cues in addition to color and sound.

Suggested UI motion: button feedback 120–180 ms, panels 180–250 ms and objective acknowledgement 300–500 ms. Use unscaled time for paused UI. Prevent double activation and lost input during transitions.

Create mixer groups for master, music, ambience, effects, dialogue and UI. Integrate surface footsteps, clothing/device Foley, mechanism start/travel/stop layers, era ambience, transition audio, music states and interface cues. Choose suitable spatialization and import/compression settings. Test phone speakers and headphones; avoid clipped mixes and duplicate loops after loading.

Harden saves with migration fixtures, missing/invalid IDs, checksum failure, truncated files, full storage, write failure and unknown newer schema handling. Preserve the original on failed migration. Keep settings separate. Never display saved before persistence succeeds.

Test focus loss, application suspension, interrupted interactions, interrupted transitions, quit/relaunch and ending replay. Recover to the last stable checkpoint; never serialize a half-swapped world.

**Gate:** Complete the game with sound muted, reduced motion and large text. Verify all menu/input/lifecycle flows and honest save-failure recovery.

## PHASE 11 — Optimize and qualify native platforms

Maintain one PerformanceBudgets document. Starting targets:

| Setting | Mobile Low | Mobile Balanced | Desktop High |
|---|---|---|---|
| Sustained frame-rate target | 30 fps | 30 fps; 60 only if measured | 60 fps |
| P95 frame-time target | ≤33.3 ms | ≤33.3 ms | ≤16.7 ms |
| Initial internal resolution | About 720p | About 900p | 1920 × 1080 |
| Visible geometry guide | 150k–250k triangles | 250k–450k | 0.7m–1.2m |
| Rendering batches guide | <150 | <220 | <500 |
| Main shadow atlas | 1024 | 2048 | 4096 |
| Shadow cascades | 1 | 2 | 2 initially |
| Extra shadowed lights | 0 | 0 initially | Up to 2 bounded spots |
| Decorative active bodies | About 8 | About 16 | About 32 |
| Resident textures guide | 128 MiB | 256 MiB | 768 MiB |
| Resident lightmaps guide | 32 MiB | 64 MiB | 192 MiB |

These are proposed budgets, never measured claims. Include both resident eras, their lightmaps, shared dependencies and load peaks. Lightmaps are part of total resident texture cost, not an allowance to exclude them from total memory accounting. Record Unity tracked memory and OS process memory separately.

Measure CPU, GPU, allocation, skinning, shadow, shader and overdraw cost. Optimize actual bottlenecks through LODs, batching/instancing where suitable, texture compression, bounded lighting, pooling, lower render scale and effect budgets. Avoid recurring allocations in movement, camera and transitions. Preload/warm required shaders and effects; release each owned load handle correctly.

Profile a fixed ten-minute route covering every room, repeated shifts and the ending, plus a further twenty-minute warmed-phone run. Aim for P99 below twice the frame budget during ordinary play. Investigate visible hitches; exclude only clearly presented loading boundaries.

Record device, OS, GPU, build ID, resolution, quality preset, route and actual measurements. Test lower-memory and midrange Android first, then the intended iPhone, Windows and macOS devices. Quality scaling may reduce visual cost but must preserve clue visibility, collision and gameplay.

**Gate:** Claimed platform support has a real build, installation, gameplay and performance record. Unsupported or unavailable qualification remains explicit. Editor simulation does not count as device verification.

## PHASE 12 — Run risk-based QA and content validation

Automate the failure-prone rules; use visual and device review for qualities automation cannot prove.

- EditMode: command validation/idempotency, puzzle outcomes, causal derivation, stable IDs, state revisions, journal unlocks, save validation and migrations.
- PlayMode: interaction interruption, input-map changes, era preflight/postflight failure, rollback, exactly-once finalization, room load/unload ownership, checkpoint restore and final replay.
- Content validators: missing references, duplicate IDs, invalid enum values, unsupported shaders, unbound animations, unreachable anchors, collision-proxy mismatch, missing clue/hint text, incorrect layers, absent LODs and texture/import limits.
- Integration: all wrong puzzle settings, repeated commands, fast room changes, repeated shifts, pause/focus changes, suspend/kill/relaunch, low storage, missing optional services and accessibility combinations.
- Visual/audio review: clipping, foot/hand contacts, camera penetration, UI overflow, shadow defects, duplicated ambience, missing Foley, harsh transitions and clue readability.

Use reproducible steps and severity ratings. Fix progression blockers, data loss, crashes, broken controls and major visual defects before release. Keep test fixtures separate from production code and do not leave temporary diagnostics in shipped scripts.

**Gate:** A fresh install and an existing save both complete the game. No known blocker or data-loss defect remains. The test report states exactly what was executed, on which build, and what remains unverified.

## PHASE 13 — Produce release candidates and a usable handoff

Create reproducible build scripts/profiles with the pinned Editor/packages, scene list, quality settings, build identifiers and required stripping/shader preservation rules. Keep signing secrets outside the repository. Use platform-appropriate build architectures and release settings verified against the selected toolchain.

Prepare private release candidates for qualified platforms. For Android, distinguish an installable development artifact from a store-ready signed release. For iOS/macOS, record the required build, signing and distribution steps and execute only those for which tooling and authorization exist.

Deliver source project, editable assets, asset/license register, build instructions, control guide, architecture notes, known issues, test/device reports, genuine screenshots/gameplay capture and actual build artifact paths. Remove unused assets and development UI where safe; preserve provenance and useful source files.

The README must explain how to open, run, test and build the game, how saves work, how to reset a run, how to add a room/puzzle, and how to configure optional services. Provide a clear implementation-status table rather than implying every target was verified.

**Gate:** Another developer can follow the README and reproduce the supported build. A tester can install it, understand controls, finish all four rooms, save/continue and replay the ending. Public upload or store submission remains a separate authorized action.

## PHASE 14 — Optional hosted AI for ORI

Implement this extension only after the offline game is stable and the necessary service access is available. Keep ORI's required authored dialogue and hints functional throughout.

Create a small backend with provider adapter, request/response schema, content policy, rate limits, timeouts, observability and local development configuration. Keep provider keys in server-side secrets. The Unity client uses a portable HTTPS adapter and never contains a provider key.

Send bounded context: request ID, request generation, state revision, content version, room/era/puzzle IDs, discovered clues, permitted hint level and a short player question. The server recomputes the allowed hint set. The model selects an approved hint ID or intent; the client displays localized authored text. Validate outputs on both sides. Reject unavailable clues, invalid IDs, oversized output and executable instructions.

AI has no authority to change world state, grant items, solve puzzles or provide the only required clue. Permit one active request. Use an approximately four-second unscaled player-loop deadline for local fallback. Invalidate the generation, abort where possible and ignore late responses even when the state revision still matches. Do not assume managed timer behavior is portable to web builds.

Avoid logging raw player questions by default. Test offline mode, stale responses, malformed output, provider failure, quota exhaustion, prompt-injection attempts and background/resume.

**Gate:** Removing the service leaves a complete game. Responses respect current progression, reveal only allowed information and cannot mutate canonical state.

## PHASE 15 — Optional browser demo and expansion gate

Treat browser delivery as a separate qualification project. Begin with a single-room preview. Verify selected Unity web support, hosting headers/compression, graphics compatibility, memory/download limits, shader behavior, CORS, audio start requirements, input/focus and persistent browser storage.

Use an initial compressed-download target below 40 MB for that preview, subject to measured content. Verify persistence completion before showing saved. Test refresh, quota failure, private browsing and late network responses. Add export/import if the browser game becomes more than a demo. Use player-loop timing rather than assuming native timer/thread behavior.

Do not label a browser build mobile-ready without real mobile-browser testing. Do not copy native memory or performance results into browser claims.

Expand beyond four rooms only after the release gates, performance targets and playtest feedback justify it. Propose additional content using the established systems; preserve the finished slice and its save compatibility.

**Gate:** Optional features have independent evidence and do not hold the required offline native slice hostage.

## 6. Final acceptance contract

TIMEFOLD is complete for a claimed platform only when:

- All four rooms and puzzles, both eras, ending and replay are integrated.
- Character, ORI, mechanisms and environment motion are visibly finished.
- Materials, lighting, shadows, probes, reflections and effects work across era changes.
- Keyboard/mouse, controller and touch work on their intended devices.
- Physics and camera behavior cannot block necessary progression.
- Journal, hints, menus, accessibility, saves and recovery are complete.
- The entire required experience works offline.
- Relevant automated tests and manual reviews pass.
- Actual builds run on the platforms being claimed.
- Performance claims have named-device evidence.
- Final content is licensed/documented and remaining limitations are stated.

At each report, summarize what changed, why it matters, what was verified, where the evidence/build is, what is blocked and the next eligible task. Do not describe the whole project as finished while a required gate is blocked.

Begin with PHASE 0 now. Reuse verified existing work, then proceed through the eligible phases. Do not stop after producing another plan.

---

## Continuation prompt for a later Codex session

Continue TIMEFOLD from Docs/Progress.md and the latest verified checkpoint. Read repository instructions and inspect current changes before editing. Recheck Unity/tool access, resume the first incomplete eligible phase, preserve the architecture and canonical puzzle facts, and avoid repeating completed work. Run the relevant acceptance checks, update evidence and progress, and continue. State any real blocker precisely; do not replace unverified results with assumptions.
