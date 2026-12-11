# NooMiBetter — Android (Capacitor)

This is the HTML5/TypeScript mobile game implementation, kept alongside the existing Unity prototype.

## Stack
- TypeScript + Vite
- Matter.js 0.20 for the articulated six-body ragdoll and physics
- Capacitor 6.2.0 Android shell
- Android Gradle Plugin 8.2.1 / Gradle 8.2.1 / JDK 17

## Gameplay
Landscape immersive playfield, six-part articulated ragdoll, grab/release constraints, left/right steering, tuck, slow motion, restart, static and rope-suspended bars, landing mats, trampoline, smooth camera, flip counter and synthesized sound effects.

## Build locally
```sh
npm install
npm run build
npx cap sync android
cd android
gradle wrapper --gradle-version 8.2.1 --distribution-type bin
./gradlew assembleDebug
```

The generated APK is `android/app/build/outputs/apk/debug/app-debug.apk`.

## Cloud builds
Every push to `main` runs `.github/workflows/android-apk.yml`. It builds the debug APK, uploads a 30-day Actions artifact and publishes a GitHub Release containing the APK. No signing key or repository secret is required. GitHub Actions must be enabled and the workflow token must retain Contents: write permission for Releases.

The project intentionally uses a Gradle wrapper generated in CI from the pinned Gradle 8.2.1 distribution, avoiding a checked-in binary wrapper JAR.
