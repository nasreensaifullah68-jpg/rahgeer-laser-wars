# RAHGEER LASER WARS

An original Android-first laser-tag game prototype inspired by the broad AR laser-tag genre. This project does **not** copy Light Wars' proprietary code, assets, branding, or exact UI.

## Current status
This repository is the foundation and implementation starter, not a finished APK. Unity Editor and Android build tooling are required to compile and test an installable build.

## Planned modes
- **3D Battle:** playable first-person prototype, AI targets, laser weapon, health and difficulty settings.
- **AR Battle:** live phone-camera background with virtual targets/effects using AR Foundation + ARCore on supported devices.
- **Online Friend Battle:** separate Android clients connect through a room/matchmaking service; authoritative hit and score events are synchronized. Online mode requires internet.
- **Local Wi-Fi:** optional later feature; not assumed until a reliable local networking implementation is added.

## Device target
Initial performance target: TECNO Spark 20C-class Android phones. Start with URP, modest effects, adjustable quality and a non-AR 3D fallback. AR support must be verified on the actual handset using Google's ARCore supported-device list.

## Unity setup
1. Install a current Unity LTS release with Android Build Support, Android SDK/NDK and OpenJDK modules.
2. Create a **3D (URP)** Unity project.
3. Copy the contents of `UnityProject/Assets` into the new project's `Assets` folder.
4. Open `Scenes/Bootstrap.unity` (create a scene and add the listed components if no scene asset is present yet) or follow `Docs/UNITY_SETUP.md`.
5. Add AR Foundation and ARCore XR Plugin from Package Manager before enabling AR mode.
6. Build an Android development APK and test on the real phone.

## Controls (prototype)
- WASD / left virtual joystick: move
- Mouse / right touch area: look
- Fire button / left mouse: fire laser
- Difficulty: Easy / Normal / Hard

## Roadmap
See [Docs/ROADMAP.md](Docs/ROADMAP.md) and [Docs/UNITY_SETUP.md](Docs/UNITY_SETUP.md).

## Important
The repository currently contains starter source and setup documentation only. It does not yet contain a complete Unity project, scenes, prefabs, integrated AR camera streaming, LAN transport implementation or built APK. No APK, successful Unity build, AR compatibility, or multiplayer service is claimed until built and tested.