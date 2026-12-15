# Platform gate
Windows targets the installed 6000.2.6f1 StandaloneWindows64 toolchain with D3D11. Keep the whole output directory together. The development probe is a tool test only.

Android targets IL2CPP ARM64 development packaging through the installed AndroidPlayer module. Google SDK/NDK terms approved by the user. OpenJDK 17.0.9, NDK r27c, SDK platforms 34–36, Build Tools 34.0.0, platform tools 34.0.5. ADB counted zero connected devices. A successful APK still needs installation, input, offline relaunch, memory and thermal tests. Keep production signing separate.

For macOS and iOS use an authorized Mac with the matching Unity editor and modules. Open Boot and run both suites there. Build macOS for the intended architectures, sign and notarize only with approved credentials, then confirm the packaged app starts on clean hardware. For iOS export an Xcode project, select the team's registered identifier and provisioning profile, sign and install on physical devices and repeat the full route including interruptions. No Apple credentials, Apple toolchain, distribution, public upload or submission are included here. Browser and hosted ORI are deferred extensions.

## v1.0 private release
The current player identity is com.asterworks.timefold, version 1.0.0 and Android version code 3. The Unity build uses Android IL2CPP ARM64 with development signing for private installation. See [the package verifier](../QA/v100/Android.txt) for SDK levels, signature versions and alignment. The [Windows check](../QA/v100/Windows.txt) captures the production executable startup. The [separate QA player](../QA/v100/Route.txt) is a test fixture. No automation entry point is enabled in the normal desktop or phone build.

## Historical Android 0.1 result · 15 December 2026
BUILT. Builds/Android/TIMEFOLD.apk is the standalone development artifact. The SDK package inspection identifies com.asterworks.timefold, version 0.1.0, arm64-v8a, minimum SDK 23 and target 36. The SDK verifier reported valid v1 and v2 signatures with META-INF warnings, and alignment passed. See Docs/QA/AndroidPackage.txt. No physical device was connected. Do not submit this debug APK to a store. Only the APK is needed for an installation test, not the generated backup and symbol folders.
