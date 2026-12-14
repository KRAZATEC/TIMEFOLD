# TIMEFOLD

**Cross-platform 3D game production blueprint**

Prepared for Subham Patro · 14 December 2026 · Version 1.0

**Direction:** A visually rich, highly animated puzzle adventure with tactile physics, expressive motion, coherent shadows, cinematic era changes and an optional AI caretaker.

**Status:** This is a production specification and implementation plan. No finished game, measured device benchmark or working service is delivered. Numerical settings and schedules are proposed starting targets to verify through the first playable room.

**Core deliverable:** A finished four-room, four-puzzle, two-era experience targeting 10–15 minutes. An eight-space chapter is a later gated expansion. Target native Windows, Android, iOS and macOS; qualify a browser demo separately.

## How to use this blueprint

Read Parts 01–02 to agree on the game. Use Part 03 as the art/motion brief, Part 04 for performance targets, Parts 05–06 for engineering and repository structure, and Parts 07–09 to schedule, test and release it. The companion backlog and asset manifest make the plan assignable. Every item is planned work until implementation evidence says otherwise.

### Contents

1. Vision, scope and technology
2. Story, controls and puzzle design
3. Art, animation and visual production
4. Performance and quality budgets
5. Runtime architecture and state safety
6. Repository and content structure
7. Implementation plan
8. Quality assurance and release gates
9. Production management and expansion
10. Primary source register

## 01 / Vision, scope and technology

### Product decision and creative promise

Build a single-player, third-person puzzle adventure set in a research station that exists in two authored eras. The player moves through the same spaces in a functioning past and a damaged present. Carefully chosen changes in the past create useful consequences in the present. An expressive mechanical caretaker, ORI, accompanies the player and can provide optional conversational hints.

The intended experience is tactile, atmospheric, and readable. A hand reaches the correct handle. A heavy mechanism accelerates before it moves and settles after it stops. A foot plants on the floor. The camera makes room for an important interaction. Time changes affect geometry, light, shadows, sound, and environmental motion together. Every interaction communicates anticipation, action, and consequence.

#### The production promise

1. **Time changes have understandable causes.** The player can predict a consequence after learning the local rule.
2. **Movement feels responsive and grounded.** Animation supports reliable control; camera behavior is comfortable on a phone and a monitor.
3. **Both eras are visually rich.** The past is precise and active; the present is weathered, organic, and quietly moving.
4. **Interaction is tactile.** Character motion, object motion, sound, light, UI, and optional haptics acknowledge the same event.
5. **The complete puzzle path works offline.** ORI's authored hints, the story, saves, and endings remain available without a model service.
6. **Gameplay remains the same across devices.** Graphics settings change visual cost; they never change a puzzle condition or remove a required clue.

#### Scope that can be finished

| Delivery | Content | Purpose | Acceptance |
| --- | --- | --- | --- |
| Technical proof | One greybox room; one safe shift anchor; one causal prop; keyboard and touch | Prove transitions, controls, lighting ownership, and target-device feasibility | Safe shift, save/load, and measurable performance on a computer and a real phone |
| Polished vertical slice | Four rooms; four main puzzles; two eras; one player; ORI; complete ending | Deliver the originally discussed 10–15 minute experience at production quality | Full quality scorecard passes; intended first-run duration validated through playtests |
| Optional Chapter 1 expansion | Approximately eight spaces, six main puzzles and additional tutorial/exploration beats | Extend the established systems to a proposed 45–60 minute chapter | Separate content estimate and greenlight after slice review |

The slice is a complete deliverable. The expanded chapter is a gated production option, not a prerequisite for having a finished game. A player's actual completion time will vary; duration is a playtest target rather than a promise.

The initial gameplay scope is walking, controlled traversal, inspecting, using mechanisms, recording clues, and switching eras at safe anchors. Build depth through authored puzzles and production polish. Free-form building, combat, multiplayer, procedural storytelling, and continuously simulated decades are separate future projects rather than hidden dependencies of this release.

### Platform and technology decisions

#### Delivery matrix

| Target | Development commitment | Controls | Graphics approach |
| --- | --- | --- | --- |
| Windows | First development and release target | Keyboard/mouse and controller | Desktop quality preset; proposed 1080p/60 target |
| Android | Developed alongside Windows from the first room | Touch; controller where validated | Mobile Low and Balanced presets; proposed sustained 30 target |
| iPhone/iPad | Build-toolchain check early; device qualification before release | Touch; validated controller support | Mobile presets; screen-safe layouts and interruption testing |
| macOS | Shared desktop design; dedicated build and regression pass | Keyboard/mouse and controller | Select preset from measured capability |
| Browser | Optional separately qualified demo | Keyboard/mouse and touch | Web Lite; reduced textures, effects and initial download |
| Linux / consoles | Future individually scoped targets | Target-dependent | New build, certification or compatibility work must be estimated |

Cross-platform here means delivering the same single-player game to several device families. Account-based cross-save and online cross-play are additional product features with their own backend and QA scope.

#### Recommended stack

| Area | Decision | Reason and constraint |
| --- | --- | --- |
| Engine | Unity 6.3 LTS, an available supported patch selected and pinned during the compatibility spike | Unity lists 6.3 LTS support through December 2027. Pin the Editor rather than silently changing it during production. [S01] |
| Language | C# | Shared gameplay code, explicit data models and testable rules |
| Rendering | URP; establish the baseline using a compatible Forward renderer | URP supports the native/mobile/web platform mix. Select additional renderer features only after measuring them. [S02] |
| Input | Unity Input System | Define semantic actions once, then bind keyboard, gamepad and touch separately. Individual controller/browser combinations still require testing. [S03] |
| Camera | Cinemachine package compatible with the pinned Editor | Build authored follow, inspection and reveal behaviors; retain a project-owned camera policy |
| Character animation | Animator, blend trees, Animation Rigging where justified | Separate motion presentation from authoritative puzzle rules |
| Authored sequences | Timeline | Short machine, story and camera sequences; skipping must apply a complete final state |
| VFX | Particle System, Shader Graph and mesh animation baseline | Use a portable effect vocabulary; qualify any compute-dependent effect separately |
| UI | Unity UI with TextMeshPro | Select a single primary runtime UI system; maintain scalable layouts, localization and controller focus |
| Content loading | Addressables behind a project-owned loader | Load level chunks and quality variants; release handles explicitly |
| Audio | Unity AudioMixer initially | Era snapshots, sound categories, ducking, subtitles and interruption handling |
| DCC / source art | Blender or the team's established DCC; original editable source files retained | One import and naming convention; authored LODs and collisions |
| Version control | Git with LFS for large binary source assets | Commit Unity .meta files; lock art assets that cannot merge safely |
| Optional AI service | Small HTTPS service with a provider-neutral model adapter | The client never contains a provider secret; approved hint data stays under game control |

Package version numbers must come from a verified compatibility matrix at kickoff. This document deliberately does not invent a mutually compatible set of package pins. Commit `ProjectVersion.txt`, `manifest.json`, and `packages-lock.json` after the spike. Record any package upgrade with a reason, changed behavior, and a target-device regression result.

URP is a deliberate graphics choice for this platform set. Unity's feature comparison identifies mobile support for URP and documents differences from HDRP; do not plan around an HDRP-only effect as a baseline requirement. [S02]

#### Cross-platform production rules

- Use one gameplay state model and one puzzle-content catalog across native builds.
- Treat mouse, controller and touch as bindings of the same actions. UI navigation and text entry receive their own platform adaptations.
- Start on Windows and a real Android phone together. Qualify the iOS build route during the technical proof rather than after all content is complete.
- Unity's iOS pipeline generates an Xcode project and then builds the app with Xcode. Local building requires macOS; Unity documents a cloud-build route for teams without a local Mac. Plan signing credentials and physical iOS testing separately. [S04]
- A Unity Web build is its own tested delivery. Unity documents desktop and selected mobile-browser support; this does not guarantee that this project's effects, memory use or save behavior fit every browser. [S05]
- Keep optional browser loading, storage and networking behind adapters. Native file paths and unrestricted sockets must not leak into common gameplay.
- Share artwork sources, then produce target-appropriate compressed textures and quality variants. Reusing the source asset does not mean shipping its largest form everywhere.

## 02 / Story, controls and puzzle design

### Story, characters, and player loop

**Setting:** Aster Research Station, a fictional coastal facility. The Earlier Era shows the operating station immediately before an experiment failed. The Later Era shows the abandoned station twenty years afterward. Exact calendar years are optional production data, not a mechanic.

**Player character:** Mira Sen, a field engineer carrying a chronal instrument. Her movement should communicate professional care: deliberate hand placement, checking unstable equipment, reacting to nearby machinery, and relaxing after a successful repair.

**Companion:** ORI, a small maintenance drone that persists through the fracture. Its readable behaviors are hover, follow, inspect, point, acknowledge, and wait. It gives short contextual lines, optional hints, and quiet reactions. A written journal contains every essential clue, so spoken dialogue is never the only information channel.

**Dramatic question:** Can Mira stabilize the station before its two surviving states become inaccessible? There is narrative urgency but no gameplay countdown in the slice.

**Loop:** Enter a room, observe an obstacle, inspect its earlier equivalent, perform a meaningful intervention, return to see the consequence, use that consequence to reach the next space, and receive a short narrative reward.

**Ending:** The core stabilizes, ORI recovers a coherent final station log, and an exterior door opens onto the coast. A brief player-controlled walk and a skippable 15–20-second camera sequence provide closure. Credits, continue/replay, accessibility settings, and return to menu work after the ending.

### Controls and interaction design

Use a gently following third-person camera with room-specific framing. The initial control vocabulary is Move, Look/Camera, Interact, Shift Era, Journal, Hint, and Pause. Fast movement can be a held modifier on computer/controller and a toggle or stick threshold on mobile. A mandatory jump button is unnecessary for this slice; step-overs and short climbs use clear authored traversal points.

| Action | Keyboard/mouse | Controller | Touch |
|---|---|---|---|
| Move | WASD; optional click movement | Left stick | Left virtual stick; optional tap movement mode |
| Camera | Mouse drag or captured look, according to mode | Right stick | Drag on the clear right-side region |
| Interact | E or click highlighted object | South face button | Large contextual action button |
| Shift era | Q while at an anchor | Shoulder action | Era button near the action button |
| Inspect clue | Click/select | Focus and confirm | Tap a generous clue hotspot |
| Journal / hint | J / H | Menu actions or radial shortcut | Separate journal and hint icons |
| Pause | Escape | Menu button | Persistent pause button |

Bindings are starting defaults, not immutable conventions. Offer rebinding where supported, sensitivity controls, invert-camera options, independent subtitle settings, and a left-handed touch layout. Use at least a roughly 48-device-independent-pixel interactive target as an initial UI design target, then validate on the smallest selected phone. Physical display size matters more than a canvas-unit number.

Interactions follow **focus → preview → commit → feedback**. The selected object receives an outline plus an action verb. A small positional correction brings Mira to a valid interaction point. The hand, handle, sound, and state change align at a defined animation moment. Every interruptible interaction returns to an understood state. Avoid ambiguous full-screen tap zones when the player is also dragging the camera.

Era changes occur only at marked safe anchors in the slice. Each room contains an anchor at an understandable decision point, with equivalent clear standing space in both eras. The shift action is unavailable during a moving-platform ride, a scripted interaction, a save transaction, or a menu transition. The interface states the specific reason briefly. Free shifting can become an expansion feature after safe-target collision handling has been proven.

### Four-room puzzle sequence

#### R01 — Archive Lobby / P01 — Service Shutter

**Teaching goal:** Learn movement, inspection, anchor shifting, and the first visible causal consequence. Target duration: approximately two minutes.

