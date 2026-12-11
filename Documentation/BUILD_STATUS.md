# Build status

- Unity project target: 2022.3.62f1.
- Source validation: GitHub Actions checks required files, JSON/XML, C# syntax, delimiters and gameplay source contracts.
- Gameplay source: 14-body ragdoll with separate left/right bar anchors, independent hand grips, pump/tuck/trick controls, landing grades, follow camera, trampoline prototype, playable parallel-bars mode, movable/resizable map workshop and full-body replay prototype (90-second recording cap), and an in-game quick guide.
- Multiplayer relay integration: source and server integration checks are present.
- Unity Android APK: not built; the repository currently has no Unity license secret.
- Device testing: not performed.
- Unity Editor / Android SDK / NDK are not available in the authoring environment.

A green source-validation workflow does not mean Unity compilation, physics validation or Android packaging succeeded. APK generation remains gated on a valid Unity license and a real Unity build.
