# NooMiBetter Unity 3D — Game Design

## Intent
Build NooMiBetter as an original, Android-first 3D ragdoll gymnastics game whose moment-to-moment play is close to the broad feel of NoomiClone: physically driven body control, catching and releasing bars, pumping a swing, releasing into tricks, navigating obstacles, and sticking landings. The existing Unity project is a prototype, not a finished game; this design replaces its primitive blockout with a coherent playable foundation.

## Goals
- A fully articulated 3D gymnast with head, torso, upper/lower arms, hands, thighs, shins and feet, connected by tuned physics joints.
- Reliable two-hand and one-hand bar grabs, release, swing/pump control, airborne rotation, and physical landings.
- Responsive touch controls designed for landscape Android, with a matching keyboard/gamepad input path for editor testing.
- Follow camera with useful framing during hanging, flight and landing.
- A small polished starter environment with horizontal bar, parallel bars, trampoline and landing surfaces.
- Scoring for hang time, rotation/tricks, obstacle traversal and landing quality; restart and slow-motion.
- A navigable front menu and mode selection, with a first playable Bar mode.
- Clean project structure that can grow into a map workshop, map browser, cosmetics, replay browser, audio and progression.

## Non-goals for the first playable milestone
- Online multiplayer, accounts, cloud saves, monetization, ads or analytics.
- Cloning proprietary NoomiClone source, art, names, UI assets, maps or other copyrighted resources.
- Shipping a large content catalog before the physics loop is enjoyable.
- Treating the old Matter.js/Capacitor web build as the main game.

## Player experience and controls
- Landscape orientation, fullscreen, Android 10+ (API 29), ARM64.
- Left and right hand controls are independently available: press/hold to attempt a catch; release to let go. The game must visibly communicate whether each hand is attached.
- A central body-control area steers pumping/rotation while airborne; a dedicated trick input can trigger a stronger tuck/extension impulse. The exact touch layout is a project call and must remain configurable.
- Editor keyboard controls mirror the mobile controls so physics can be tested without a device.
- Reset returns the gymnast and camera to a deterministic start state. Slow motion is a toggle/hold accessibility and practice aid.

## Physics and gameplay architecture
- Use Unity 3D PhysX with Rigidbody + ConfigurableJoint; no fake skeletal animation as the primary locomotion.
- Each limb segment is an independent rigid body. Joint limits and drives provide controlled pose targets while allowing momentum and collisions.
- Grabbing uses per-hand joints attached to explicit bar anchor points. A hand may fail to catch when outside a configurable reach threshold; attached hands remain independently releasable.
- Swing control applies bounded torque/pose-drive changes, never teleports the torso. Air tricks use angular impulse and tuck/extend pose changes.
- Landing is detected from foot/leg contact and vertical speed, not merely torso height. A scoring state machine avoids repeated rewards during one landing.
- Fixed timestep, interpolation, collision layers and conservative solver settings are tuned for mobile stability.

## Content and progression roadmap
1. **Playable core:** articulated 3D gymnast, hand grabs/releases, swing, tricks, landing grades, camera, touch/keyboard controls, reset/slow-mo, starter bar course.
2. **Modes and obstacles:** parallel bars, trampoline, tumbling lane, moving/static obstacles, checkpoints and challenge goals.
3. **Map Workshop:** place/move/rotate/scale supported obstacles, save/load local maps, validate spawn/goal placement, playtest.
4. **Replay and progression:** full-body replay capture, local profile, coins/achievements, cosmetics and customization.
5. **Polish:** audio feedback, haptics, accessibility, graphics presets, performance profiling, device QA.
6. Multiplayer remains deferred until the single-player physics and content are stable.

## Approaches considered
- **Unity 3D (chosen):** the repository already contains a Unity 2022.3 project and C# physics scaffolding. PhysX and ConfigurableJoint are the right foundation for a 3D physical ragdoll; this best matches the requested game.
- **WebGL/Three.js or Matter.js:** easier web distribution, but less suitable for robust 3D articulated physics and Android-native performance; rejected as the primary implementation.
- **Native Android physics engine:** offers control but would require rebuilding rendering, tools, editor workflows and content pipelines; rejected because it duplicates the existing Unity project.

## Technical constraints and project calls
- Unity Editor: 2022.3.62f1, matching ProjectSettings/ProjectVersion.txt.
- Android: min API 29, ARM64, IL2CPP; landscape, fullscreen.
- Prefer built-in Unity modules and avoid adding third-party runtime packages until a demonstrated need exists.
- Keep existing profile/cosmetic/replay/workshop code where it is sound, but do not claim a system is complete merely because a placeholder exists.
- Use original procedural geometry/materials and authored code. No proprietary NoomiClone assets or source.
- CI uses GameCI Unity Builder and only runs a real Android build when a valid Unity license is available as the UNITY_LICENSE GitHub Actions secret. Missing license must be reported as skipped, never as a successful build.
- The legacy web-android directory may remain for historical experiments but is not the shipping app and must not publish misleading Unity release artifacts.

## Success criteria
- In a Unity 2022.3.62f1 Editor, the game opens into a menu and can start the Bar mode without missing scripts or runtime exceptions.
- The gymnast is a connected, collidable 3D ragdoll; each hand can attach and release independently; swing and airborne control produce visible, repeatable changes without teleporting the body.
- Landing grading is based on actual contact and speed and awards at most once per attempt.
- Touch and keyboard controls both work; reset restores a stable start pose.
- Android build configuration remains API 29+/ARM64/IL2CPP/landscape.
- Automated source validation passes. An APK is only called built after Unity CI produces and uploads the APK artifact; device compatibility is only called verified after physical-device testing.