**Initial state:** In the Later Era, a corroded service shutter blocks the only forward route. Its broken motor cannot raise it. The anchor and a short, readable equipment label sit in the same sightline.

**Solution:** Shift to the Earlier Era. Use the manual service lever to raise the shutter and engage its retaining latch. Return to the Later Era. The raised, weathered shutter now leaves the route clear.

**Truth:** `P01.ServiceShutterRaised = true` is the durable result. The Later Era's visual and collision presentation derive from that fact. A shaking mesh, loose bolt, or lever animation cannot independently mark the puzzle solved.

**Motion and feedback:** Mira braces before pulling the lever; the counterweight moves, the latch catches, and an indicator changes shape as well as color. On returning, a short camera emphasis draws attention to the clear opening while retaining player orientation.

**Clue/reward:** An archival calibration record automatically enters the journal: Power index II. ORI's first congratulatory line is brief and skippable.

**Fail-safe:** The latch becomes a one-way completed interaction for this demo. The player cannot accidentally close the only exit. Holding the interaction button does not repeatedly toggle the state. The anchor is reachable before and after completion.

#### R02 — Maintenance Gallery / P02 — Parked Lift

**Teaching goal:** Understand that an object's deliberately chosen position in the past affects a route in the present. Target duration: approximately three minutes.

**Initial state:** The Later Era's walkway is broken. A maintenance carrier sits below the gap. In the Earlier Era, its controls work and its docking marks are intact.

**Solution:** Shift at the entry anchor, inspect the present gap to infer the required alignment, move the carrier among three marked docks to the service-bridge dock, and engage the mechanical brake. Highlight the currently selected dock, not the solution. Return to the Later Era, where the parked carrier forms a stable crossing.

**Truth:** `P02.LiftDock = ServiceBridge` and `P02.BrakeLocked = true`. Completion depends on both values. Braking at either other dock remains reversible and never sets the durable completed flag. A freely simulated carrier position is not used as the durable condition.

**Motion and feedback:** The lift accelerates gently, slows into the dock, settles against bumpers, and engages a brake animation. Mira's traversal over the final crossing is a short authored step-over with foot placement. The lift remains stationary while the player uses it in the Later Era.

**Clue/reward:** The calibration journal records the phase reference I from a maintenance inspection plate. The player sees the core's silhouette through the gallery, connecting the next destination to the larger goal.

**Fail-safe:** The demo has three clearly marked valid docks. Wrong selections remain recoverable and do not permanently lock the brake. Controls provide a return-to-entry action until the bridge is committed. After commitment, the usable crossing stays available. Shifting while the carrier is moving is blocked with a short explanation. The destination landing has a safe anchor, and the route never relies on a difficult jump.

#### R03 — Botanical Lab / P03 — Living Bridge

**Teaching goal:** Read a less mechanical consequence while using the same reliable rule: an intervention in the earlier state creates an authored later state. Target duration: approximately three minutes.

**Initial state:** A gap blocks access to the core vestibule. In the Earlier Era, an experimental climbing plant grows in a planter beside a trellis. A visible irrigation route currently bypasses it.

**Solution:** Inspect the plant note, turn the irrigation selector toward the trellis planter, and open its flow valve. Return to the Later Era. Mature, supported roots now form a traversable route along the old trellis.

**Truth:** `P03.IrrigationRoute = Trellis` and `P03.FlowEnabled = true`; these select the authored mature-plant state. This is a fictional puzzle rule, not a claim of biologically accurate growth simulation.

**Motion and feedback:** The valve wheel turns with a two-handed motion, water begins flowing through a clearly visible pipe section, leaves respond, and the Later Era reveals a prepared growth-transition effect. The traversable branch/root geometry has an explicit stable collider and clear edges.

**Clue/reward:** A nearby research note adds Coolant index III to the journal. The room provides the strongest visual before/after moment in the demo and a quieter musical passage.

**Fail-safe:** The essential plant cannot be uprooted. Routing the valve incorrectly is harmless and reversible. Once the bridge is committed, the state remains stable while the player crosses. Safe anchors sit on solid landings; none sits on growing geometry.

#### R04 — Chronal Core / P04 — Final Calibration

**Teaching goal:** Combine previously learned evidence, inspect both eras, and complete a satisfying repair. Target duration: approximately three minutes plus the ending.

**Initial state:** The core is uncalibrated. Its present display is damaged, while its earlier instruction panel is readable. Three large controls correspond to Power, Coolant, and Phase, each marked with names and distinct symbols.

**Solution:** Read the Earlier Era instruction panel at the core anchor, return to the Later Era, and set Power II, Coolant III, and Phase I using the journal records. Engage stabilization. The game validates the complete setting and the earlier three puzzle-completion facts.

**Truth:** `P04.PowerIndex = 2`, `P04.CoolantIndex = 3`, `P04.PhaseIndex = 1`, and `P04.CoreStabilized = true` after successful validation. Pin a named pre-final checkpoint before stabilization, then write a final completed-state checkpoint before the closing sequence. Keep the pre-final checkpoint outside ordinary rotation so the promised replay option remains available.

**Motion and feedback:** Large controls turn through detents, indicator bands settle, the core's rings align, lighting transitions toward a stable palette, machinery decelerates, and ORI's motion changes from strained to relaxed. Camera shake is optional and respects accessibility settings.

**Fail-safe:** Wrong settings produce descriptive feedback without damage or resource loss. The player can reopen the journal from the panel. Calibration is not a timing challenge. Replay after the ending loads a valid pre-final checkpoint or a fresh game according to the player's choice.

### Causality, hints, and progress rules

The player manipulates a small, understandable set of stateful mechanisms. Past-to-present changes are authored, directed rules. The Later Era does not silently rewrite Earlier Era facts. Essential state survives changing rooms and returning to an earlier anchor. A solved puzzle remains solved; decorative physics may reset independently.

Critical knowledge is copied into the journal with an unobtrusive acknowledgement. Completing each of P01–P03 automatically records its required calibration clue; inspecting the physical record provides extra context. This prevents a missed optional inspection from blocking P04. No required key is a loose physics object that can fall behind scenery. The only permanent equipment is the chronal instrument. Optional collectibles can be added after the required route is reliable.

Hints have three levels: **attention** (where to look), **relationship** (what two things connect), and **next action** (a direct useful step). The player chooses to request each escalation. ORI may offer a quiet “I can help” prompt after prolonged inactivity, but does not automatically announce solutions. Store the current puzzle, known clues, completed actions, and requested hint level so a hint never assumes undiscovered information.

Save at room entry, after a durable puzzle commit, and after final stabilization. Saving an era shift occurs after its state transaction completes. Provide Continue, New Game with explicit confirmation, Restart Current Puzzle, and Replay Demo. Restart is available for the current unsolved puzzle: it restores that room's entry snapshot, respawns at its safe anchor, and preserves earlier completed rooms. Backtracking into a solved room does not make it independently resettable. Confirm before discarding unsaved room progress. Application suspension triggers a safe checkpoint opportunity; force-closing must still leave the last completed checkpoint readable.

Accessibility includes readable scalable subtitles, speaker labels, text equivalents of essential sounds, non-color-only puzzle cues, adjustable camera sensitivity, reduced camera motion, optional shake/blur, hold-to-toggle alternatives, remappable input, safe-area-aware touch UI, and a consistent pause state. A puzzle is not accepted if its solution depends on hearing a line, distinguishing two colors, or executing a precise timed gesture.

### Interface, accessibility and complete player flows

#### Frontend and session flow

The title screen offers Continue when a valid checkpoint exists, New Game, Settings, Controls, Credits, and Quit on desktop. New Game asks before replacing existing progress. Continue reports a damaged-save recovery choice when needed instead of silently starting over. A loading screen explains the current activity, preserves animation responsiveness and gives a retry or return-to-menu route for a failed content load.

The first launch offers text scale, subtitle preference, camera sensitivity and a conservative quality preset in a short optional setup. The game remains playable with sensible defaults. Revisit all settings through Pause. Mobile system interruption pauses interaction and audio safely; returning to the application restores a valid camera and input focus.

During play, keep the HUD restrained: era name and symbol, contextual action verb, compact objective, optional subtitle area, and mobile action controls. The pause menu exposes Resume, Journal, Settings, Controls, Restart Current Puzzle when eligible, and Return to Title. The final screen provides Replay, Continue from the pre-final checkpoint, Credits and Return to Title.

#### UI motion and layout specification

| Component | Proposed motion | Required behavior |
| --- | --- | --- |
| Focus highlight | Immediate emphasis with a short ease | Never signals a different object than the active interaction target |
| Context button | Small scale/brightness response over 120–180 ms | Disabled state includes a readable reason |
| Era label | Icon/name change at finalized transition | Always available without color discrimination |
| Journal panel | 180–250 ms slide/fade; minimal in reduced-motion mode | Preserve page, scroll and controller selection |
| Objective update | 300–500 ms emphasis followed by a quiet state | Queue messages so they do not cover clues or subtitles |
| Dialogue | Speaker label, readable text and optional portrait/emotion | Skip/replay line, reveal text immediately, no compulsory typewriter wait |
| Save indicator | Brief activity then confirmed completion | Show success only after storage confirms the write |
| Loading/error | Clear explanation plus Retry/Return where possible | Never display fake progress percentages |

Landscape is the mobile baseline. Design for 16:9 through tall/wide phone aspect ratios and tablets, then test real safe-area insets. Separate the touch-stick region from the camera-drag region and clickable UI. A touch beginning on UI cannot also become a world interaction. Support touch cancellation, second-finger camera movement, and interrupted gestures without stuck inputs.

Provide text scaling, contrast-adjustable UI backing, subtitles with speaker labels, non-color-only puzzle markings, optional haptics, camera shake amount including zero, reduced-motion transitions, invert look, separate look sensitivity, remapping where supported, hold/toggle choices and a left-handed touch layout. Essential sound cues also have text or visual signals. A configurable hint system supports players who prefer observation help or a direct next step.

## 03 / Art, animation and visual production

### Art direction: precision overtaken by time

Use a premium stylized science-fiction look: believable proportions, carefully authored materials, slightly exaggerated silhouettes, and controlled surface detail. The station should feel designed and inhabited. Large structural shapes communicate function; medium details tell its history; fine details reward inspection. Maintain clear paths and readable interactable silhouettes on a phone.

| Element | Operating past | Ruined present | Shared identity |
|---|---|---|---|
| Palette | Warm ivory, oxidized copper, restrained cyan indicators | Cool blue-grey, dark moss, amber emergency accents | The same structural materials remain recognizable |
| Lighting | Diffuse warm practical fixtures, clean pools of task light | Cool broken skylight, shafts of daylight, local surviving lamps | Objective surfaces retain readable contrast |
| Materials | Brushed metal, clean painted panels, polished edges | Scratches, oxidation, water marks, dust at intersections | Damage follows water, gravity, use, and access routes |
| Motion | Fans turn, displays update, equipment runs with regular timing | Intermittent machinery, hanging cables, vegetation, slow dust | Important machinery has the same silhouette in both eras |
| Sound | Stable electricity, ventilation, distant activity | Wind, drips, strained metal, occasional power pulses | A recognizable room motif connects its two versions |

The time device is the visual focal point. Give it a readable ring silhouette, emissive segments that indicate readiness, a physical activation gesture, and a consistent sound. Use a named material and lighting palette in the source art files. Keep the colors of interactable, unavailable, selected, and completed states distinct in shape and iconography as well as hue. Safe time anchors provide the slice's approved switching locations. Their rings and floor markings make the spatial rule visible before the player attempts a switch.

Room art follows the gameplay IDs: R01 Archive Lobby uses tall signage and the shutter silhouette; R02 Maintenance Gallery emphasizes machinery, platform alignment, and height; R03 Botanical Lab contrasts managed irrigation with authored mature roots; R04 Chronal Core builds toward a controlled power-and-light sequence. Project growth and structural changes are authored era states, not continuous biological or fracture simulations.

