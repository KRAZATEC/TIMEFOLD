# TIMEFOLD v1.0 performance

## Windows QA course · 15 December 2026

The 64-bit Windows 11 QA player ran on Intel UHD Graphics through Direct3D 11 at 1280 × 720. The standard PC pipeline is the only retained Windows quality level, so the engine reports level 0. The 3,938 MiB graphics memory report selects the 2048 shadow limit. The run used the hidden QA camera with an explicit render target and no image readback or movie recording. The 30 Hz simulation makes movement repeatable. The timings below are elapsed wall time between player updates in gameplay, excluding menus, loads and the closing shot. They include rendering, driver and operating system delays. Visible-window presentation and standalone GPU timing remain unmeasured.

| Measure | Observed |
|---|---:|
| Full laps with Continue, shifts and ending replay | 9 |
| Course wall time | 644.9 s |
| Gameplay samples | 25,289 |
| Median / P95 / P99 | 19.44 / 27.16 / 33.16 ms |
| Peak sampled Unity allocation | 149 MiB |
| Live Unity allocation after each complete lap | 115 MiB |
| Peak sampled Windows working set | 746.7 MiB |
| Peak sampled private bytes | 733.2 MiB |
| Process CPU time at 655.6 s, across all cores | 1,383.08 s |

**The 16.7 ms desktop P95 target was missed.** This machine is below a sustained 60 fps qualification at the tested settings. The data do not establish 1080p or phone performance. A graphics profiler and physical devices are required for standalone GPU memory, allocation call stacks, battery and thermals.

The 0.2 experiment reached 374, 688 and 967 MiB peak allocated by Unity on successive laps. The final release explicitly unloads embedded scenes' mesh data and collects unused assets at the room boundary. The first three v1.0 laps all peaked at 126 MiB. The fourth through ninth laps did not show the earlier per-lap growth. This scope does not rule out longer-term leaks.

The build groups stationary drawables by parent, material, region and lighting. MeshRenderer counts in the reclaimed archive changed from 932 to 356 and the operating core from 581 to 91. These counts include off-camera objects and differ from measured batches. The 48 pooled flecks each use eight triangles. Quality profiles limit render scale, shadow distance, cascades, post effects and foliage detail.

[Course events](QA/v100/Course.txt) · [Frame milliseconds](QA/v100/Course.csv) · [Process telemetry](QA/v100/Process.csv). The QA player Assembly-CSharp.dll SHA-256 was `95794E2FBC2A89F08BCDD077112602BE2597519FF779C1C266C8CCA3EDD6D35F`. Use Tools/Build/Route.ps1 -Course after a Traverse build to repeat the test on an idle host.

## Qualification targets
| Target | Mobile low | Mobile balanced | Desktop high |
|---|---:|---:|---:|
| Frame rate | 30 | 30 | 60 |
| P95 ms | 33.3 | 33.3 | 16.7 |
| Initial internal height | 720 | 900 | 1080 |
| Visible triangles | 150–250k | 250–450k | 700–1200k |
| Batches below | 150 | 220 | 500 |
| Main shadow atlas | 1024 | 2048 | 4096 |
| Cascades | 1 | 2 | 2 |
| Texture MiB including both eras | 128 | 256 | 768 |
| Of which lightmaps MiB | 32 | 64 | 192 |

Count both era shells and load peaks. Report total and graphics memory separately from OS resident process memory. Record device/OS, API, resolution, build hash, quality, P50/P95/P99, CPU, graphics, allocation and thermal trend. Run a fixed 10 minute course with repeated transitions and final alignment. Follow with 20 more warmed minutes on each phone. A short automation pass is functional evidence only.
