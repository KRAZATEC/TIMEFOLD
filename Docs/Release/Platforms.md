# Platform gate
Windows targets the installed 6000.2.6f1 StandaloneWindows64 toolchain with D3D11. Keep the whole output directory together. The development probe is a tool test only.

Android targets IL2CPP ARM64 development packaging through the installed AndroidPlayer module. Google SDK/NDK terms approved by the user. OpenJDK 17.0.9, NDK r27c, SDK platforms 34–36, Build Tools 34.0.0, platform tools 34.0.5. ADB counted zero connected devices. A successful APK still needs installation, input, offline relaunch, memory and thermal tests. Keep production signing separate.

For macOS and iOS use an authorized Mac with the matching Unity editor and modules. Open Boot and run both suites there. Build macOS for the intended architectures, sign and notarize only with approved credentials, then confirm the packaged app starts on clean hardware. For iOS export an Xcode project, select the team's registered identifier and provisioning profile, sign and install on physical devices and repeat the full route including interruptions. No Apple credentials, Apple toolchain, distribution, public upload or submission are included here. Browser and hosted ORI are deferred extensions.