Create three approved reference boards before production: environment composition, materials, and character motion. Approve one fully rendered room and one character before producing the remaining assets. Document screenshots from the actual lowest target tier, not only high-end editor captures.

### Asset construction and import contract

Use meters, consistent pivots, a shared modular grid, and applied transforms in source models. A doorway must accommodate the character capsule, carried object envelope, camera, and interaction animation. Model trim sheets and reusable wall, floor, frame, pipe, and railing sets first. Give hero props dedicated UV space only where inspection demands it.

Proposed initial caps: player LOD0 35–50k triangles; mobile LOD0 18–28k; hero puzzle prop 3–12k; small decorative prop 200–2k. These are content review guardrails, not universal engine limits. Screen coverage and profiling decide exceptions. Supply three LODs for expensive background assets; omit unnecessary LOD complexity for tiny props.

Use PBR albedo, normal, metallic/smoothness, and optional occlusion data with the channel convention explicitly documented. Confirm normal-map import type and sRGB settings. Do not bake highlights into albedo. Reserve 2k textures for player/hero assets, use 512–1k for most props, and prefer shared atlas/trim materials. Platform texture compression is configured and inspected separately. Vegetation uses a small number of meshes and material variants; alpha coverage is kept tight.

Each asset record includes owner, source file, export, pivot, dimensions, material slots, LODs, collider type, era affiliation, static/dynamic status, animation list, license/provenance, and approved screenshot. A validator flags missing collision, duplicate material instances, unexpectedly large textures, and inconsistent scale. Runtime assemblies never reference source DCC files directly.

### Character motion: responsive with visible weight

The player is a human maintenance explorer with a readable backpack/device silhouette. Use one approved humanoid skeleton and consistent bind pose; budget approximately 60–75 deform bones initially. Limit active bone influences according to the lowest tier and inspect elbows, knees, shoulders, and backpack intersections at extreme poses.

Proposed feel targets: walk 2.0 m/s, run 4.0 m/s, acceleration approximately 10 m/s², braking approximately 14 m/s². Smooth input and visual facing separately so the body anticipates a direction change without delaying the gameplay response. Tune with real touch input; use a soft analog dead zone and never make animations wait for a full stick deflection.

#### Required animation manifest

| Group | Initial authored clips | Required detail |
|---|---|---|
| Idle | 3: neutral, breathing, inspect-device | Subtle asymmetry; no repetitive large gestures |
| Locomotion | 5: walk, run, backward step, left step, right step | Foot contacts match measured movement speed |
| Starts/stops | 4: walk start/stop, run start/stop | Responsive controller motion; smooth blends |
| Turning | 4: left/right 90°; left/right 180° | Only when movement demands a planted turn |
| Traversal | 3: step-over, short step-up, controlled descent | Used only on authored traversable geometry |
| Interactions | 4: press panel, pull lever, turn valve, calibrate device | Hand approaches, contact, action, release; sockets adapt reach |
| Objects | 3: pick up, place, push loop | Carry idle/walk reuse base clips with arm rig/mask |
| Time device | 3: raise, activate, recover | Gesture and VFX follow controller-owned timing |
| Story | 3: listen, discovery reaction, ending gesture | Small set reusable across dialogue beats |

The shipping slice allowance is 28–36 unique clips/variants; this manifest selects 32. Finish 16 essential clips first, within the 12–18-clip prototype range. These are a subset of the shipping clips, not extra assets. The later production envelope is 35–45 if approved interaction gaps require additions. Drone and mechanism clips are separate categories. Add clips when a visible interaction requires them; do not buy or count a large unused animation pack.

Use an Animator locomotion blend tree driven by actual controller velocity, a full-body action state machine, and a masked upper-body layer for light device use while walking. Additive breathing/head attention stays restrained. Hand IK aligns to authored interaction sockets; foot placement is a bounded correction, not a substitute for suitable terrain and clips. Solve each joint chain with one responsible system to prevent competing IK constraints.

Default movement is code-driven with in-place animation. Authored root motion is permitted for aligned interactions and short traversal, with the controller explicitly transferring movement ownership for that action. Project motion must not silently move through collision or make animation frame timing authoritative for puzzle success. Unity documents root-motion application and humanoid IK support; package-dependent rigging behavior is verified in the compatibility spike. [V4, V5]

Successful interactions follow an explicit sequence: reserve target, validate reach, align within a bounded distance, blend into action, commit the game command at a controller-owned scheduled point, release reservation, return control. The action controller owns timing and progression; animation events only signal presentation cues and cannot be the sole way to complete a puzzle action. Cancel before commitment without changing the puzzle. After commitment, complete or resume from a known state. Save data stores the logical result, never an arbitrary animation frame.

### Camera and framing

Default to a gently following, elevated third-person perspective camera. Initial tuning: approximately 50° vertical field of view, a 4–6 m follow distance, and a 2.5–3.5 m height offset. These are starting points; composition in the smallest room takes priority. Allow user-controlled orbit on desktop and touch drag on unused screen space; provide recenter and separate horizontal/vertical sensitivity.

Use camera collision against a dedicated obstruction layer. Thin foreground railings may fade instead of forcing an abrupt camera shove. Pull in quickly when obstructed and recover more slowly; test corners, doors, and stairs. Interaction inspection can blend to an authored close view, retaining a clear exit action. Cinemachine’s third-person follower supports obstacle avoidance, but the game must still select layers, pivots, damping, and room framing. [V6]

Camera shake is an additive, low-amplitude presentation effect. Expose a zero-to-full intensity setting. Motion blur and head bob are off by default; temporal effects must not obscure clues. Provide reduced-motion mode with a simple era fade, minimal camera movement, and no full-screen distortion. Story sequences are skippable and must restore the same valid gameplay camera/state when skipped.

### Environmental animation and physics presentation

Assign motion a purpose: communicate machinery state, guide attention, reveal history, or support ambient life. Essential motion includes lever travel, mechanical latches, elevator/platform movement, cable tension at action points, device rings, monitor updates, and era-specific fan rotation. Secondary motion includes cloth straps, vegetation, dust, and occasional drips. Pause or lower-frequency-update invisible ambient systems.

Use authored curves for machinery that establishes puzzle state. A moving platform follows a controlled path with clear start/end states; a door’s visual opening follows its actual clearance. Decorative hanging objects can use cheap procedural motion. Do not create a dynamic Rigidbody for every decorative prop.

Keep physical contact readable: eased object handling, small impact recoil, appropriate surface sounds, and visible weight when pushing. Use simple compound colliders for interactive items. Reserve continuous collision detection for fast or small objects that demonstrably need it. Freeze or sleep settled bodies, pool temporary debris, and reset an escaped puzzle item to a known recovery point. Carried items should use a controlled attachment or constrained target rather than unstable spring parameters that vary with frame rate.

The player controller, animation, and physics have separate responsibilities. Input requests an action; the motor resolves movement; presentation reflects the accepted movement. A physics-enabled prop uses the physics update, while camera and visual interpolation render smoothly. Time switching commits logical and collision changes atomically through the core game system. Visual effects cannot decide whether the player fits in the destination era.

### Rendering and quality tiers

URP is the shared rendering foundation. Start with Forward rendering and profile before adding more advanced paths. Prefer baked static lighting, a controlled real-time key light, baked reflections, modest post-processing, and intentional material design. Use SRP-compatible materials and inspect pass/draw-call cost in representative rooms. Unity’s guidance highlights render-texture traffic, extra passes, pixel count, and shadow settings as important profiling variables, particularly on mobile. [V1, V2]

Use the quality tiers and numeric budgets in Part 04 as the single project authority. Keep gameplay text and interaction cues at full output resolution even when the 3D scene is scaled.

Define quality assets in source control. Offer low/medium/high plus individual accessibility settings. Thermal scaling may reduce shadows, resolution, and ambient effects after sustained load; it must never remove the era indicator, puzzle beams, target highlight, or success feedback. Profile a release-like build for at least 20 minutes on the minimum phone, not a cool editor preview.

### Lighting, shadows, and era-specific bakes

Establish three lighting layers: baked structural illumination, the main dynamic key that grounds the player and movable objects, and decorative emissive surfaces with inexpensive local enhancement only where necessary. Emission does not by itself imply a free dynamic light. Maintain readable skin/clothing and interactables in both eras.

Use a single important shadowed light in the baseline scene. Bake wall fixtures and small practical lights. Avoid shadowed point lights on mobile because their shadow maps require multiple views. Profile soft-shadow quality, cascade count, maximum distance, and caster count together; excessive softness can be costly on mobile. [V3] Add contact and occlusion cues with sensible ambient shading, correctly placed probes, and close shadow settings before adding another full-screen effect.

Author the two eras as explicitly paired room content. Each gets its own static-lighting bake because different walls, debris, and openings change illumination. Keep a common room origin and consistent material/UV conventions. The lighting-load spike must demonstrate that every renderer keeps the correct lightmap index, scale/offset, reflection setup, and era ownership after repeated room loading.

Unity exposes lightmap and baked probe data, but this does not supply an automatic, seamless two-era lighting system. [V7] Author an `EraLightingProfile` per room/era and let the runtime own an explicit `EraLightingSnapshot`: baked lightmap arrays; renderer lightmap indices and scale/offset; probe data; reflection-probe settings; ambient/sky/fog settings; main-light settings; and the post-processing profile. Capture and validate the destination before committing, retain the previous snapshot, and restore it if any part fails. `SetActive` alone is never the lighting transition implementation.

For the production slice, author identical probe positions/layout for both eras and swap validated spherical-harmonic coefficients as part of the lighting snapshot; prove the mapping and lifecycle on the pinned engine version. A neutral shared probe field is an acceptable temporary prototype fallback only when clearly recorded as such. It must pass the final character-lighting review before being accepted for release. Do not load duplicate overlapping probe sets and assume that interpolation chooses the active era. Bind the lighting snapshot in the same transaction as the visible geometry and authoritative state.

One global LightingRegistry owns lightmap/probe bindings and renderer-index rebinding. In the slice, prefetch adjacent assets without activating the neighboring room scene; use a deliberate doorway transition between visible lighting chunks. Room activation/unloading and era shifts share a mutual-exclusion lock, so a preload cannot silently replace active global lighting. A later continuous-room implementation must merge renderer-to-lightmap mappings explicitly. Include rollback of global bindings in the transaction test.

### Signature time-switch effect

Target an initial 0.8–1.0 second transition with a clear rhythm: device anticipation, localized wave, world change, settling detail. An initial timing sheet might use 0–0.15 s anticipation, 0.15–0.35 s sweep, a commit at the obscured peak, and 0.35–0.85 s reveal/recovery. Timing is adjustable after input and readability tests.

Before playback, the gameplay system validates the safe anchor, destination occupancy, and current interaction state. Inactive-era collision checks use query-only proxies rather than the rendered world's active colliders. If invalid, show a small local device response and a readable reason; no world changes occur. For a valid switch, preload the destination resources, snapshot required state, restrict incompatible interactions, apply the prepared era, lighting snapshot and collision set privately at a transaction-controller-owned point, verify them, finalize the public state once, and then finish the reveal. The controller coordinates that point with the effect's obscured peak; an animation event cannot be its only trigger. Only the current room's two era roots are normally memory resident, while only the active era is rendered and simulated. Include both eras' geometry, textures, and lightmaps in the resident-memory measurement. The effect responds to success or rejection; it does not own the transaction.

Baseline visuals use a device ring, mesh-based sweep, a short color/contrast shift, sparse dust, and an era sound crossfade. Avoid rendering two complete worlds simultaneously on the baseline tier. Desktop may add limited ghost outlines, localized distortion, and extra particles if measured budgets allow. Keep the shared baseline effects authored with the built-in Particle System and mesh shaders; Unity distinguishes that system from compute-dependent VFX Graph, so GPU-only effects must have an equivalent portable presentation. [V8]

