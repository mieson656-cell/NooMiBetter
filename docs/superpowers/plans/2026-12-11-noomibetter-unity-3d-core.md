# NooMiBetter Unity 3D Core Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace the current Unity blockout with a playable 3D ragdoll-bar-gymnastics vertical slice for Android and Unity Editor.

**Architecture:** Keep Unity 2022.3.62f1 and PhysX. Split the runtime into focused systems for articulated ragdoll construction, hand grabbing, player input, camera, gameplay state/scoring, course generation and UI. Build a deterministic scene at editor startup and use the same runtime entry point for Editor and Android.

**Tech Stack:** Unity 2022.3.62f1, C#, Unity Physics (Rigidbody/ConfigurableJoint), Unity UI, Python source validation, GitHub Actions + GameCI.

**Spec:** `docs/superpowers/specs/2026-12-11-noomibetter-unity-3d-design.md`

## Global Constraints
- Unity Editor version: 2022.3.62f1.
- Android minimum API: 29; architecture: ARM64; scripting backend: IL2CPP.
- Android orientation: landscape; fullscreen.
- Use PhysX Rigidbody and ConfigurableJoint; do not use a kinematic animated mannequin as the gameplay body.
- No proprietary NoomiClone source code, assets, maps, names or UI assets.
- No multiplayer in the first playable milestone.
- No new third-party runtime dependencies unless required and documented.
- No claim of successful APK build without a successful Unity Android build and uploaded artifact.

## Review Focus
- A hand attempts to grab while too far from a bar: reject safely without creating a stretched joint.
- One hand releases while the other remains attached: preserve the remaining joint and avoid snapping.
- Reset while airborne or partially attached: remove stale joints and restore every body part and camera.
- Landing occurs on feet versus head/back, and a single attempt crosses the trigger more than once: grade once from contact/speed.
- Low frame rate / mobile pause-resume: fixed physics and input state must not create stuck grabs or duplicate actions.

---

### Task 1: Add executable gameplay contract tests and source validation

**Files:**
- Create: `Tests/Editor/NooMiBetterGameplayTests.cs`
- Create: `Assets/Tests/Editor/NooMiBetter.EditorTests.asmdef`
- Modify: `Packages/manifest.json`
- Modify: `Documentation/validate_project.py`

**Interfaces:**
- Tests target public behavior of the ragdoll/grab/scoring systems introduced in later tasks.
- Editor test assembly references the runtime assembly and Unity Test Framework.

- [ ] Add EditMode tests for independent hand state, unreachable grab rejection, landing single-award behavior, and reset clearing attachment state.
- [ ] Run the Python source validator before implementation and confirm the new test file is currently absent (expected failure).
- [ ] Add the Unity Test Framework package and test assembly definition.
- [ ] Extend source validation to assert required Unity gameplay classes, Android settings, and test files exist.
- [ ] Run `python3 Documentation/validate_project.py` and verify PASS.
- [ ] Commit as `test: define Unity gameplay contracts`.

### Task 2: Replace the placeholder gymnast with an articulated 3D physics rig

**Files:**
- Create: `Assets/Scripts/Physics/RagdollPart.cs`
- Create: `Assets/Scripts/Physics/RagdollJointProfile.cs`
- Modify: `Assets/Scripts/Physics/RagdollController.cs`
- Test: `Tests/Editor/NooMiBetterGameplayTests.cs`

**Interfaces:**
- `RagdollController.Build(Vector3 origin, Transform parent, Material material)`
- `RagdollController.GetPart(RagdollPartId id) -> Rigidbody`
- `RagdollController.ResetBody(Vector3 origin)`
- `RagdollController.SetMaterial(Material material)`
- Public attachment state: `LeftHandAttached`, `RightHandAttached`.

- [ ] Add tests asserting the expected body-part set exists and all parts have Rigidbody/collider components.
- [ ] Verify tests fail against the current partial rig.
- [ ] Build torso, head, upper/lower arms, hands, thighs, shins and feet as separate rigid bodies with realistic proportions and mass distribution.
- [ ] Add ConfigurableJoint limits, damping, projection and collision-ignore rules to avoid connected-body self-collision and explosive constraint chains.
- [ ] Add deterministic snapshot/reset for all rigid bodies and joints.
- [ ] Run source validation and Unity EditMode tests.
- [ ] Commit as `feat: build articulated 3d gymnast`.

### Task 3: Implement independent bar grabs, swing and release

**Files:**
- Create: `Assets/Scripts/Gameplay/BarAnchor.cs`
- Create: `Assets/Scripts/Gameplay/HandGrabSystem.cs`
- Create: `Assets/Scripts/Gameplay/SwingMotor.cs`
- Modify: `Assets/Scripts/Physics/RagdollController.cs`
- Test: `Tests/Editor/NooMiBetterGameplayTests.cs`

**Interfaces:**
- `HandGrabSystem.TryGrab(HandSide side, BarAnchor bar) -> bool`
- `HandGrabSystem.Release(HandSide side)`
- `HandGrabSystem.ReleaseAll()`
- `SwingMotor.SetPumpInput(float value)`
- `SwingMotor.SetTuckInput(float value)`

