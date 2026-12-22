# Native Android build (Unity license not required)

The `android-native` folder is a separate Android implementation of the first offline practice prototype. It is built with the Android Gradle Plugin and Java, not Unity, so it does not require a Unity license or Unity Hub.

## Build
GitHub Actions runs **Native Android APK** on pushes that change `android-native/**`, or manually from the Actions tab. On success, download the `RAHGEER-LASER-WARS-Native-APK` artifact from that run.

## Prototype scope
- Landscape Android app
- Offline practice arena
- Easy / Normal / Hard difficulty cycling
- Basic player movement, bot targets, score and health HUD

This is an early 2D native prototype, not the finished 3D/AR game. Online multiplayer, camera-based AR, friend camera sharing, final art/audio, and device testing remain future work. The Unity project is retained separately and its legacy build still requires a valid Unity license.