Pooling and warm-up must remove first-use shader/effect hitches. Repeated switches cannot accumulate particles, leaked materials, duplicate ambience, or stale lights. Reduced-motion mode preserves the exact same game timing and outcome with a simple short fade and clear era label.

### Motion graphics, sound, and haptics

The interface uses one restrained motion language: 120–180 ms button/selection responses, 180–250 ms panels, and 300–500 ms objective completion. These are design starting points. Use easing with a fast response and gentle settle. Avoid continuously moving HUD decoration. The journal preserves scroll position and selection, supports keyboard/controller navigation, and respects safe areas and text scale.

Every consequential action has visual and audio confirmation: hover/focus, accepted input, unavailable action, item acquired, mechanism starts, mechanism completes, era changes, objective updates, and save completes. Hide the save indicator when inactive. Interaction feedback must occur immediately even if a longer action animation follows.

Create mixer groups for master, music, dialogue, ambience, effects, and interface. Each room has past/present ambience layers with authored crossfades. Use spatial one-shots for machines, contact sounds keyed by surface/material, and light variations to avoid repetition. Music uses a small number of stems for exploration, discovery, and puzzle completion; puzzle sounds must remain intelligible above music. Provide subtitles with speaker labels and separate volume controls. Haptic cues are brief, optional, platform-qualified, and always paired with visible/audio feedback.

### ORI: animation and companion behavior

ORI is part of the visual identity even when conversational AI is disabled. Its baseline state machine is Follow, Perch, Inspect, Point, Acknowledge, Wait, Transition and Recover. It follows room-authored waypoints/perches with damped motion and obstacle checks. It cannot push Mira, block an interaction ray or cover a required clue.

Animate a small controlled vertical hover, banking into turns, lens attention, retractable panels and readable light segments. Use acceleration and settling so it feels like a small physical machine. Give each state a clear silhouette rather than relying on color. When asked for a hint, it can turn toward the relevant region only if that location is an approved hint at the requested level.

If the drone loses its route, send it to an authored visible perch through a safe path; a hidden recovery relocation is allowed only when it cannot be observed and never changes gameplay. During an era shift its animation is owned by the transition coordinator. Rejoining after room load restores one drone instance; it must not create duplicates.

### Art, animation and effect production inventory

The accompanying asset manifest lists proposed assets and completion requirements. Establish a minimum shipping animation set of approximately 28–36 player clips or authored variants, including the interactions actually used in the slice; allow 35–45 as the full production envelope if visible needs justify it. The first motion prototype can use 12–18 essentials. ORI and mechanism clips are counted separately.

#### Proposed essential player animation coverage

| Category | Examples | Completion rule |
| --- | --- | --- |
| Idle/attention | Relaxed idle, device check, head attention | Small natural movement; no camera-facing or repetitive large gesture |
| Locomotion | Walk/run, starts/stops, short side/back steps, planted turns | Feet match achieved speed; transitions respond quickly |
| Actions | Press, lever pull, valve rotate, selector turn, scan/inspect | Valid approach/contact/release and cancellation |
| Traversal | Step-over, short climb, controlled descent | Collision sweep, bounded root-motion ownership and stable landing |
| Time device | Raise, activation, settle, unavailable response | Safe timing and support for reduced-motion presentation |
| Narrative | Listen, react, ending acknowledgement | Reusable, skippable and consistent with gameplay pose |

For each final clip, record its rig version, loop status, motion owner, contact markers, root displacement, allowed blend windows, interaction socket assumptions and audio/VFX event labels. A clip can be reused with an additive pose or a mirrored authored variant only after hand/foot contacts have been checked.

#### Signature effects inventory

| Effect | Trigger | Baseline implementation | Review |
| --- | --- | --- | --- |
| Anchor readiness | Player enters eligible region | Emissive ring and icon | Readable in both eras and reduced-motion mode |
| Time activation | Accepted request | Device segments, small pulse, short gesture | Immediate local response |
| Era sweep | Prepared safe transition | Mesh sweep and restrained screen treatment | Hides the state swap without obscuring the new objective |
| Temporal residue | Completed transition | Pooled dust/glints with short lifetime | No accumulation after repeated use |
| Mechanism engagement | Committed lever/brake/valve action | Brief local particles and mesh recoil | Synchronizes with contact sound and actual state |
| Irrigation flow | Valve state true | Flow mesh, droplets and localized sound | Clearly follows the selected route |
| Mature bridge reveal | Target present state activated | Authored mesh reveal and leaf motion | Collider and visible route agree at resume |
| Core stabilization | Final command accepted | Ring alignment, stable beams, lighting/audio change | Skipping produces the same completed state |
| Unavailable action | Rejected input | Small local indicator with reason | Does not mimic a successful operation |

Budget effects by screen coverage, active count and lifetime. Test the largest combined event: player activation, era sweep, room dust, shadowed character and journal notification. A single isolated effect benchmark is insufficient.

## 04 / Performance and quality budgets

### Proposed performance contract

These are **starting budgets and acceptance targets**, not measured results or universal device guarantees. The first room establishes whether they are attainable. Choose actual test devices, log their OS/driver versions, and adjust the minimum-supported-device list before content production.

#### Initial quality tiers

| Setting | Mobile Low / Web Lite starting point | Mobile Balanced | Desktop High |
| --- | --- | --- | --- |
| Target frame rate | Sustained 30 fps | Sustained 30 fps; optional 60 only when measured | Sustained 60 fps |
| Internal 3D resolution | About 720p equivalent; scalable | About 900p equivalent; scalable | 1920 × 1080 baseline; scalable |
| UI rendering | Native-resolution readable text | Native-resolution readable text | Native-resolution readable text |
| Visible scene geometry budget | About 150k–250k triangles | About 250k–450k triangles | About 0.7m–1.2m triangles |
| Total reported rendering batches target | Under 150 | Under 220 | Under 500 |
| Main shadow atlas starting size | 1024 | 2048 | 4096 |
| Main shadow cascades | 1 | 2 | 2, increase to 4 only if useful |
| Extra shadow-casting lights | 0 | 0 by default | Up to 2 tightly bounded spots |
| Contact grounding | Baked ambient detail plus real main shadow | Same; optional measured AO | Screen-space AO if measured affordable |
| Reflections | Authored reflection probes | Authored reflection probes | Higher-resolution probes |
| Atmospheric depth | Fog/material treatment and sparse particles | More local particles and mesh shafts | Denser authored effects within overdraw budget |
| Bloom | Low-resolution subtle effect | Subtle effect | Higher-quality subtle effect |
| Motion blur | Off by default | Off by default | Optional and independently adjustable |
| Decorative active rigidbodies | About 8 | About 16 | About 32 |
| Lightmap texture memory starting cap | 32 MiB across resident data | 64 MiB across resident data | 192 MiB across resident data |
| All resident texture memory starting cap | 128 MiB | 256 MiB | 768 MiB |

Triangle and batch counts are useful monitoring signals, not a sufficient performance model. Transparency overdraw, skinning, shader complexity, shadow passes, texture residency, post effects, resolution and CPU work can dominate. Measure actual CPU and GPU frame times.

The web tier needs an additional independent memory/download gate. A native phone memory result cannot be copied into a browser promise. Use an initial compressed download target below 40 MB for a single-room web preview, then validate whether the intended content and hosting behavior achieve it. Stream additional optional content through the content loader.

#### Profiling and release thresholds

- Record a fixed ten-minute route containing all rooms, the busiest view, repeated shifts, all mechanisms and the ending. Record a further twenty-minute warmed-device/thermal run on each mobile baseline.
- Initial frametime goals: 95th percentile at or below 16.7 ms for the desktop 60 fps tier, and at or below 33.3 ms for the mobile 30 fps tier. Record CPU and GPU captures independently and keep headroom rather than consuming the whole interval.
- Proposed 99th-percentile goal: below twice the tier's frame budget during ordinary play. Investigate each visible hitch; exclude only explicit, clearly presented loading boundaries from gameplay measurements.
- Preload a destination era before enabling its shift prompt. A slow load leaves the player in the current world and displays an honest loading state.
- Avoid synchronous scene loading, large allocations and on-demand shader compilation during a visible transition. Warm the particular materials/effects needed for the first shift.
- Log Unity tracked memory and platform process memory separately. Initial process-memory envelopes: approximately 1.0–1.2 GB for a lower-memory native mobile build, 1.5 GB for a balanced build, and 3 GB for desktop. Treat OS termination or sustained thermal degradation as a failure even below these envelopes.
- Baseline device targets are provisional: at least one lower-memory Android, one midrange Android, one recent Android, an older iPhone selected for support, a recent iPhone, Windows integrated/discrete graphics, and Apple-silicon macOS. Actual advertised minimum hardware follows evidence.
- Provide manual quality controls and a conservative automatic default. A performance scaler can lower render scale, shadow distance, decorative particles and nonessential animation update rates. Keep clue visibility, interaction prompts, collision, puzzle timings and character control consistent.

## 05 / Runtime architecture and state safety

### Runtime principles

The game maintains one canonical story and puzzle state. Rendering, animation, audio, and physics display that state. A door does not become logically unlocked because its animation happened to reach a particular frame. An interaction command validates the unlock, changes canonical state once, and asks the presentation to play the result. Loading a save can apply the completed visual state immediately.

Three layers make this practical:

1. **Domain:** plain C# values and rules; stable IDs, facts, inventory ownership, puzzle conditions, and directed consequences. No scene objects, networking, clocks, or random physics values.
2. **Application:** coordinates interaction, room loading, shifts, saves, and companion requests through interfaces. It validates command order and state revision.
3. **Unity adapters and presentation:** input, character motor, colliders, animation, lighting, VFX, UI, sound, storage, and HTTP.

Input becomes an intent such as Interact, ShiftEra, Inspect, or RequestHint. The application validates proximity and current mode, sends a command to the domain, and projects accepted results into the scene. State mutations run through one command queue; callbacks cannot mutate puzzle facts independently. Cosmetic events can be broadcast, but canonical decisions have explicit owners.

Physics must feel believable without deciding the story through fragile floating-point positions. NVIDIA documents determinism limits across platforms and strict conditions even on a given platform. Our inference is to make critical puzzle outcomes discrete and reproducible, while treating free-body motion as local presentation. [A1] Start with a fixed physics timestep, initially 0.02 seconds for the prototype, then profile it; Unity recommends a fixed step for manually driven simulation. Normal automatic physics is sufficient for this slice. [A2]

### Authoritative puzzle and object model

The four puzzles share the same command and consequence machinery:

| Room/puzzle | Canonical authored state | Result projected into the present |
|---|---|---|
| R01 Archive Lobby / P01 Service Shutter | Past latch interaction commits P01.ServiceShutterRaised=true | Present shutter uses its raised, traversable state |
| R02 Maintenance Gallery / P02 Parked Lift | P02.LiftDock=ServiceBridge and P02.BrakeLocked=true | Present lift wreck uses its stable crossing pose |
| R03 Botanical Lab / P03 Living Bridge | P03.IrrigationRoute=Trellis and P03.FlowEnabled=true | Present root bridge uses an authored grown variant |
| R04 Chronal Core / P04 Final Calibration | P04.PowerIndex=2, P04.CoolantIndex=3, P04.PhaseIndex=1, plus the three earlier solved flags | Validated interaction commits CoreStabilized=true and the ending state |

Serialized keys come from the shared gameplay/content registry. Completing P01–P03 automatically records the required calibration clues. Each command has a unique command ID, expected state revision, target object ID, and bounded action payload. Repeated delivery is idempotent. Invalid or stale commands return a typed reason rather than applying a partial change.

