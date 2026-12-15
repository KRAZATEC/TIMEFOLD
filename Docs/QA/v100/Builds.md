# v1.0 native build record

Unity 6000.2.6f1 built seven scenes for each player. All batch Editor sessions exited. No signing secrets were placed in the project.

| Player | Unity build result | Local evidence |
|---|---|---|
| Windows x64, normal | Succeeded | [Startup](Windows.txt). Direct3D 11 initialization and asset loading were checked in a hidden process. |
| Windows x64, QA | Succeeded | [Gameplay](Route.txt) and [nine-lap performance run](Course.txt). The test define adds synthetic keyboard events and a separate save root. |
| Android ARM64, IL2CPP | Succeeded | [Package metadata, alignment and signatures](Android.txt). Minimum SDK 23, target 36, version 1.0.0, version code 3. |

Android is a private debuggable APK. The SDK signature verifier produced 34 JAR warnings, all for META-INF entries. Signature verification passed under v1 and v2. ADB reported zero authorized devices. No installation, device graphics inspection, thermal qualification or public distribution was performed.

The gameplay capture contains 1,814 frames at 15 fps. The trailer contains 540 frames at 15 fps with an original 48 kHz stereo score. Both trailer streams were decoded through the end. The title card, gameplay and end card were visually inspected.

The local tag v1.0 records the source revision. See the private distribution Manifest.json for artifact digests. Unity can reopen the project on the last active Android build target. Select Windows when developing for desktop.
