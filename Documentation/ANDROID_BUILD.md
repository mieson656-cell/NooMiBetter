# Android build

The project targets Android 10+ (API 29), ARM64 and IL2CPP.

## GitHub Actions

The canonical workflow is **Unity Android APK** at `.github/workflows/unity-android.yml`.

It requires a valid Unity license exported from the user's own Unity account and stored as a GitHub repository secret named `UNITY_LICENSE`. Do not commit the license or paste it into source files, issues or chat.

When the secret is configured, the workflow uses Unity 2022.3.62f1 and the custom build method `NooMiBetter.Editor.NooMiBuild.BuildAndroid`, verifies `Build/NooMiBetter.apk`, uploads the APK artifact and publishes a GitHub Release.

When the secret is absent, the workflow deliberately skips Unity compilation and APK upload. A green run in that state means only that the missing-license condition was handled correctly.

## Local build

1. Open the repository root in Unity 2022.3.62f1.
2. Install Android Build Support, Android SDK & NDK Tools, and OpenJDK through Unity Hub.
3. In **File → Build Settings**, select **Android** and click **Switch Platform**.
4. Allow the editor setup script to generate the runtime bootstrap scene, Android build settings and app icon.
5. Choose **NooMiBetter → Build Android APK**.
6. Find the output at `Build/NooMiBetter.apk`.

A successful source-validation workflow does not prove that the Unity project compiles or that the APK runs correctly. Test the build on a physical Android device before distributing it.