Each fact is either reversible configuration or irreversible progress. Turning a valve before solving a puzzle changes configuration; completing the approved solution records a durable completion fact. In this slice, solved controls cannot remove the sole completed route. Reset restores only the current unsolved puzzle's entry snapshot and safe anchor; revisiting a solved room does not reset it. The engine must not infer durability from an animation.

Consequences form a validated directed graph: past settings produce present variants. A rule has prerequisites, an output fact or object variant, and a deterministic priority. Cycles, conflicting writers, missing IDs, and unreachable required states fail content validation. Decorative random seeds never influence this graph.

Object categories:

| Category | Ownership and travel rule | Persistence |
|---|---|---|
| Era-local decoration | Exists only in its era; cannot enter inventory | Usually reset on room load |
| Era-local interactive prop | Manipulated in place; uses discrete slots or settings | Store slot/settings, not transient velocities |
| Causal pair | Two era representations share one lineage ID; each representation has its own object ID | Store the causal source and derived-state version |
| Chronal inventory item | Explicitly marked to travel with the player; one logical instance | Store item ID and owner/container |
| Clue/journal record | Knowledge travels with the player | Store discovered clue IDs |

The slice permits era shifts only at authored anchors. Shift anchors require the player to be grounded and outside an ongoing interaction; shifting while riding a lift is unavailable. Hand-carried world objects must be placed before shifting. The chronal device and journal are permanent equipment; puzzle components remain installed or era-local unless the content registry explicitly grants travel.

Rigidbodies can make debris or loose props react naturally. Critical mechanisms use kinematic motion toward authored endpoints, with collision checks and a settled-state confirmation. Use generous socket capture, a visible target preview, a short stable-contact window, and a reset path. Never require a loose object to rest at an exact floating-point coordinate to finish a puzzle.

### Era shifts are transactions

The central technical risk is changing geometry around the player while keeping movement, lighting, sound, persistence, and puzzle facts synchronized. Implement an explicit shift state machine with one commit point:

**Available → Preparing → Preflight → Transitioning → ApplyCandidate → Verify → Finalize → Resume.** Any failure before Finalize enters Rollback, restoring the last safe source state. Finalize is the only externally observable commit.

1. **Accept the request.** Confirm the player is at a valid source anchor, the target era exists, content is ready, and no shift/doorway/cinematic transaction is active. Debounce repeated touch, keyboard, and controller input.
2. **Capture a recovery record.** Retain the source era, anchor, canonical revision, presentation profile, active collider set, and safe prop-slot states. Keep the source assets resident until success.
3. **Lock gameplay.** Suspend the motor, critical prop interaction, and command acceptance. Transition graphics and UI use a presentation clock so they can continue while gameplay is locked.
4. **Build target state.** Evaluate consequences into a temporary target snapshot without publishing it. Position target collision proxies from that snapshot.
5. **Preflight the destination.** Query the player capsule and an arrival sweep at the paired target anchor; test ground support, slope, headroom, and hazard volumes. Include shared geometry and target obstacles, exclude the player's own collider and decorative triggers. Unity capsule-overlap queries support layer filtering. [A3]
6. **Start presentation.** Play the approved transition and preloaded sound. Cancellation before finalization restores the source immediately. A shortened accessibility transition uses the same transaction.
7. **Apply the private candidate at a controlled gameplay boundary.** Disable old interaction/collider participation, set the target geometry and lighting bindings, place the character at the paired anchor, and activate target colliders. The candidate state stays private to the transaction; GameStateStore still exposes the last finalized revision. Suppress gameplay callbacks, outbound events, saves, and new companion requests during this step. Transform changes must be synchronized before dependent queries; Unity specifically documents manual synchronization for this situation. [A4]
8. **Verify, finalize, and resume.** Recheck occupancy/support and critical state invariants before another simulation step. If successful, atomically replace the public state/revision, flush one buffered EraChanged event, then reenable movement and request a checkpoint. Release unneeded source-only resources according to the room policy. An interruption after finalization restores the finalized target and skips unfinished presentation rather than rolling back published progress.
9. **Rollback before finalization.** Reapply the recovery record and source pose, discard buffered events, stop target presentation, clear the lock, and show a concise in-world reason. The public state/revision never changed. Do not charge a battery, consume an item, or advance a puzzle.

**Target-collider implementation:** keep generated, lightweight collision proxies on a query-only layer with no physical collision pairs, under an independently active validation root. They remain enabled when their era's visual root is hidden. Derive them from the same authored collision definitions as real geometry and validate parity in the editor. Deactivating an entire era root and querying its now-disabled colliders would incorrectly report a clear destination. Only current-room target proxies need to be resident. Blocking-geometry queries ignore decorative triggers; hazard validation uses a separate explicit trigger-aware query so hazards cannot be accidentally filtered out.

The v1 arrival is always the paired safe anchor. A blocked anchor denies the shift; it never searches for an arbitrary nearby position that might bypass a puzzle. This makes level authoring and player expectations consistent.

Save writes are suppressed during Preparing through Verify. On app suspension, cancel to source before finalization or preserve the finalized target afterward; recovery logic always has a last stable checkpoint. Do not serialize half-swapped collider or renderer states. Gameplay correctness must not depend on an Animator event arriving exactly once: a transaction owner schedules candidate application and finalization and handles interruption, while animation events only align effects.

If the process is killed during the transition, the last completed on-disk checkpoint remains authoritative. On an orderly suspension, the coordinator resolves to a stable source or verified target before queuing a new checkpoint. It must not claim to serialize transient engine state safely during a half-applied swap.


```mermaid
flowchart TD
  R["Request at safe anchor"] --> P["Prepare target and recovery snapshot"]
  P --> C{"Destination valid?"}
  C -->|No| B["Restore source and explain"]
  C -->|Yes| T["Mask and provisionally swap"]
  T --> V{"Postflight valid?"}
  V -->|No| B
  V -->|Yes| F["Finalize and publish once"]
  F --> S["Checkpoint and resume"]
```


### Scenes, lighting, and content lifetime

Use one persistent bootstrap/service scene, a frontend scene, and additive room scenes. Unity recommends asynchronous scene loading to reduce loading interruptions. [A5]

Each room contains shared structural geometry, Past and Present visual sets, per-era actual collision sets, target-query proxies, safe anchors, interaction bindings, room audio, and two EraLightingProfiles. The runtime keeps both era variants of the current room resident, but only the active era renders and participates in normal physics. Consequently, memory budgets must count both sets of textures/lightmaps even when only one is visible.

Prefetch the next room's asset dependencies near a doorway only when measured memory headroom permits; keep neighboring room scenes unactivated in the slice. At a low-memory boundary, use a designed doorway/loading transition, checkpoint, unload the previous room, and then load the next. Do not keep all rooms and both eras resident by default.

EraLightingProfile explicitly binds the tested lightmap assignment, reflection data, environment/sky settings, active lights, and post-processing profile. A global LightingRegistry owns lightmap/probe tables and renderer index rebinding; a room cannot independently overwrite shared lighting arrays while another room loads. Room activation/unloading and era shifting are mutually exclusive transactions. Toggling a mesh root is not a lighting system. The rendering spike must demonstrate correct baked-light mapping for both eras before detailed art production.

For the first graybox, asynchronous built-in scene loading is enough. Introduce Addressables before final art when asset residency needs it, behind IRoomLoader so gameplay code does not change. Give each load handle one owning scope. Use the matching scene-unload or asset-release operation; audit counts on repeated room transitions. Unity's Addressables documentation explains that reference counts and bundle lifetimes both affect actual memory release. [A6] Include both era sets, shared dependencies, and preload peaks in measured residency reports.

Localize all player-facing text through stable text keys. Asset IDs, puzzle IDs, and localization keys must survive renaming files. A RoomDefinition references its ID registry, puzzle definitions, scene/content address, era profiles, safe anchors, hint deck, and expected dependencies.

### Central contracts

| Contract | Responsibility and important rule |
|---|---|
| GameStateStore | Own current immutable/controlled state and revision; only accepted commands replace it |
| PuzzleEngine | Evaluate a bounded command against a snapshot; produce result plus domain events |
| CausalityResolver | Evaluate directed rules in a stable order; report conflicting outputs |
| InteractionCoordinator | Own approach, alignment, interaction timing, commit-once, and cancellation |
| EraShiftCoordinator | Own the transaction and lock; no shader or input script changes eras independently |
| ITargetSpaceValidator | Query arrival capsule, sweep, support, and hazards for a prepared target |
| RoomStateProjector | Apply a canonical snapshot to registered scene views; safe to call repeatedly |
| CharacterMotor | Own movement/collision; animation receives velocity and grounded state |
| IRoomLoader | Load/unload a scoped room asynchronously, exposing explicit readiness/failure |
| ISaveStore | Validate, write, recover, migrate, and read checkpoints through platform storage |
| ICompanionGateway | Request a bounded reply; cancellation and timeout cannot block gameplay |
| IPlatformServices | Save paths, lifecycle, input capabilities, haptics, and build-specific behavior |

ScriptableObjects are authored definitions, not the runtime save database. Unity documents that authored asset data is usable in builds but saving edited ScriptableObject assets is an editor workflow. [A8] Runtime data uses ordinary DTOs and explicit serializers. Prefer typed fields and arrays over arbitrary object graphs or reflection-heavy polymorphism, and validate serialization in actual AOT builds.

### Saves, recovery, and migration

Assign stable logical IDs at authoring time. Do not use Unity instance IDs, hierarchy paths, or filenames as save identity. Duplicated objects receive new IDs; paired era objects share a lineage ID, not an instance ID.

Illustrative save envelope:

```json
{
  "schemaVersion": 1,
  "contentVersion": "slice-01",
  "revision": 42,
  "roomId": "R02",
  "era": "Present",
  "checkpointId": "R02_Exit",
  "completedPuzzleIds": ["P01", "P02"],
  "facts": [
    {"id": "P01.ServiceShutterRaised", "kind": "bool", "value": "true"},
    {"id": "P02.LiftDock", "kind": "enum", "value": "ServiceBridge"},
    {"id": "P02.BrakeLocked", "kind": "bool", "value": "true"}
  ],
  "inventoryItemIds": [],
  "seenClueIds": ["P01_CalibrationClue", "P02_CalibrationClue"],
  "checksum": "computed-over-the-canonical-payload"
}
```

This illustrates the contract; production IDs must match the shared content registry. Use a discriminated, validated fact value in code rather than trusting arbitrary strings.

Checkpoint after completed puzzles, verified shifts, doorway arrivals, and stable pause/background points. Resume at a safe anchor; restore critical props from authored slots. A cosmetic rolling bottle need not resume its precise angular velocity.

Native writes create a complete temporary file, flush/validate it, preserve a previous valid backup, then replace the active checkpoint through a tested platform adapter. Retain a short rotating checkpoint history. Checksums detect accidental corruption; they are not anti-tamper security. If write or storage access fails, keep progress in memory and explain that saving failed.

Version both schema and content. Apply explicit migration steps to a copy; validate IDs, enums, uniqueness, and puzzle invariants before accepting it. Unknown newer schemas get a clear recovery path and must not overwrite the original. Keep settings separate from world progress so device graphics/input choices do not contaminate shared save content.

Unity provides persistentDataPath per platform; on the web it points into browser IndexedDB-backed storage. [A9] The browser adapter must await a successful persistence operation before displaying “saved,” test reload/private-mode/quota failures, and provide a save export/import option if web is promoted beyond a demo. Cross-platform availability does not automatically implement account-based cloud saves; that requires a separately specified synchronization and conflict policy.

### AI companion service

The whole game and authored hint ladder must work offline. AI is a conversational interface over approved knowledge.

