# The Last Horizon — PoC 0.1.0
First iteration of an original mobile coast-to-coast racing game. This is **Unity source, not an installable build**. No automated GitHub workflows or tests are configured. The first device target is iPhone via Safari/PWA.

## Included
- Original stylized 1.8 km Pacific-coast-inspired route with curves, cliff, water, trees, lane markings and barriers.
- WheelCollider-based initial simcade handling, RWD, automatic gears, speed-sensitive steering, throttle, brake, limited nitrous, manual recovery.
- Landscape touch HUD, speed, progress and timer, four experimental camera positions.
- URP setup and an optional prefab slot for an authorized vehicle visual. The basic original coupe is a temporary primitive placeholder, **not a Toyota GR Supra or production-quality art**.

## Cloud build (preferred)
Unity Build Automation can compile this project without installing Unity on the owner's computer.
- Source: https://github.com/BrayanQuirino/the-last-horizon.git, branch main; project path repository root.
- Unity version: 6000.0.38f1 (or an explicitly approved compatible version if unavailable).
- Platform: WebGL/Web; release build; manual scheduling for the PoC.
- Advanced settings > Pre-export method: `LastHorizon.CloudBuildHooks.PreExport`.
- Scene list: use the committed Editor Build Settings, or explicitly select `LastHorizon/Scenes/CoastalHighway.unity` relative to Assets.
- Disable all automated tests. Do not enable paid capacity or auto-build without authorization.
- After a successful export, publish the complete WebGL directory to `play/` on main (including its PWA manifest, service worker and compiled files), not the ZIP itself. GitHub Pages serves it. Do not publish credentials; account authorization stays in the Unity Dashboard.
- Cloud account, source authorization, and first build remain pending until the owner authorizes the service. No cloud compilation has been performed.

## Build the PWA on Windows, Mac or Linux (fallback)
1. Install the matching Unity editor from Unity Hub with **Web Build Support**.
2. Open the repository root in Unity Hub. In File > Build Profiles, switch to Web.
3. Choose **Last Horizon > Build Web PWA**. This prepares the scene, selects Unity's built-in PWA template, enables gzip with decompression fallback for static hosting, and builds locally to the ignored Builds/Web folder.
4. Only after Unity reports a successful build, copy the entire contents of Builds/Web into the repository's play/ directory, replacing the previous release output. Keep all generated files together. Check GitHub's file-size limits before publishing. Commit the complete output to main; Pages publishes from the root with .nojekyll. Do not add any Git LFS pointers to the served build.
5. Open https://brayanquirino.github.io/the-last-horizon/ in Safari, tap Play when the build is available, then use Share > Add to Home Screen if desired. Gameplay and performance on iOS are unverified.
6. GitHub does not compile Unity source automatically. No GitHub test or build workflow has been added.

## Optional native iOS build on a Mac
1. Install Unity Hub, Unity 6.0 LTS editor **6000.0.38f1** with iOS Build Support, and Xcode supporting the target iPhone's iOS version.
2. Clone this repo and open its root in Unity Hub. Allow package import. If Unity asks to switch input systems, keep the old Input Manager enabled (or Both) for the EventSystem.
3. Select **Last Horizon > Prepare PoC**. This creates the URP renderer asset and playable scene. Do not hand-edit the generated assets before this first step.
4. Open **File > Build Profiles**, select iOS, switch platform, and Build to a folder outside the repository (or ignored Builds/).
5. On Mac, open the generated Xcode project. Select the Unity-iPhone target, Signing & Capabilities, your Apple development team, and a unique bundle ID if required.
6. Connect the iPhone, select it in Xcode, and Run. Enable Developer Mode if iOS requests it. Signing credentials stay local; never commit them.
7. If package import or compilation fails, share the exact Unity/Xcode error. This source was not compiled in Unity or run on a device.

## Device feedback
Check controls with two fingers, steering release, steering feel, handling at different speeds, restart, recovery, camera positions, nitrous, completion, frame pacing, phone heating and safe area. Report screenshots/video and phone model. No testing is performed on GitHub; the owner performs each device test.

## Art and scope
The final car and high-quality coastal environment will require original or properly authorized models, textures, lighting and optimization. This first build is a mechanical/visual blockout with procedural geometry, not the visual quality target. No campaign, rivals, multiplayer, police, commercial game assets or sound yet.