- [ ] Add tests for too-far rejection, per-hand release, re-grab, and preserving the other hand's attachment.
- [ ] Verify each new test fails before implementation.
- [ ] Implement explicit bar catch points and distance-checked hand joints; do not teleport hands to bars.
- [ ] Implement bounded pump torque and tuck/extend control with stable joint drives.
- [ ] Run source validation and Unity EditMode tests.
- [ ] Commit as `feat: add independent bar grabs and swing control`.

### Task 4: Add input, camera, landing and scoring systems

**Files:**
- Create: `Assets/Scripts/Input/GymnastInput.cs`
- Create: `Assets/Scripts/Gameplay/GymnastCameraRig.cs`
- Create: `Assets/Scripts/Gameplay/LandingDetector.cs`
- Create: `Assets/Scripts/Gameplay/TrickScorer.cs`
- Modify: `Assets/Scripts/NooMiBetterRuntime.cs`
- Test: `Tests/Editor/NooMiBetterGameplayTests.cs`

**Interfaces:**
- `GymnastInput.LeftGrabPressed/RightGrabPressed`, `PumpAxis`, `TuckHeld`, `ResetPressed`, `SlowMotionHeld`.
- `LandingDetector.OnLanding(LandingResult result)`.
- `TrickScorer.BeginAttempt()`, `RegisterRotation(float degrees)`, `GradeLanding(LandingResult result)`.

- [ ] Add tests for single landing resolution and grades based on contact type/impact speed.
- [ ] Verify tests fail before implementation.
- [ ] Implement touch controls and keyboard mappings, with separate left/right hand controls and explicit cancel on pause/focus loss.
- [ ] Implement camera follow with smoothing and framing for hanging, flight and landing.
- [ ] Implement actual foot/leg contact landing detection and one-result-per-attempt scoring.
- [ ] Implement slow-motion and safe reset across input, joints, score and camera.
- [ ] Run source validation and Unity EditMode tests.
- [ ] Commit as `feat: implement gymnast controls camera and landing`.

### Task 5: Create a playable starter course and mode flow

**Files:**
- Create: `Assets/Scripts/World/CourseBuilder.cs`
- Create: `Assets/Scripts/UI/MainMenuController.cs`
- Create: `Assets/Scripts/UI/GameplayHud.cs`
- Modify: `Assets/Editor/NooMiBetterProjectSetup.cs`
- Modify: `Assets/Scripts/NooMiBetterRuntime.cs`
- Test: `Tests/Editor/NooMiBetterGameplayTests.cs`

**Interfaces:**
- `CourseBuilder.BuildBarCourse(Transform root)`
- `MainMenuController.StartBarMode()`
- `GameplayHud.SetScore(int score)`, `SetHandState(HandSide side, bool attached)`.

- [ ] Add tests for course anchors, safe spawn position and restart initialization.
- [ ] Verify tests fail before implementation.
- [ ] Build a polished original training space with horizontal bar, parallel bars, trampoline and landing mat using reusable prefabs/procedural meshes.
- [ ] Add main menu, Bar mode start, pause, restart, slow-mo and hand-state HUD.
- [ ] Generate/save the main scene and ensure the bootstrap does not create duplicate gameplay objects.
- [ ] Run source validation and Unity EditMode tests.
- [ ] Commit as `feat: add playable training course and menus`.

### Task 6: Correct Android CI and project documentation

**Files:**
- Modify: `.github/workflows/android-build.yml`
- Modify: `.github/workflows/android-apk.yml`
- Modify: `Assets/Editor/NooMiBetterProjectSetup.cs`
- Modify: `Documentation/BUILD_STATUS.md`
- Modify: `Documentation/FEATURES.md`
- Modify: `README.md`

**Interfaces:**
- GameCI Unity Builder calls `NooMiBetter.Editor.NooMiBuild.BuildAndroid`.
- Unity license is read only from `secrets.UNITY_LICENSE`; missing license results in an explicit skipped build.
- A successful run uploads `Build/NooMiBetter.apk` as an Actions artifact.

- [ ] Add a workflow validation check that confirms the Unity workflow does not invoke Capacitor/Gradle Web build steps.
- [ ] Verify this check fails against the old workflow.
- [ ] Make Unity Android workflow the only release-producing path; keep legacy web workflow manual/non-release or retire its release publishing.
- [ ] Confirm Android API 29+, ARM64, IL2CPP and landscape are configured.
- [ ] Run `python3 Documentation/validate_project.py` and all available relay tests.
- [ ] Trigger the Unity workflow only if a valid license is configured; otherwise report it as skipped and provide the precise setup instructions.
- [ ] Commit as `ci: build Android APK from Unity project`.

## Final verification
- Re-read this plan and the design spec.
- Run `python3 Documentation/validate_project.py`.
- Run `npm test` in `Server` for the existing relay regression suite.
- Run Unity EditMode tests in Unity 2022.3.62f1 when an Editor runner is available.
- Run the Android ARM64 IL2CPP build only with a valid Unity license; inspect the artifact before linking it.
- Report source validation, Unity tests, APK build, and physical-device testing as separate statuses.
