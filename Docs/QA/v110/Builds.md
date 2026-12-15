# TIMEFOLD 1.1.0 verification

The private build uses Unity 6000.2.6f1, Windows x64 and Android ARM64. The [release](../../Release/v1.1.md) contains the deliverable list.

## Unity checks

| Evidence | Result |
|---|---|
| [Edit Mode](../EditMode.xml) | 7 passed, 0 skipped |
| [Play Mode](../PlayMode.xml) | 5 passed, 0 skipped |
| [Content validation](../Content.json) | 193 unique GUIDs, six runtime assemblies, four rooms, 31 clips and 16 lighting textures. No reported issues. |

The Play Mode checks include consecutive launches and landings, ceiling collision, camera wrapping and recentering, gamepad input isolation, touch movement in both handedness settings and the touch jump flag. The session test covers an invalid destination, an interrupted shift with rollback, lighting, sound routing and checkpoint persistence.

## Windows

The [standard player](Windows.txt) started in a hidden window, initialized D3D11 on Intel UHD Graphics and loaded assets. The verifier stopped the process after its startup check.

A separate [QA player](Route.txt) used Unity Input System events, its own save directory and a 1280 × 720 camera target. The route logged 360° of yaw and returned to its original heading. A Space press raised Mira by 0.806 world units at the sampled point. She landed at the starting elevation. Another jump at an anchor confirmed that pressing Q in midair left the era and revision unchanged.

The same run completed both eras of all four rooms. It used Continue after the archive lever, opened the journal, calibrated the core, watched the ending and loaded the pre-final checkpoint through Replay calibration. The log ended in `TF_ROUTE PASS`. This automation deliberately leaves the desktop cursor alone. Physical pointer capture, Alt-Tab behavior and controller feel still require a hands-on check.

## Android

The [package report](Android.txt) identifies `com.asterworks.timefold`, version 1.1.0, version code 4, ARM64, minimum API 23 and target API 36. The IL2CPP development APK passed `zipalign -c 4` and both v1 and v2 signature verification. The verifier reported 34 warnings for META-INF entries outside the JAR signature. The v2 verification passed on the complete APK. ADB listed zero authorized devices. Phone installation, startup, hardware input, thermal behavior and sustained performance remain untested.

## Media and documentation

- The uncut silent walkthrough has 1,904 frames at 15 fps. The screenshot set contains 15 PNGs.
- The 603-frame H.264 trailer runs for 40.2 seconds. FFmpeg decoded both the video and stereo audio through the end.
- The self-contained field guide includes 60 orbit frames, 14 jump frames and two era captures. A local Edge check exercised drag, wrap, play, pause, scrub, comparison, reset and return to the orbit.
- GitHub’s Markdown preview kept 17 expandable sections. Local checks cover the linked paths, headings and download names.

## Performance context

No new extended benchmark was run for the input update. The [earlier course](../../PerformanceBudgets.md) on Intel UHD missed the 16.7 ms target. The capture rate above is chosen for the recording and does not measure runtime performance.