For v1, send a bounded request containing request ID, content version, state revision, room/era/puzzle ID, discovered clue IDs, allowed hint level, and a short question. The server validates the schema and recomputes the permitted hint set from the shipped content rules. The model selects a permitted hint ID or conversational intent. The client renders the corresponding localized authored text. This retains free-form questions while making essential hints reliable.

Free-generated flavor dialogue can be a later option, but it must not change facts, grant items, complete puzzles, or supply mandatory clues. Treat user text and model output as untrusted data; reject unknown IDs, oversized replies, invalid JSON, requests to reveal unavailable clues, and any executable instruction. A text prompt alone is not the enforcement layer.

Example response contract: requestId, stateRevision, replyKind, hintId, textKey, and optional bounded emotion cue. Revalidate both the active request ID/generation and returned state revision; discard responses for a room or puzzle the player has already left. Only one request is active per player. Proposed UX target: show local feedback immediately and return an authored fallback after a four-second timeout. Invalidate that request before aborting it, and ignore any late completion, even if its world revision still matches. That is an experience target, not a provider latency promise.

Keep provider keys in the service secret store, never in Unity assets, mobile binaries, or web JavaScript. Use HTTPS, short-lived session tokens, per-session and IP request limits, bounded token/output budgets, and a circuit breaker. Log request IDs, durations, status, and selected hint IDs; avoid raw questions by default. Record optional diagnostics only with an explicit user-facing choice. No microphone permission is needed for the initial typed/suggested-question version.

The client uses a portable HTTP adapter; UnityWebRequest supports Unity's web-server interaction workflow. [A10] Browser networking also requires correctly configured server CORS and differs from native socket access. [A11] Keep API policy, provider adapters, and content contracts in the optional Services/Companion project. A model-provider change should not change game rules.

Implement the response deadline with unscaled player-loop time, a coroutine or a tested Awaitable adapter. At the deadline, abort or ignore the request and render the authored fallback. Do not rely on timer-based `CancellationTokenSource.CancelAfter` in the web adapter; the selected Unity web documentation identifies managed timer limitations. [A13]

### Platform and delivery constraints

Windows/Android builds are produced from the first playable room. Add iOS/macOS validation before art and plugin decisions become expensive. Unity iOS deployment first produces an Xcode project, then builds through Xcode; local iOS builds therefore require macOS, with cloud build alternatives available. Signing and distribution credentials belong in CI secret storage. [S04]

The optional Web build uses the same rules and content registry, with a reduced quality profile and browser-specific storage/network/input adapters. Unity documents restrictions around browser filesystem APIs and C# threading, so the core implementation must not rely on native background threads or direct sockets. Timer-based cancellation timeouts also need a replacement: drive the companion deadline from an unscaled player-loop/coroutine clock, invalidate the request, abort it explicitly, and ignore late completion. Do not depend on CancelAfter or timer-based CancellationTokenSource constructors. Unity's web documentation also states that web physics can differ from Editor/native results. [A13] Verify the actual selected editor/package/browser combination; native success does not certify a browser build.

Build profiles record platform, architecture, graphics API, scripting backend, stripping level, quality profile, content catalog, and configuration hash. Every release artifact carries a build ID and version. CI runs domain/content validation first, then builds selected targets, records size/warnings, and retains test reports. Signing/publishing remains a separately controlled release operation.

### Movement, physics and interaction configuration

#### Starting motor configuration

These are tuning starting points in a meter-scale world, to adjust in the reference room: a roughly 1.75 m tall character capsule, 0.30 m radius, walk speed 2.0 m/s, run speed 4.0 m/s, 10 m/s² acceleration, 14 m/s² braking, 0.25 m step capability, and an approximately 45-degree maximum walkable slope. Use a stable grounded test and controller collision rather than assuming the animation's feet prove contact. Standard gravity is approximately 9.81 m/s²; short authored traversals may use a validated motion curve.

The initial character motor uses a capsule-based kinematic controller. Input is sampled for the appropriate frame, movement owns the collision-resolved position, and animation reads achieved velocity. Decorative rigidbodies use fixed-step simulation; interpolated presentation and a late camera update prevent visual jitter. The prototype physics step is 0.02 seconds, subject to profiling. Do not change puzzle validity according to rendering frame rate.

#### Collision and query policy

| Layer/category | Participates in physical collision with | Query use |
| --- | --- | --- |
| SharedWorld | Player and active props | Movement, camera obstruction where appropriate, destination checks |
| ActiveEraWorld | Player and active props | Same, only for the active era |
| Player | World and selected props | Interaction range and authored traversal validation |
| PuzzleMechanism | Player/props according to the specific mechanism | Mechanism clearance and reachability |
| Decoration | World; player only if it improves the interaction | Cosmetic hit feedback; never a required solution condition |
| InteractionTrigger | No blocking collision | Focus and proximity; excluded from destination overlap rejection |
| TargetEraProxy | No physical collision pairs | Explicit target-era occupancy, support and hazard validation |
| CameraObstruction | As defined for the world asset | Camera cast; excludes tiny decorative movement |

Create and validate a collision matrix as project data. Query masks must distinguish the active target room from inactive neighbors. Include dynamic blocking props when validating a target, and ignore the player's own capsule. A proxy must follow its authored mechanism state before preflight. Keep the query layer enabled even when an era's visuals are hidden.

#### Physics behavior by object type

- **Doors/shutters:** Controlled motion with obstruction detection. Stop or reverse before trapping the player. The durable unlocked/open condition is a game fact; the visible angle follows it.
- **Lift/platform:** Kinematic path between authored docks. In the slice it is locked before becoming the present-day crossing; the player never has to solve frame-sensitive riding physics.
- **Valve/control knob:** A constrained interaction with named detents. Touch dragging or a button cycle produces the same bounded command.
- **Pickups:** Use an authored grip socket and controlled placement. If carrying a world object, reject a shift until it is placed. Required clues are recorded knowledge, not fragile dropped objects.
- **Small debris:** Dynamic within a capped pool; use simple colliders and sleep settled bodies. Reset out-of-bounds items that matter for presentation.
- **Water:** Authored flow meshes, UV animation and particles. Irrigation state controls the effect and clue; a fluid simulator is unnecessary for the required puzzle.
- **Plant bridge:** A prepared mesh/collider state selected by the causal rule. Growth reveal animation finishes at the same traversable endpoint on every target.

Select continuous collision detection only for objects that tunnel during measured tests. Treat mass, friction and damping as an artistic physics profile per material/object class. Validate each profile against the same push/release/impact test scene. Preserve generous tolerances and recovery paths.

## 06 / Repository and content structure

### Proposed repository structure

These are proposed paths relative to the future repository; they are not claims that game implementation files already exist.

```text
Timefold/
  README.md
  Docs/
    GameDesign.md
    ArtAndMotionBible.md
    Architecture.md
    PuzzleSpecifications/
    Decisions/
    QA/
    Release/
  Game/
    Assets/_Timefold/
      Scenes/
        Boot.unity
        Frontend.unity
        Persistent.unity
        Rooms/R01_ArchiveLobby.unity
        Rooms/R02_MaintenanceGallery.unity
        Rooms/R03_BotanicalLab.unity
        Rooms/R04_ChronalCore.unity
        Development/
      Runtime/
        Domain/
          State/
          Commands/
          Puzzles/
          Causality/
          Inventory/
        Application/
          Interactions/
          EraShift/
          Sessions/
          Ports/
        UnityAdapters/
          Input/
          Character/
          Physics/
          Rooms/
        Presentation/
          Animation/
          Camera/
          Lighting/
          VFX/
          Audio/
          UI/
        Infrastructure/
          Persistence/
          Companion/
          ContentLoading/
          Platform/
        Bootstrap/
      Content/
        Rooms/
        PuzzleDefinitions/
        CausalRules/
        ObjectRegistry/
        Hints/
        Localization/
        QualityProfiles/
      Prefabs/
      Art/Characters/
      Art/Environment/
      Art/Props/
      Art/Materials/
      Art/Textures/
      Animations/
      Shaders/
      VFX/
      Lighting/
      Audio/
      UI/
      Editor/
      Tests/EditMode/
      Tests/PlayMode/
      Tests/Performance/
    Packages/manifest.json
    Packages/packages-lock.json
    ProjectSettings/
  SourceAssets/
    Characters/
    Environment/
    Animation/
    Audio/
  Services/Companion/
    src/routes/
    src/contracts/
    src/policy/
    src/providers/
    src/observability/
    tests/
    config/.env.example
  Tools/
    ContentValidation/
    AssetAudit/
    Build/
  Licenses/AssetRegister.csv
```

Use visible metadata files and text asset serialization; retain Unity .meta files. Store large source art/audio in appropriately managed large-file storage. Exclude generated Library, Temp, Obj, build output, credentials, and local caches. Lock editor/package versions and record every plugin's purpose, owner, version, platform support, and license.

Assembly boundaries:

| Assembly | Allowed project dependencies | Responsibility |
|---|---|---|
| Timefold.Domain | None; no engine references | Pure state, rules, IDs, outcomes |
| Timefold.Application | Domain | Use cases and port interfaces |
| Timefold.UnityAdapters | Application, Domain | Input, motor, collision, scene bindings |
| Timefold.Presentation | Application, Domain | Animation, camera, VFX, audio, UI |
| Timefold.Infrastructure | Application, Domain | Saves, HTTP, content loading, platform adapters |
| Timefold.Bootstrap | All runtime assemblies | Composition and dependency injection |
| Timefold.Editor | Relevant runtime assemblies; editor only | ID, content, collider, and build validators |
| Timefold.Tests.* | Assemblies under test | Separate edit/play/performance checks |

Keep dependency direction explicit and prohibit assembly cycles. Editor code gets its own editor-only assembly definition. Unity's assembly documentation describes folder-based assembly ownership and reference constraints. [A7]

### Initial content inventory

Treat this as a procurement and workload estimate, to reconcile with the visual team's clip and asset manifest.

| Content group | Proposed slice inventory |
|---|---|
| Environments | Four base rooms, eight era dressings, four short connectors/thresholds |
| Reusable architecture | Approximately 15–25 modular wall, floor, ceiling, door, railing, and pipe pieces |
| Props | Approximately 25–40 reusable props and 8–12 hero interactive assemblies |
| Characters | One player, one floating caretaker; no crowd system |
| Gameplay content | Four main puzzles, eight to twelve inspectable clues, four journals/room entries, three hint levels per puzzle |
| Motion | Player locomotion/interactions/traversal plus separate mechanism and drone clips; final count owned by animation manifest |
| Sound | Distinct footsteps/material responses, interaction layers, machinery states, era ambiences, puzzle success/failure cues, and ending music |
| Narrative | Approximately 25–40 short optional spoken lines, with complete text equivalents |
| Interface | Title, pause, settings, controls, HUD, journal, hint, inspection, save feedback, credits, and replay flows |

Each asset receives an owner, source/license record, import settings, scale, pivot convention, collision decision, quality-tier decision, and acceptance status. A hero prop is complete only when art, collision, interaction, motion, sound, state persistence, and era behavior are integrated.

## 07 / Implementation plan

### Delivery plan, staffing, and estimates

**Planning assumption:** Three experienced core contributors covering Unity/gameplay engineering, technical art/animation, and design/content integration, plus fractional audio and QA support. The requested high animation and visual polish needs revision time as well as initial implementation. Budget approximately **16–24 weeks for the polished slice**; use the 24-week window below as a conservative planning baseline that includes integration and reserve. Asset reuse and existing expertise can shorten it, while custom character/art production can extend it. These are estimates, not delivery promises.

For a similarly polished multi-platform slice, initially allow roughly **9–15 months for an experienced solo developer**, or **12–24 months or more for a beginner learning the tools**, depending on available hours, asset reuse and device access. A Chapter 1 expansion can add approximately **12–20 weeks** for the small experienced team after slice acceptance. Replace these estimates with measured throughput after the first reference-quality room.

