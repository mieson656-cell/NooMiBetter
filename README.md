# NooMiBetter

An independent Unity 3D ragdoll-gymnastics prototype for Android. It uses original code and generated placeholder visuals; it does not contain or patch the original game's source or assets.

## Target platform

- Unity 2022.3.62f1
- Android 10+ (API 29)
- ARM64 / IL2CPP
- Application ID: `com.noomibetter.game`

## Current prototype systems

- Articulated physics gymnast with torso, head, arms, hands and legs.
- Independent left/right grip and release on the high-bar anchor.
- Swing pump, tuck, flip impulses and touch/keyboard controls.
- Follow camera, landing detection, trick scoring and local coin rewards.
- High-bar and parallel-bar training props plus a trampoline bounce prototype.
- Quick Map Workshop: add up to 300 procedural obstacles and save/load a local map.
- Cosmetic colour shop, generated texture pattern, local achievements and replay prototype.
- Optional relay-based multiplayer room prototype.

See [Documentation/FEATURES.md](Documentation/FEATURES.md) for what is implemented and what remains incomplete.

## Build

Open the project with Unity 2022.3.62f1 and install Android Build Support (SDK, NDK and OpenJDK) through Unity Hub. Use **NooMiBetter → Build Android APK** in the Editor.

The canonical GitHub Actions workflow is [Unity Android APK](.github/workflows/unity-android.yml). It requires a valid Unity license in the repository secret `UNITY_LICENSE`. When the secret is missing, the workflow succeeds while explicitly skipping APK compilation. It does not create an APK in that case.

## Verification status

GitHub Actions performs source-level validation and gameplay contract checks. These are not a substitute for Unity C# compilation, play-mode physics testing or testing on a physical Android device. No installable APK is currently verified.

## Multiplayer relay

The Node.js relay is in `Server/`. Deploy it separately over HTTPS and enter its URL in the in-game relay field. The default localhost URL is only useful when the relay runs on the same device.
