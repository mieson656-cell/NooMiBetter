# NooMiBetter

An independent Unity 3D ragdoll-gymnastics game prototype for Android. It uses original code and generated placeholder visuals; it does not contain or patch the original game's source or assets.

## Target platform

- Unity 2022.3.62f1
- Android 10+ (API 29)
- ARM64 / IL2CPP
- Application ID: `com.noomibetter.game`

## Current gameplay systems

- Articulated 14-body gymnast: torso, head, upper arms, forearms, hands, thighs, shins and feet.
- Independent left/right grip anchors on the high bar and separate physical rail anchors in parallel-bars mode.
- Swing pumping, tuck, flip impulses, touch hold controls and desktop keyboard controls.
- Follow camera, landing detection, trick scoring, local coins and cosmetic unlocks.
- Trampoline bounce prototype and training course props.
- Full-body replay capture and playback prototype (up to 90 seconds), plus an in-game quick guide.
- Quick Map Workshop: place, select, drag, rotate, resize, delete, save and reload up to 300 obstacles across five local slots.
- Persistent landing badges and an in-game quick guide for controls and modes.
- Optional relay-based multiplayer room prototype.

See [Documentation/FEATURES.md](Documentation/FEATURES.md) for implemented systems and known limitations.

## Build

Open the project with Unity 2022.3.62f1 and install Android Build Support (SDK, NDK and OpenJDK) through Unity Hub. Use **NooMiBetter → Build Android APK** in the Editor.

The canonical GitHub Actions workflow is [Unity Android APK](.github/workflows/unity-android.yml). It requires a valid Unity license in the repository secret `UNITY_LICENSE`. When the secret is missing, the workflow succeeds while explicitly skipping APK compilation. It does not create an APK in that case.

## Verification status

GitHub Actions performs source-level validation, C# syntax parsing and gameplay contract checks. These are not a substitute for Unity C# compilation, play-mode physics testing or testing on a physical Android device. No installable APK is currently verified.

## Multiplayer relay

The Node.js relay is in `Server/`. Deploy it separately over HTTPS and enter its URL in the in-game relay field. The default localhost URL is only useful when the relay runs on the same device.
