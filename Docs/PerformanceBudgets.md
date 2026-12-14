# Proposed budgets
These are qualification targets. They are not measured results.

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