| Stage | Indicative window | Output and exit condition |
| --- | --- | --- |
| A. Decisions and platform proof | Weeks 1–2 | Scope/device matrix, pinned versions, PC/Android builds, iOS build route, two-era lighting/physics proof |
| B. Graybox, input and movement | Weeks 2–4 | All rooms traversable; comfortable keyboard/controller/touch controls and camera |
| C. Causality, transitions and saves | Weeks 3–6 | One complete puzzle with safe shifting, rollback, reset and checkpoint recovery |
| D. Complete playable loop | Weeks 5–8 | Four puzzles, journal, authored hints, final calibration, ending and replay work |
| E. Reference room and art production | Weeks 5–12 | One room passes the target visual/motion/device standard; approved modular asset pipeline |
| F. Full motion, effects and audio integration | Weeks 9–16 | Every room meets the reference standard; no missing contact, collision, sound or state feedback |
| G. Device, accessibility and player testing | Weeks 15–20 | Sustained frame-time/thermal results, touch UI, lifecycle recovery, new-player puzzle tests |
| H. Release candidate, defects and reserve | Weeks 21–24 | Clean reproducible builds, distribution rehearsal, save migrations, final polish and documented handoff |

These windows overlap intentionally. Art begins after a room's layout and interaction contract stabilize. The full greybox ending is required before multiplying expensive final assets. A failed gate changes the estimate or the chosen implementation; it does not disappear because the calendar reaches the next row.

### Prioritized implementation backlog

P0 is necessary for an accepted slice. P1 increases polish or optional AI value after P0 is reliable. The browser build and chapter expansion are separately gated.

| ID | Priority | Work item | Depends on | Acceptance evidence |
|---|---|---|---|---|
| G01 | P0 | Lock targets, devices, scope, package versions | None | Written configuration and reproducible blank builds |
| G02 | P0 | Graybox four rooms and anchors | G01 | Complete walkthrough; both eras fit camera and movement |
| G03 | P0 | Input actions and device layouts | G01 | Every required action works on keyboard, controller, and touch |
| G04 | P0 | Character movement and camera | G02,G03 | Traversal route completes comfortably; camera avoids room occlusion |
| G05 | P0 | Interaction focus and commit contract | G04 | Select, approach, cancel, commit, and retry behave consistently |
| G06 | P0 | Canonical puzzle state and stable IDs | G01 | All durable facts have one owner and serializable identity |
| G07 | P0 | Safe anchor era transition | G02,G06 | Invalid target rejects safely; valid shift preserves expected state |
| G08 | P0 | P01 shutter puzzle | G05,G07 | Clue, lever, both eras, route, journal, save, and reset work |
| G09 | P0 | Save/load/checkpoint and restart | G06,G08 | Restart/resume matrix has no lost solved puzzles or invalid spawn |
| G10 | P0 | P02 carrier and brake | G08,G09 | Both conditions required; crossing always safe after completion |
| G11 | P0 | P03 irrigation and bridge | G08,G09 | Correct route selects safe mature state; wrong route recoverable |
| G12 | P0 | Journal, inspect, and authored hints | G05,G06 | All required clues readable; hints respect actual progress |
| G13 | P0 | P04 calibration and ending | G10,G11,G12 | Correct evidence solves; wrong values recover; replay works |
| G14 | P0 | Quality benchmark room | G08 | Full art/motion/light/sound/physics package approved on PC and phone |
| G15 | P0 | Player animation and interaction alignment | G04,G05,G14 | No visible mismatch at interaction commits or traversal contacts |
| G16 | P0 | Complete environment and prop integration | G10,G11,G14 | Every hero assembly has colliders, state feedback, and tier settings |
| G17 | P0 | Era transition and puzzle VFX | G07,G14 | Effects match committed state and reduced-motion settings |
| G18 | P0 | Adaptive room audio and haptic cues | G08,G14 | Audio layers agree with era/action; cues have visual equivalents |
| G19 | P0 | Menus, settings, safe areas, accessibility | G03,G12 | Settings persist; text/touch checks pass on target screens |
| G20 | P1 | ORI behavior and conversational adapter | G12,G13 | Bound hints, timeout fallback, optional service; no AI-only progression |
| G21 | P0 | Build automation and native release pipeline | G01,G09 | Clean machine build and installation rehearsal on each release target |
| G22 | P0 | Device performance and thermal passes | G15–G19 | Repeatable representative playthrough meets selected tier targets |
| G23 | P0 | New-player puzzle and accessibility sessions | G13,G19 | Observed confusion addressed; clue-only route completable |
| G24 | P0 | Regression, lifecycle, save, and final polish | G21,G22,G23; G20 if enabled | Critical test matrix passes; no unresolved progression blockers |
| G25 | P0 | Release candidate and handoff | G21,G24 | Versioned builds, sources, asset records, instructions, known issues |

G20 can ship as authored ORI behavior when a hosted model is not ready; G24 must validate whichever implementation will actually ship. AI integration is not on the critical path to a playable ending.

The accompanying CSV expands these epics into assignable work items with dependencies, owner roles and acceptance evidence. All items are proposed and marked Planned. Day estimates in that file are initial effort ranges; they are not calendar commitments and must be reconciled with team capacity.

### Immediate implementation order

The first development milestone should prove one complete interaction chain: start the game, move the animated player, inspect a device, switch era at an anchor, observe the physical and lighting consequence, save, quit, and reload correctly on Windows and Android.

Build this with simple geometry before commissioning the complete environment. Then bring the same room to the desired visual quality and measure it. That room becomes the reference for art, animation, effects, lighting, audio, interaction and performance for every later room.

The first detailed tasks are:

1. Select test devices and pin the supported Editor/package combination.
2. Create repository conventions, build profiles and a clean Bootstrap scene.
3. Implement input actions, the controller and camera on computer and phone.
4. Build a single authored anchor and causal prop with explicit world state.
5. Implement transactional shifting, collision validation and recovery.
6. Prove two-era lighting and effect presentation within the device budget.
7. Add checkpoint save/load and interruption tests.
8. Produce the reference-quality room and its animation/sound pass.
9. Test the interaction with new players, then build the remaining slice.

The later detailed sections expand these requirements into the game design, asset specifications, technical modules, schedules, backlog and release checks.

### Production workflow and release handoff

#### Per-feature workflow

Specify the player's action and feedback, define its canonical state change, build a greybox version, test error/recovery cases, integrate art and motion, profile on a target phone, run a focused player test, then accept against the feature's checklist. A change to layout or collision triggers a review of cameras, anchors, lightmaps, navigation/perches, interaction sockets and checkpoints.

#### Build and source ownership

Use small reviewed changes with meaningful descriptions and a linked backlog item. Keep art source files outside imported runtime content unless the pipeline intentionally imports them. Every binary source asset has an owner and source/license record. The build pipeline records source revision, engine/package versions, content version, quality preset and target architecture.

Each release candidate contains installable native builds for its claimed platforms, a reproducible build procedure, the complete source project, source art/audio where licensed for handoff, asset provenance, known issues, test evidence, a device matrix, save-schema notes, service configuration documentation and rollback instructions. Optional service credentials are provided through the agreed secret-management route, not committed into source or documentation.

#### First two weeks: concrete execution plan

| Day range | Deliverable | Acceptance |
| --- | --- | --- |
| 1–2 | Confirm test devices, create repository, pin Editor/packages, build blank Windows/Android projects | Another developer can reproduce both builds |
| 3–4 | Input actions, motor, camera and a phone-safe HUD | Move, look, interact and pause work on computer/controller/touch |
| 5–6 | Two era roots, one anchor and one causal shutter | One accepted command yields the correct present state |
| 7–8 | Shift validation, rollback and a basic checkpoint | Occupied target rejects; interruption leaves a valid source/target save |
| 9–10 | Two-era lighting proof, representative art object and a measured effect | Correct lightmaps/probes and acceptable first device captures |

These are sequencing targets for the assumed experienced team. If the lighting or state spike fails, extend the proof and reduce the unproven effect before committing to complete asset production. Record the chosen implementation in a short architecture decision note.

#### Release gate checklist

- All four puzzles and the ending work on every claimed native platform.
- Keyboard, controller and touch complete the same logical route.
- A completed clue and puzzle survive shift, room reload and checkpoint reload.
- Repeated shifts and interrupted interactions cannot strand the player or duplicate items.
- Correct lightmaps, probes, reflections, shadows, ambience and UI era indicators survive rollback.
- The longest tested session meets the chosen frame-time and thermal goals on each minimum device.
- The UI is legible at the selected text scales and aspect ratios; subtitles and reduced-motion mode work.
- ORI and authored hints work with no network. Optional model output cannot change puzzle facts.
- Force quit during a save retains a valid checkpoint or previous backup.
- A clean machine can reproduce release builds from the documented pinned source.
- No known crash, lost-progress defect or progression blocker remains in the supported route.
- Remaining cosmetic limitations, supported devices and service dependencies are documented accurately.

## 08 / Quality assurance and release gates

### Definition of a polished game

“Highly animated” means that visible motion communicates weight, intention and feedback. It does not mean that every object must run a costly simulation. The production standard combines authored animation, limited physical simulation, strong material response, environmental motion and carefully timed effects.

#### Quality scorecard

| Discipline | Required result | How to review |
| --- | --- | --- |
| Player motion | Smooth starts, stops, turns and interaction alignment; no persistent foot sliding | Walk/turn/stop capture at 30 and 60 fps, ramps, corners and all interaction anchors |
| Camera | No wall clipping, unreadable interaction framing or mandatory shaking | Full route on keyboard, controller and touch; reduced-motion mode |
| Environment | Cohesive silhouettes, consistent materials, authored wear, purposeful ambient motion | Matching screenshots of every room in both eras |
| Lighting/shadows | Readable player and clue forms; coherent static/dynamic shadows; correct era lighting | Bright/dark locations, era swaps, moving mechanisms, every quality preset |
| Physics | Stable interaction, understandable weight, no lost critical props | Push, release, collide, reset, leave room, reload and shift attempts |
| Time transition | State, collision, lighting, effects and sound change together | Automated transition stress tests plus frame-by-frame review |
| Puzzles | Clear goals, consistent causes, observable results, available recovery | New-player tests; every supported state and checkpoint |
| UI/accessibility | Legible small-screen UI, complete input focus, scalable text, accessible clues | Device aspect ratios, large text, color alternatives, audio-off play |
| Audio | Clear interaction cues, layered ambience, controllable mix and subtitles | Headphones and phone speakers, pause/resume, rapid event repetition |
| Save integrity | A valid checkpoint survives interruption and content migration | Forced close during writes, corruption recovery, older-save fixtures |
| Performance | Meets the selected device tier after warming and thermal testing | Repeatable release-build route with CPU, GPU and memory captures |
| AI companion | Correct approved information with dependable fallback | No network, slow service, malformed output, stale context and unrelated input |

#### What counts as done for any feature

A feature is complete when its behavior is implemented, its visual/audio feedback is connected, its interaction works with each supported input, it survives save/load and scene reload, its performance fits the selected budget, its failure/recovery behavior is documented, and it passes a relevant test on a real target device. A placeholder animation or a working Editor-only screenshot is not a completed production feature.

Use small task-specific acceptance criteria. Tests should address concrete failure risks such as inconsistent era state, corrupted saves or stuck progression; avoid large test suites that merely repeat trivial implementation details.

### Definition of visual completion

