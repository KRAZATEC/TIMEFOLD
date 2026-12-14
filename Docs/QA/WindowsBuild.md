# Windows local build
Unity 6000.2.6f1 · Windows x64 · D3D11 · 1280 × 720 window · Intel UHD Graphics · Windows build 26300. Private build 0.1.0.

- Smoke build of the isolated environment probe ran its component check on player frame 1.
- Native traversal used a separate TF_ROUTE build. The first run exposed the narrow core aisle. The corrected path completed the four rooms and restored the pre-final save. Keyboard input was injected through the Input System. The initial and replay menu buttons were invoked through their normal callbacks. See WindowsTraversal.txt.
- The short frame-time summary in that file comes from a hidden QA player. It does not represent a visible GPU benchmark. It excludes device qualification and should not be used as a performance claim.
- Standard build reported 105,712,388 bytes via BuildReport. Launched the standalone executable separately for 45 seconds. It initialized D3D11 and the input system and loaded the initial scene without a logged exception. The later complete route uses a separate QA player.
- Verified the 191-entry Windows ZIP with Python zipfile.testzip. SHA-256 ED4F8C9DEE7516F21F9536D50635776C84A2FEF78D151E1AF747ED0E867CB27D. Keep all runtime files together. Burst debug information is excluded.
- No clean second machine, external controller, phone thermal test, Apple signing or unfamiliar-player timing study has been completed.

The subsequent recorded route used the revised lighting, UI contrast, motion clips and echo effects. It reached the ending, let the sequence play and restored pre-final state. See Recording.txt and the numbered stills. The camera output was bound to a render texture because the player was hidden. The silent AVI contains 1,220 frames, 768 × 432 at 10 fps, as read back by Blender. The simulation was locked to 30 steps per second. Do not use this run to report a live frame rate.
