# The Last Horizon — PoC 0.1.0
First iteration of an original mobile coast-to-coast racing game. This is **Unity source, not an installable build**. No automated GitHub workflows or tests are configured. The first device target is iPhone.

## Included
- Original stylized 1.8 km Pacific-coast-inspired route with curves, cliff, water, trees, lane markings and barriers.
- WheelCollider-based initial simcade handling, RWD, automatic gears, speed-sensitive steering, throttle, brake, limited nitrous, manual recovery.
- Landscape touch HUD, speed, progress and timer, four experimental camera positions.
- URP setup and an optional prefab slot for an authorized vehicle visual. The basic original coupe is a temporary primitive placeholder, **not a Toyota GR Supra or production-quality art**.

## Open and build on a Mac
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