| Review | Acceptance gate |
|---|---|
| Character | No persistent foot sliding at approved speeds; no visible mesh collapse at tested poses; interaction hands reach sockets without sudden snaps |
| Camera | No geometry penetration in the recorded room route; stable corner recovery; all puzzle-critical surfaces reachable by an approved view |
| Interactions | Every shipped interaction has anticipation/contact/release and cancellation behavior; response is visible on the first accepted frame |
| Era switching | 100 consecutive switches, including doorway/prop cases, produce no mismatched lighting, dual collision, lost object, or stranded player |
| Visual consistency | Palette, texel density, roughness, scale, and UI motion reviewed against the approved room on all tiers |
| Shadows | No persistent acne, detached player shadows, obvious light leaks, or critical shadow pop inside the normal play route |
| Effects | Readable in bright/dark rooms; no buildup or missing fallback; reduced-motion mode completes all puzzles |
| Audio | No missing event sounds, clipped mix, sudden ambience cuts, doubled loops, or subtitle mismatch |
| Performance | Approved device captures meet the project frame-time/thermal gates; no recurring allocations or switch hitch exceeds the agreed budget |
| Accessibility | Every puzzle cue has a second channel; motion intensity, text scaling, subtitle, sensitivity, and haptic settings persist |

Review in three passes: interaction correctness, motion/contact quality, then lighting/effects polish. Capture repeatable camera routes and the same actions on desktop and a real phone. A beautiful screenshot is insufficient: a room is done when the entire recorded traversal and puzzle sequence meets these gates.

### Acceptance and verification

**Edit-mode/domain:** all four solutions; invalid sequences; duplicate command delivery; causal graph conflicts/cycles; inventory uniqueness; complete-state reload; migration fixtures; corrupt/missing saves; finite-state reachability of required puzzle outcomes.

**Play-mode integration:** successful shift at every anchor; occupied target; removed target floor; interrupted transition at each phase; repeated input; simultaneous interaction/shift; app pause during shift; save requested during commit; collider and lighting restoration after rollback; unloaded-room event subscriptions; reset from every puzzle phase.

**Companion:** offline start; timeout; malformed JSON; unknown hint IDs; stale revision; attempts to expose future hints; provider outage; cancellation on room change. Every case must preserve playable progress.

**Device/build:** checkpoint persistence across force quit; Android/iOS background/resume; keyboard/controller/touch equivalence; actual IL2CPP/AOT build; browser refresh and storage failure; repeated room traversal for memory growth; long sessions for thermal/frame pacing; absent secrets in built assets/logs.

Release gate: every required puzzle is solvable with the companion disabled; no shift can strand the player or advance partially; every completed command survives a verified checkpoint/reload; the same scripted puzzle sequence produces the same canonical final state on each supported target. Free debris motion may differ without affecting that result.

### Playtest and release gates

Recruit at least five people who have not watched development for an initial usability round; use their results to find misunderstandings, not as statistical proof. Record device, input method, first unprompted action, puzzle time, hint level, wrong assumptions, and recovery. Observe before explaining. Repeat with a smaller focused group after a specific correction.

Required progression checks include every puzzle before/after a shift, before/after save/load, after restart, after application suspension, with repeated interaction presses, and with the AI unavailable. Test both the intended route and obvious wrong actions. A checkpoint must never spawn the player inside geometry or behind a closed irreversible route.

Accept a room only when a new tester can find its goal and available actions; the authored solution works; errors recover; the commit feedback is clear; its visuals and sound match its state; the journal and hint ladder work; and its performance fits the room budget on the chosen phone. Performance and visual targets are owned by the rendering specification, not inferred from an editor preview.

Release requires no known crashes, lost-save defects, or progression blockers in the supported route, a complete ending, readable UI on selected devices, functioning pause and settings, reproducible native builds, and a written list of any remaining cosmetic limitations. Maintain a short deterministic manual smoke route through R01–R04 for each release candidate.

## 09 / Production management and expansion

### Budget, ownership and production governance

#### Staffing assumption

The plan assumes a small experienced team with a gameplay/technical developer, an environment/technical artist, and an animator/generalist or a combination of part-time specialists. A designer/producer owns puzzle readability and scope. Audio and independent QA can be contracted for defined milestones. One person may cover several roles, but that reduces parallel work and extends calendar time.

Reserve time for integration, art revision, device testing and defects. Purchased modular assets can accelerate production only after a consistent style, import quality and redistribution license have been checked. Original source files and provenance remain part of the project.

#### Estimating cost without invented quotes

Build the budget from actual quotes and chosen service rates:

`production cost = sum(role days × agreed daily rate) + assets + software/licenses + audio/voice + test devices + build/hosting + contingency`

For optional AI:

`service cost = sessions × requests per session × average billable input/output cost + hosting + monitoring`

Use a configured spending ceiling, per-session request cap and authored fallback. Obtain current provider, engine, store and asset terms before procurement. A financial budget cannot be reliable until staffing, device access, content ambition and distribution are chosen.

#### Decision ledger

| Decision | Baseline | Revisit only when |
| --- | --- | --- |
| Camera | Third-person with constrained framing and comfortable follow | Touch playtests demonstrate a specific problem |
| Era switching | Authored safe anchors in version 1 | Existing rooms meet all safety/performance gates and free switching has a new design case |
| Causality | Explicit directed authored rules | Additional puzzle types require a documented extension |
| Character movement | Controller-driven locomotion | A specific traversal requires a carefully bounded root-motion action |
| Puzzle physics | Discrete canonical states with animated/physical presentation | A free-physics puzzle can prove recovery and repeatability |
| Save | Local checkpoint snapshots | A separate account/cross-save feature is commissioned |
| AI | Optional hint/explanation service | Authored hint system and core game are already complete |
| Graphics | URP with platform quality assets | Profiling identifies a valuable supported enhancement |
| Release content | Four-room polished slice | Scope review approves chapter expansion |

#### Key risks and required responses

| Risk | Consequence | Response / decision gate |
| --- | --- | --- |
| Two eras exceed memory or draw cost | Phone instability or weak frame pacing | Resident-data budget, one active renderer set, paired-room preloading and measured content streaming |
| Lighting survives from the wrong era | Broken visual continuity and misleading clues | Explicit lighting snapshots, matching probe layout and dedicated shift tests |
| Player or prop overlaps destination geometry | Falls, trapping or invalid puzzle state | Query proxies, anchor mappings, preflight, postflight and rollback |
| Physics accidentally owns puzzle truth | Different outcomes across devices and saves | Authoritative facts and valid slots; physics provides motion and feedback |
| Asset packs look inconsistent | Visually unfinished game despite detailed models | Shared material/scale/palette rules and a representative-room art gate |
| Animation drives state only through clip events | Skipping/interruption breaks progression | Application-owned transactions with animation as presentation |
| Touch controls obstruct the scene | Frustrating mobile experience | Early phone playtests, adjustable controls and interaction focus |
| AI invents a solution or fails | Confusing instructions or blocked progress | Approved hints, schema validation, state revision checks and local fallback |
| Production scope keeps expanding | Polished release never arrives | Four-room definition, explicit change log and gated expansion |
| iOS/build/signing issues arrive late | Release delay | Early sample-device build and maintained build pipeline |
| Store or platform requirements change | Submission failure | Release-time review of official requirements and package support |
| Save migration is omitted | Progress lost after an update | Versioned DTOs, migration fixtures, previous-save backup and recovery UI |

### Expansion gate

The optional larger chapter adds a service tunnel, observatory, flooded wing and exterior return route. Require an accepted four-room slice, repeatable asset/content pipelines, stable saves, measured performance headroom and a revised estimate before beginning. Each added mechanic needs its own tutorial, animation, state model, recovery, accessibility and device tests. Preserve the original slice as a demo and regression route.

## 10 / Primary source register

Engine capabilities were checked against primary documentation on 14 December 2026. Creative design, budgets, schedules and acceptance targets are original project proposals. Documentation versions below illustrate the supported concepts; the kickoff compatibility matrix must confirm behavior on the pinned Editor and package set.

**[S01] [Unity 6 release support](https://unity.com/releases/unity-6/support)** — Support lifetime and release policy; version choice is a project decision.

**[S02] [Unity 6.3 render pipeline feature comparison](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/choose-a-render-pipeline/feature-comparison)** — URP platform coverage and feature differences.

**[S03] [Unity Input System supported devices](https://github.com/Unity-Technologies/InputSystem/blob/develop/Packages/com.unity.inputsystem/Documentation~/supported-devices-reference.md)** — Device classes and platform-dependent controller support.

**[S04] [Build an iOS application](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/iphone/ios-building-and-delivering/build-process)** — Xcode generation, local macOS requirement and cloud alternative.

**[S05] [Unity 6.3 Web browser compatibility](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/intro/browsercompatibility)** — Browser capability requirements and selected mobile-browser support.

**[V1] [Unity, Introduction to performance in URP:](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/in-urp/understand-performance/understand-performance)** — Primary engine documentation for the referenced implementation concept.

**[V2] [Unity, Adjust settings to improve performance in URP:](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/graphics-performance-profiling/in-urp/optimize-for-better-performance)** — Primary engine documentation for the referenced implementation concept.

**[V3] [Unity, Optimize shadow rendering in URP:](https://docs.unity.com/en-us/engine/6000.3/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization)** — Primary engine documentation for the referenced implementation concept.

**[V4] [Unity, Animator:](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/animator)** — Primary engine documentation for the referenced implementation concept.

**[V5] [Unity, OnAnimatorIK:](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/onanimatorik)** — Primary engine documentation for the referenced implementation concept.

**[V6] [Unity, CinemachineThirdPersonFollow:](https://docs.unity.cn/Packages/com.unity.cinemachine%403.1/api/Unity.Cinemachine.CinemachineThirdPersonFollow.html)** — Primary engine documentation for the referenced implementation concept.

**[V7] [Unity, LightmapSettings:](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/lightmapsettings)** — Primary engine documentation for the referenced implementation concept.

**[V8] [Unity, Choosing your particle system:](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/choosing-your-particle-system)** — Primary engine documentation for the referenced implementation concept.

**[A1] [NVIDIA PhysX, API basics, determinism](https://nvidia-omniverse.github.io/PhysX/physx/5.2.1/docs/API.html)** — cross-platform determinism limitations

**[A2] [Unity, manually set physics simulation](https://docs.unity.com/en-us/engine/6000.5/manual/physics-section/physics-overview/physics-optimization/cpu/manual-simulation)** — fixed-step guidance

**[A3] [Unity, Physics.CheckCapsule](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/physics/checkcapsule)** — capsule overlap and layer/trigger filtering

**[A4] [Unity, optimize transform value syncing](https://docs.unity.com/en-us/engine/6000.6/manual/physics-section/physics-overview/physics-optimization/cpu/transform-sync)** — synchronize changed transforms before dependent queries

**[A5] [Unity, SceneManager.LoadScene](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/scenemanagement/scenemanager/loadscene)** — recommendation to use asynchronous loading to reduce interruptions

**[A6] [Unity Addressables, memory management](https://docs.unity.cn/Packages/com.unity.addressables@2.3/manual/MemoryManagement.html)** — load/reference and bundle-lifetime management

**[A7] [Unity, referencing assemblies](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/script-compilation/assembly-definition-files/assembly-definitions-referencing)** — explicit references and assembly constraints

**[A8] [Unity, ScriptableObject](https://docs.unity3d.com/6000.1/Documentation/Manual/class-ScriptableObject.html)** — authored assets versus runtime save persistence

**[A9] [Unity, Application.persistentDataPath](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/application/persistentdatapath)** — native persistent paths and browser IndexedDB path

**[A10] [Unity, interacting with web servers](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/web-request)** — UnityWebRequest HTTP workflow

**[A11] [Unity, Web networking](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/webgl/develop/networking)** — CORS and browser network restrictions

**[A13] [Unity 6.3, Web technical limitations](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/webgl/intro/technical-overview)** — filesystem/threading platform limits

